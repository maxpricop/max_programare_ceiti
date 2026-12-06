using System.Diagnostics;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Microsoft.Data.Sqlite;

namespace Lectia12;

public partial class MainWindow : Window {
    private enum Tabel {
        Grupe,
        Elevi,
        Specialitati
    }

    private const int CodEroareCheieStraina = 787;

    private readonly ConectareaBD _bazaDeDate = new();
    private readonly DispatcherTimer _temporizatorFiltre = new() { Interval = TimeSpan.FromMilliseconds(250) };
    private Tabel _tabel;

    public MainWindow() {
        InitializeComponent();
        DateGrid.SelectionChanged += RandSelectat_Schimbat;
        _temporizatorFiltre.Tick += (_, _) => AfiseazaDate();
        Closed += (_, _) => _temporizatorFiltre.Stop();
        CautareBox.TextChanging += Filtru_Schimbat;
        FiltruCategorieBox.SelectionChanged += Filtru_Schimbat;
        FiltruAnBox.SelectionChanged += Filtru_Schimbat;
        GrupeRadio.IsCheckedChanged += SelectorTabel_Schimbat;
        EleviRadio.IsCheckedChanged += SelectorTabel_Schimbat;
        SpecialitatiRadio.IsCheckedChanged += SelectorTabel_Schimbat;
        SchimbaTabel(Tabel.Grupe);
    }

    private long? IdSelectat => DateGrid.SelectedItem switch {
        Grupa grupa => grupa.IdGrupa,
        Elev elev => elev.IdElev,
        Specialitate specialitate => specialitate.IdSpecialitate,
        _ => null
    };

    private long? IdFiltruCategorie => (FiltruCategorieBox.SelectedItem as OptiuneFiltru)?.Id;

    private void SelectorTabel_Schimbat(object? sender, RoutedEventArgs e) {
        if (sender is not RadioButton radio || radio.IsChecked != true) {
            return;
        }

        if (radio == GrupeRadio) {
            SchimbaTabel(Tabel.Grupe);
        } else if (radio == EleviRadio) {
            SchimbaTabel(Tabel.Elevi);
        } else if (radio == SpecialitatiRadio) {
            SchimbaTabel(Tabel.Specialitati);
        }
    }

    private void SchimbaTabel(Tabel tabel) {
        CurataFormularul();
        DateGrid.ItemsSource = null;
        DateGrid.Columns.Clear();
        RezultatText.Text = string.Empty;
        TimpText.Text = string.Empty;
        _tabel = tabel;

        RandPrenume.IsVisible = tabel == Tabel.Elevi;
        RandSpecialitate.IsVisible = tabel == Tabel.Grupe;
        RandNumar.IsVisible = tabel != Tabel.Specialitati;
        RandFiltruCategorie.IsVisible = tabel != Tabel.Specialitati;
        RandFiltruAn.IsVisible = tabel == Tabel.Grupe;
        NumeBox.MaxLength = tabel == Tabel.Specialitati ? 100 : 50;

        switch (tabel) {
            case Tabel.Grupe:
                CautareLabel.Content = "Grupă sau specialitate";
                FiltruCategorieLabel.Content = "Specialitate";
                IdLabel.Content = "ID grupă";
                NumeLabel.Content = "Denumire grupă";
                NumarLabel.Content = "An de studiu";
                NumarBox.PlaceholderText = "1-4";
                AdaugaColoana("ID", nameof(Grupa.IdGrupa), 56);
                AdaugaColoana("Grupă", nameof(Grupa.DenumireGrupa), 112);
                AdaugaColoana("Specialitate", nameof(Grupa.DenumireSpecialitate));
                AdaugaColoana("An de studiu", nameof(Grupa.AnStudiu), 128);
                break;
            case Tabel.Elevi:
                CautareLabel.Content = "Nume sau prenume";
                FiltruCategorieLabel.Content = "Grupă";
                IdLabel.Content = "ID elev";
                NumeLabel.Content = "Nume";
                NumarLabel.Content = "ID grupă";
                NumarBox.PlaceholderText = "Din tabelul Grupe";
                AdaugaColoana("ID", nameof(Elev.IdElev), 56);
                AdaugaColoana("Nume", nameof(Elev.Nume));
                AdaugaColoana("Prenume", nameof(Elev.Prenume));
                AdaugaColoana("ID grupă", nameof(Elev.IdGrupa), 100);
                AdaugaColoana("Grupă", nameof(Elev.DenumireGrupa), 110);
                break;
            case Tabel.Specialitati:
                CautareLabel.Content = "Denumire specialitate";
                IdLabel.Content = "ID specialitate";
                NumeLabel.Content = "Denumire specialitate";
                AdaugaColoana("ID", nameof(Specialitate.IdSpecialitate), 56);
                AdaugaColoana("Denumire specialitate", nameof(Specialitate.Denumire));
                break;
        }

        ReseteazaFiltrele();
    }

    private void AdaugaColoana(string titlu, string proprietate, double? latime = null) {
        DataGridTextColumn coloana = new() {
            Header = titlu,
            Binding = new ReflectionBinding(proprietate),
            Width = latime.HasValue
                ? new DataGridLength(latime.Value)
                : new DataGridLength(1, DataGridLengthUnitType.Star)
        };
        DateGrid.Columns.Add(coloana);
    }

    private void RandSelectat_Schimbat(object? sender, SelectionChangedEventArgs e) {
        long? idSelectat = IdSelectat;
        string textId = idSelectat?.ToString() ?? string.Empty;
        if (idSelectat.HasValue && IdBox.Text == textId) {
            return;
        }

        switch (DateGrid.SelectedItem) {
            case Grupa grupa:
                NumeBox.Text = grupa.DenumireGrupa;
                NumarBox.Text = grupa.AnStudiu.ToString();
                SpecialitateBox.SelectedItem = SpecialitateBox.Items.OfType<Specialitate>()
                    .FirstOrDefault(specialitate => specialitate.IdSpecialitate == grupa.IdSpecialitate);
                break;
            case Elev elev:
                NumeBox.Text = elev.Nume;
                PrenumeBox.Text = elev.Prenume;
                NumarBox.Text = elev.IdGrupa.ToString();
                break;
            case Specialitate specialitate:
                NumeBox.Text = specialitate.Denumire;
                break;
        }

        IdBox.Text = textId;
        ModificaButton.IsEnabled = idSelectat.HasValue;
        StergeButton.IsEnabled = idSelectat.HasValue;
    }

    private void CurataFormularul() {
        DateGrid.SelectedItem = null;
        IdBox.Text = string.Empty;
        NumeBox.Text = string.Empty;
        PrenumeBox.Text = string.Empty;
        NumarBox.Text = string.Empty;
        SpecialitateBox.SelectedItem = null;
        ModificaButton.IsEnabled = false;
        StergeButton.IsEnabled = false;
    }

    private void Filtru_Schimbat(object? sender, RoutedEventArgs e) {
        _temporizatorFiltre.Stop();
        _temporizatorFiltre.Start();
    }

    private void Reseteaza_Click(object? sender, RoutedEventArgs e) => ReseteazaFiltrele();

    private void ReseteazaFiltrele() {
        CautareBox.Clear();
        FiltruCategorieBox.SelectedIndex = FiltruCategorieBox.ItemCount > 0 ? 0 : -1;
        FiltruAnBox.SelectedIndex = 0;
        AfiseazaDate(actualizeazaOptiuni: true);
    }

    private void AfiseazaDate(bool actualizeazaOptiuni = false, string? mesaj = null) {
        try {
            if (actualizeazaOptiuni) {
                IncarcaOptiunileDeFiltrare();
            }

            string cautare = CautareBox.Text?.Trim() ?? string.Empty;
            long? idCategorie = IdFiltruCategorie;
            int? anStudiu = FiltruAnBox.SelectedIndex > 0 ? FiltruAnBox.SelectedIndex : null;
            Stopwatch cronometru = Stopwatch.StartNew();
            IReadOnlyList<object> randuri = _tabel switch {
                Tabel.Grupe => _bazaDeDate.SelecteazaGrupe(cautare, idCategorie, anStudiu),
                Tabel.Elevi => _bazaDeDate.SelecteazaElevi(cautare, idCategorie),
                _ => _bazaDeDate.SelecteazaSpecialitati(cautare)
            };
            cronometru.Stop();

            ActualizeazaRandurile(randuri);
            RezultatText.Text = randuri.Count == 1 ? "1 înregistrare" : $"{randuri.Count} înregistrări";
            TimpText.Text = $"Interogare {cronometru.Elapsed.TotalMilliseconds:F2} ms";

            if (mesaj is null && randuri.Count == 0) {
                bool areFiltru = cautare.Length > 0 || idCategorie.HasValue || anStudiu.HasValue;
                mesaj = areFiltru ? "Nicio înregistrare nu corespunde filtrelor." : "Tabelul este gol.";
            }

            AfiseazaStare(mesaj ?? string.Empty);
        } catch (Exception exception) when (exception is SqliteException or IOException or UnauthorizedAccessException) {
            string eroare = "Tabelul nu a putut fi încărcat. Apasă Resetează pentru a reîncerca.";
            AfiseazaStare(mesaj == null ? eroare : $"{mesaj} {eroare}", eroare: true);
        } finally {
            _temporizatorFiltre.Stop();
        }
    }

    private void IncarcaOptiunileDeFiltrare() {
        if (_tabel == Tabel.Specialitati) {
            FiltruCategorieBox.ItemsSource = null;
            return;
        }

        long? idFiltru = IdFiltruCategorie;
        List<OptiuneFiltru> optiuni = new();
        if (_tabel == Tabel.Grupe) {
            List<Specialitate> specialitati = _bazaDeDate.SelecteazaSpecialitati();
            long? idSpecialitate = (SpecialitateBox.SelectedItem as Specialitate)?.IdSpecialitate;
            SpecialitateBox.ItemsSource = specialitati;
            SpecialitateBox.SelectedItem = specialitati.Find(item => item.IdSpecialitate == idSpecialitate);

            optiuni.Add(new OptiuneFiltru(null, "Toate specialitățile"));
            foreach (Specialitate specialitate in specialitati) {
                optiuni.Add(new OptiuneFiltru(specialitate.IdSpecialitate, specialitate.Denumire));
            }
        } else {
            optiuni.Add(new OptiuneFiltru(null, "Toate grupele"));
            foreach (Grupa grupa in _bazaDeDate.SelecteazaGrupe()) {
                optiuni.Add(new OptiuneFiltru(grupa.IdGrupa, grupa.DenumireGrupa));
            }
        }

        FiltruCategorieBox.ItemsSource = optiuni;
        FiltruCategorieBox.SelectedItem = optiuni.Find(item => item.Id == idFiltru) ?? optiuni[0];
    }

    private void ActualizeazaRandurile(IReadOnlyList<object> randuri) {
        object? selectatAnterior = DateGrid.SelectedItem;
        object? selectatDupaFiltrare = randuri.FirstOrDefault(rand => Equals(rand, selectatAnterior));

        // Păstrează valorile în curs de editare dacă rândul rămâne vizibil.
        DateGrid.SelectionChanged -= RandSelectat_Schimbat;
        try {
            DateGrid.ItemsSource = randuri;
            DateGrid.SelectedItem = selectatDupaFiltrare;
        } finally {
            DateGrid.SelectionChanged += RandSelectat_Schimbat;
        }

        if (selectatAnterior != null && selectatDupaFiltrare == null) {
            CurataFormularul();
        }
    }

    private void Adauga_Click(object? sender, RoutedEventArgs e) => Salveaza(id: null);

    private void Modifica_Click(object? sender, RoutedEventArgs e) {
        if (IdSelectat is long id) {
            Salveaza(id);
        }
    }

    private void Salveaza(long? id) {
        string nume = NumeBox.Text?.Trim() ?? string.Empty;
        if (nume.Length == 0) {
            string mesaj = _tabel == Tabel.Elevi ? "Introdu numele elevului." : "Introdu denumirea.";
            AfiseazaEroareCamp(NumeBox, mesaj);
            return;
        }

        try {
            switch (_tabel) {
                case Tabel.Grupe:
                    SalveazaGrupa(id, nume);
                    break;
                case Tabel.Elevi:
                    SalveazaElev(id, nume);
                    break;
                case Tabel.Specialitati:
                    bool salvata = id is long idSpecialitate
                        ? _bazaDeDate.ModificaSpecialitate(idSpecialitate, nume)
                        : _bazaDeDate.AdaugaSpecialitate(nume);
                    AfiseazaRezultatulSalvarii(id, salvata);
                    break;
            }
        } catch (SqliteException exception) when (exception.SqliteExtendedErrorCode == CodEroareCheieStraina) {
            string mesaj = _tabel == Tabel.Grupe
                ? "Specialitatea aleasă nu mai există. Apasă Resetează pentru a actualiza lista."
                : "Grupa introdusă nu există. Verifică ID-ul în tabelul Grupe.";
            AfiseazaStare(mesaj, eroare: true);
        } catch (Exception exception) when (exception is SqliteException or IOException or UnauthorizedAccessException) {
            string mesaj = id.HasValue
                ? "Înregistrarea nu a putut fi modificată."
                : "Înregistrarea nu a putut fi adăugată.";
            AfiseazaStare(mesaj, eroare: true);
        }
    }

    private void SalveazaGrupa(long? id, string denumire) {
        if (SpecialitateBox.SelectedItem is not Specialitate specialitate) {
            AfiseazaEroareCamp(SpecialitateBox,
                "Alege o specialitate. Dacă lista este goală, adaugă una în tabelul Specialități.");
            return;
        }

        if (!int.TryParse(NumarBox.Text, out int anStudiu) || anStudiu < 1 || anStudiu > 4) {
            AfiseazaEroareCamp(NumarBox, "Introdu un an de studiu între 1 și 4.");
            return;
        }

        bool salvata = id is long idGrupa
            ? _bazaDeDate.ModificaGrupa(idGrupa, denumire, specialitate.IdSpecialitate, anStudiu)
            : _bazaDeDate.AdaugaGrupa(denumire, specialitate.IdSpecialitate, anStudiu);
        AfiseazaRezultatulSalvarii(id, salvata);
    }

    private void SalveazaElev(long? id, string nume) {
        string prenume = PrenumeBox.Text?.Trim() ?? string.Empty;
        if (prenume.Length == 0) {
            AfiseazaEroareCamp(PrenumeBox, "Introdu prenumele elevului.");
            return;
        }

        if (!long.TryParse(NumarBox.Text, out long idGrupa) || idGrupa < 1) {
            AfiseazaEroareCamp(NumarBox, "Introdu un ID de grupă întreg, mai mare decât zero.");
            return;
        }

        bool salvata = id is long idElev
            ? _bazaDeDate.ModificaElev(idElev, nume, prenume, idGrupa)
            : _bazaDeDate.AdaugaElev(nume, prenume, idGrupa);
        AfiseazaRezultatulSalvarii(id, salvata);
    }

    private void AfiseazaRezultatulSalvarii(long? id, bool salvata) {
        if (salvata) {
            string mesaj = id.HasValue
                ? "Înregistrarea a fost modificată."
                : "Înregistrarea a fost adăugată.";
            DupaScriere(mesaj);
        } else if (id.HasValue) {
            DupaScriere("Înregistrarea nu mai există.");
        } else {
            AfiseazaStare("Înregistrarea nu a putut fi adăugată.", eroare: true);
        }
    }

    private async void Sterge_Click(object? sender, RoutedEventArgs e) {
        if (IdSelectat is not long id) {
            return;
        }

        Tabel tabel = _tabel;
        string intrebare = tabel == Tabel.Grupe
            ? $"Ștergi grupa cu ID {id}? Elevii din această grupă vor fi șterși și ei."
            : $"Ștergi înregistrarea cu ID {id}?";
        ConfirmWindow dialog = new(intrebare);
        bool confirmat = await dialog.ShowDialog<bool>(this);
        if (!confirmat) {
            return;
        }

        bool stearsa;
        try {
            stearsa = tabel switch {
                Tabel.Grupe => _bazaDeDate.StergeGrupa(id),
                Tabel.Elevi => _bazaDeDate.StergeElev(id),
                _ => _bazaDeDate.StergeSpecialitate(id)
            };
        } catch (SqliteException exception) when (exception.SqliteExtendedErrorCode == CodEroareCheieStraina) {
            AfiseazaStare(
                "Specialitatea este folosită de o grupă. Alege altă specialitate pentru grupă înainte de ștergere.",
                eroare: true);
            return;
        } catch (Exception exception) when (exception is SqliteException or IOException or UnauthorizedAccessException) {
            AfiseazaStare("Înregistrarea nu a putut fi ștearsă.", eroare: true);
            return;
        }

        DupaScriere(stearsa ? "Înregistrarea a fost ștearsă." : "Înregistrarea nu mai există.");
    }

    private void DupaScriere(string mesaj) {
        CurataFormularul();
        AfiseazaDate(actualizeazaOptiuni: true, mesaj: mesaj);
    }

    private void AfiseazaEroareCamp(Control camp, string mesaj) {
        AfiseazaStare(mesaj, eroare: true);
        camp.Focus();
    }

    private void AfiseazaStare(string mesaj, bool eroare = false) {
        StareText.Text = mesaj;
        StareText.Classes.Set("error", eroare);
    }
}
