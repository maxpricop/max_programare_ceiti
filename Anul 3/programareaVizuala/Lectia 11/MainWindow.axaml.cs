using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Interactivity;
using Microsoft.Data.Sqlite;

namespace Lectia11;

public partial class MainWindow : Window {
    private enum Tabel {
        Grupe,
        Elevi,
        Specialitati
    }

    private const int CodEroareCheieStraina = 787;

    private readonly ConectareaBD _bazaDeDate = new();
    private Tabel _tabel;

    public MainWindow() {
        InitializeComponent();
        GrupeRadio.IsCheckedChanged += Tabel_Checked;
        EleviRadio.IsCheckedChanged += Tabel_Checked;
        SpecialitatiRadio.IsCheckedChanged += Tabel_Checked;
        SchimbaTabel(Tabel.Grupe);
    }

    private long? IdSelectat => DateGrid.SelectedItem switch {
        Grupa grupa => grupa.IdGrupa,
        Elev elev => elev.IdElev,
        Specialitate specialitate => specialitate.IdSpecialitate,
        _ => null
    };

    private void Tabel_Checked(object? sender, RoutedEventArgs e) {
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
        _tabel = tabel;

        AlDoileaRand.IsVisible = tabel == Tabel.Elevi;
        RandSpecialitate.IsVisible = tabel == Tabel.Grupe;
        RandNumeric.IsVisible = tabel != Tabel.Specialitati;
        PrimulCamp.MaxLength = tabel == Tabel.Specialitati ? 100 : 50;

        switch (tabel) {
            case Tabel.Grupe:
                IdLabel.Content = "ID grupă";
                PrimulLabel.Content = "Denumire grupă";
                NumericLabel.Content = "An de studiu";
                CampNumeric.PlaceholderText = "1-4";
                AdaugaColoana("ID", nameof(Grupa.IdGrupa), 56);
                AdaugaColoana("Grupă", nameof(Grupa.DenumireGrupa), 112);
                AdaugaColoana("Specialitate", nameof(Grupa.DenumireSpecialitate));
                AdaugaColoana("An de studiu", nameof(Grupa.AnStudiu), 128);
                break;
            case Tabel.Elevi:
                IdLabel.Content = "ID elev";
                PrimulLabel.Content = "Nume";
                NumericLabel.Content = "ID grupă";
                CampNumeric.PlaceholderText = "Din tabelul Grupe";
                AdaugaColoana("ID", nameof(Elev.IdElev), 56);
                AdaugaColoana("Nume", nameof(Elev.Nume));
                AdaugaColoana("Prenume", nameof(Elev.Prenume));
                AdaugaColoana("ID grupă", nameof(Elev.IdGrupa), 100);
                AdaugaColoana("Grupă", nameof(Elev.DenumireGrupa), 110);
                break;
            case Tabel.Specialitati:
                IdLabel.Content = "ID specialitate";
                PrimulLabel.Content = "Denumire specialitate";
                AdaugaColoana("ID", nameof(Specialitate.IdSpecialitate), 56);
                AdaugaColoana("Denumire specialitate", nameof(Specialitate.Denumire));
                break;
        }

        AfiseazaDate();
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

    private void DateGrid_SelectionChanged(object? sender, SelectionChangedEventArgs e) {
        switch (DateGrid.SelectedItem) {
            case Grupa grupa:
                PrimulCamp.Text = grupa.DenumireGrupa;
                CampNumeric.Text = grupa.AnStudiu.ToString();
                SpecialitateBox.SelectedItem = null;
                foreach (object? item in SpecialitateBox.Items) {
                    if (item is Specialitate optiune && optiune.IdSpecialitate == grupa.IdSpecialitate) {
                        SpecialitateBox.SelectedItem = optiune;
                        break;
                    }
                }
                break;
            case Elev elev:
                PrimulCamp.Text = elev.Nume;
                AlDoileaCamp.Text = elev.Prenume;
                CampNumeric.Text = elev.IdGrupa.ToString();
                break;
            case Specialitate specialitate:
                PrimulCamp.Text = specialitate.Denumire;
                break;
        }

        long? idSelectat = IdSelectat;
        IdBox.Text = idSelectat?.ToString() ?? string.Empty;
        ModificaButton.IsEnabled = idSelectat.HasValue;
        StergeButton.IsEnabled = idSelectat.HasValue;
    }

    private void CurataFormularul() {
        DateGrid.SelectedItem = null;
        IdBox.Text = string.Empty;
        PrimulCamp.Text = string.Empty;
        AlDoileaCamp.Text = string.Empty;
        CampNumeric.Text = string.Empty;
        SpecialitateBox.SelectedItem = null;
    }

    private void Afiseaza_Click(object? sender, RoutedEventArgs e) => AfiseazaDate();

    private void AfiseazaDate() {
        try {
            int total = IncarcaRanduri();
            CurataFormularul();
            string mesaj = total switch {
                0 => "Tabelul este gol. Completează formularul pentru a adăuga o înregistrare.",
                1 => "1 înregistrare.",
                _ => $"{total} înregistrări."
            };
            AfiseazaStare(mesaj);
        } catch (Exception exception) when (exception is SqliteException or IOException or UnauthorizedAccessException) {
            AfiseazaStare("Tabelul nu a putut fi încărcat.", eroare: true);
        }
    }

    private int IncarcaRanduri() {
        switch (_tabel) {
            case Tabel.Grupe:
                List<Grupa> grupe = _bazaDeDate.SelecteazaGrupe();
                SpecialitateBox.ItemsSource = _bazaDeDate.SelecteazaSpecialitati();
                DateGrid.ItemsSource = grupe;
                return grupe.Count;
            case Tabel.Elevi:
                List<Elev> elevi = _bazaDeDate.SelecteazaElevi();
                DateGrid.ItemsSource = elevi;
                return elevi.Count;
            default:
                List<Specialitate> specialitati = _bazaDeDate.SelecteazaSpecialitati();
                DateGrid.ItemsSource = specialitati;
                return specialitati.Count;
        }
    }

    private void Adauga_Click(object? sender, RoutedEventArgs e) => Salveaza(id: null);

    private void Modifica_Click(object? sender, RoutedEventArgs e) {
        long? id = IdSelectat;
        if (id.HasValue) {
            Salveaza(id);
        }
    }

    private void Salveaza(long? id) {
        string nume = PrimulCamp.Text?.Trim() ?? string.Empty;
        if (nume.Length == 0) {
            string mesaj = _tabel == Tabel.Elevi ? "Introdu numele elevului." : "Introdu denumirea.";
            AfiseazaEroareCamp(PrimulCamp, mesaj);
            return;
        }

        string mesajEroare = id.HasValue
            ? "Înregistrarea nu a putut fi modificată."
            : "Înregistrarea nu a putut fi adăugată.";

        bool salvata;
        try {
            switch (_tabel) {
                case Tabel.Grupe:
                    if (SpecialitateBox.SelectedItem is not Specialitate specialitate) {
                        AfiseazaEroareCamp(SpecialitateBox,
                            "Alege o specialitate. Dacă lista este goală, adaugă una în tabelul Specialități.");
                        return;
                    }

                    if (!int.TryParse(CampNumeric.Text, out int anStudiu) || anStudiu < 1 || anStudiu > 4) {
                        AfiseazaEroareCamp(CampNumeric, "Introdu un an de studiu între 1 și 4.");
                        return;
                    }

                    salvata = id.HasValue
                        ? _bazaDeDate.ModificaGrupa(id.Value, nume, specialitate.IdSpecialitate, anStudiu)
                        : _bazaDeDate.AdaugaGrupa(nume, specialitate.IdSpecialitate, anStudiu);
                    break;
                case Tabel.Elevi:
                    string prenume = AlDoileaCamp.Text?.Trim() ?? string.Empty;
                    if (prenume.Length == 0) {
                        AfiseazaEroareCamp(AlDoileaCamp, "Introdu prenumele elevului.");
                        return;
                    }

                    if (!long.TryParse(CampNumeric.Text, out long idGrupa) || idGrupa < 1) {
                        AfiseazaEroareCamp(CampNumeric, "Introdu un ID de grupă întreg, mai mare decât zero.");
                        return;
                    }

                    salvata = id.HasValue
                        ? _bazaDeDate.ModificaElev(id.Value, nume, prenume, idGrupa)
                        : _bazaDeDate.AdaugaElev(nume, prenume, idGrupa);
                    break;
                default:
                    salvata = id.HasValue
                        ? _bazaDeDate.ModificaSpecialitate(id.Value, nume)
                        : _bazaDeDate.AdaugaSpecialitate(nume);
                    break;
            }
        } catch (SqliteException exception) when (exception.SqliteExtendedErrorCode == CodEroareCheieStraina) {
            string mesaj = _tabel == Tabel.Grupe
                ? "Specialitatea aleasă nu mai există. Apasă Afișează pentru a actualiza lista."
                : "Grupa introdusă nu există. Verifică ID-ul în tabelul Grupe.";
            AfiseazaStare(mesaj, eroare: true);
            return;
        } catch (Exception exception) when (exception is SqliteException or IOException or UnauthorizedAccessException) {
            AfiseazaStare(mesajEroare, eroare: true);
            return;
        }

        if (!salvata && !id.HasValue) {
            AfiseazaStare(mesajEroare, eroare: true);
            return;
        }

        string mesajDupaScriere = id.HasValue
            ? "Înregistrarea a fost modificată."
            : "Înregistrarea a fost adăugată.";
        DupaScriere(salvata ? mesajDupaScriere : "Înregistrarea nu mai există.");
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
        DateGrid.ItemsSource = null;
        try {
            IncarcaRanduri();
            AfiseazaStare(mesaj);
        } catch (Exception exception) when (exception is SqliteException or IOException or UnauthorizedAccessException) {
            AfiseazaStare($"{mesaj} Apasă Afișează pentru a reîncărca tabelul.", eroare: true);
        }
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
