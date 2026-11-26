using System.Text;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using BarberDesk.Data;
using BarberDesk.Models;

namespace BarberDesk.Views;

public partial class MainWindow : Window {
    private readonly ShopData shopData;
    private bool isFilterRefreshEnabled;
    private bool databaseInitialized;
    private List<Appointment> filteredAppointments = [];

    public MainWindow() : this(new ShopData()) {
    }

    public MainWindow(ShopData shopData) {
        InitializeComponent();

        this.shopData = shopData;
        StateFilter.SelectedIndex = 0;
        DateFilter.SelectedDate = DateTime.Today;
        if (!Design.IsDesignMode) {
            ConnectDatabase(showResult: false);
        }
    }

    private void ConnectDatabase(bool showResult) {
        try {
            if (!databaseInitialized) {
                shopData.Initialize();
                databaseInitialized = true;
            }

            shopData.CheckConnection();
            LoadBarbers();
            if (LoadAppointments() && showResult) {
                StatusText.Text = $"Conexiune SQLite verificată. {shopData.DatabasePath}";
            }
        } catch (Exception error) when (ShopDatabase.IsStorageError(error)) {
            ShowDatabaseError(error);
        }
    }

    private bool LoadAppointments() {
        try {
            var (appointments, total) = shopData.GetAppointments(
                AllDatesCheck.IsChecked == true ? null : DateFilter.SelectedDate?.Date,
                (BarberFilter.SelectedItem as Barber)?.Id,
                StateFilter.SelectedIndex > 0 ? ((ComboBoxItem)StateFilter.SelectedItem!).Content?.ToString() : null,
                (SearchBox.Text ?? "").Trim());
            filteredAppointments = appointments;
            AppointmentList.ItemsSource = appointments;
            AppointmentList.SelectedItem = null;

            EditButton.IsEnabled = false;
            DeleteButton.IsEnabled = false;
            EmptyText.Text = "Nu există programări pentru filtrele alese.";
            EmptyText.IsVisible = appointments.Count == 0;
            StatusText.Text = $"Programări afișate: {appointments.Count} / {total}";

            SetDatabaseAvailable(true);
            ShowSummary();
            return true;
        } catch (Exception error) when (ShopDatabase.IsStorageError(error)) {
            ShowDatabaseError(error);
            return false;
        }
    }

    private void SetDatabaseAvailable(bool available) {
        isFilterRefreshEnabled = available;
        AddButton.IsEnabled = available;
        ReportMenu.IsEnabled = available;
        ExportMenu.IsEnabled = available;
        ResetMenu.IsEnabled = available;
        ServicesMenu.IsEnabled = available;
        BarbersMenu.IsEnabled = available;
    }

    private void ShowDatabaseError(Exception error) {
        SetDatabaseAvailable(false);
        filteredAppointments = [];
        AppointmentList.ItemsSource = null;
        EditButton.IsEnabled = false;
        DeleteButton.IsEnabled = false;
        SummaryText.Text = "";
        EmptyText.Text = "Folosiți Baza de date → Verifică conexiunea pentru a încerca din nou.";
        EmptyText.IsVisible = true;
        StatusText.Text = ShopDatabase.ErrorMessage(error);
    }

    private void ShowSummary() {
        int scheduledCount = 0;
        int completedCount = 0;
        int cancelledCount = 0;
        decimal completedServicesTotal = 0;

        foreach (Appointment appointment in filteredAppointments) {
            if (appointment.Status == "Finalizată") {
                completedCount++;
                completedServicesTotal += appointment.Service.Price;
            } else if (appointment.Status == "Anulată") {
                cancelledCount++;
            } else {
                scheduledCount++;
            }
        }

        SummaryText.Text = $"Programate: {scheduledCount} • Finalizate: {completedCount} • Anulate: {cancelledCount}"
            + $" • Valoare servicii finalizate: {completedServicesTotal:0.##} MDL";
    }

    private void LoadBarbers() {
        long? selectedId = (BarberFilter.SelectedItem as Barber)?.Id;
        List<Barber> barbers = shopData.GetBarbers();

        isFilterRefreshEnabled = false;
        BarberFilter.Items.Clear();
        BarberFilter.Items.Add("Toți frizerii");

        foreach (Barber barber in barbers) {
            BarberFilter.Items.Add(barber);
        }

        BarberFilter.SelectedItem = (object?)barbers.Find(barber => barber.Id == selectedId)
            ?? BarberFilter.Items[0];
        DateFilter.IsEnabled = AllDatesCheck.IsChecked != true;
    }

    private void Filter_Changed(object? sender, RoutedEventArgs e) {
        if (isFilterRefreshEnabled) {
            LoadAppointments();
        }
    }

    private void DateFilter_Changed(object? sender, DatePickerSelectedValueChangedEventArgs e) {
        if (isFilterRefreshEnabled) {
            LoadAppointments();
        }
    }

    private void AllDates_Changed(object? sender, RoutedEventArgs e) {
        if (isFilterRefreshEnabled) {
            DateFilter.IsEnabled = AllDatesCheck.IsChecked != true;
            LoadAppointments();
        }
    }

    private void AppointmentList_SelectionChanged(object? sender, SelectionChangedEventArgs e) {
        bool hasSelectedAppointment = AppointmentList.SelectedItem is Appointment;
        EditButton.IsEnabled = hasSelectedAppointment;
        DeleteButton.IsEnabled = hasSelectedAppointment;
    }

    private async void Add_Click(object? sender, RoutedEventArgs e) {
        try {
            AppointmentWindow dialog = new(shopData, null, DateFilter.SelectedDate?.Date ?? DateTime.Today);
            if (await dialog.ShowDialog<bool>(this) && LoadAppointments()) {
                StatusText.Text += " • Programarea a fost adăugată.";
            }
        } catch (Exception error) when (ShopDatabase.IsStorageError(error)) {
            ShowDatabaseError(error);
        }
    }

    private async void Edit_Click(object? sender, RoutedEventArgs e) {
        if (AppointmentList.SelectedItem is not Appointment selectedAppointment) {
            return;
        }

        try {
            AppointmentWindow dialog = new(shopData, selectedAppointment, selectedAppointment.Date);
            if (await dialog.ShowDialog<bool>(this) && LoadAppointments()) {
                StatusText.Text += " • Programarea a fost modificată.";
            }
        } catch (Exception error) when (ShopDatabase.IsStorageError(error)) {
            ShowDatabaseError(error);
        }
    }

    private async void Delete_Click(object? sender, RoutedEventArgs e) {
        if (AppointmentList.SelectedItem is not Appointment selectedAppointment) {
            return;
        }

        ConfirmWindow confirmationDialog = new(
            $"Ștergeți programarea pentru {selectedAppointment.Client} din {selectedAppointment.Date:dd.MM.yyyy}?"
            + " Pentru a păstra programarea în listă, editați-o și alegeți starea Anulată.");

        if (await confirmationDialog.ShowDialog<bool>(this)) {
            string? error = shopData.DeleteAppointment(selectedAppointment);
            if (LoadAppointments()) {
                StatusText.Text += error == null ? " • Programarea a fost ștearsă." : $" • {error}";
            }
        }
    }

    private async void Services_Click(object? sender, RoutedEventArgs e) {
        CatalogWindow servicesDialog = new(shopData);
        await servicesDialog.ShowDialog(this);
        LoadAppointments();
    }

    private async void Barbers_Click(object? sender, RoutedEventArgs e) {
        BarbersWindow barbersDialog = new(shopData);
        await barbersDialog.ShowDialog(this);

        try {
            LoadBarbers();
            LoadAppointments();
        } catch (Exception error) when (ShopDatabase.IsStorageError(error)) {
            ShowDatabaseError(error);
        }
    }

    private void CheckDatabase_Click(object? sender, RoutedEventArgs e) {
        ConnectDatabase(showResult: true);
    }

    private async void Report_Click(object? sender, RoutedEventArgs e) {
        if (!LoadAppointments()) {
            return;
        }

        string date = AllDatesCheck.IsChecked == true ? "Toate datele"
            : $"Data: {DateFilter.SelectedDate:dd.MM.yyyy}";
        string barber = (BarberFilter.SelectedItem as Barber)?.Name ?? "Toți frizerii";
        string status = (StateFilter.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Toate stările";
        string search = (SearchBox.Text ?? "").Trim();
        string scope = $"{date}  /  {barber}  /  {status}";

        if (search.Length > 0) {
            scope += $"  /  Căutare: {search}";
        }

        await new ReportWindow(filteredAppointments, scope).ShowDialog(this);
    }

    private void Reset_Click(object? sender, RoutedEventArgs e) {
        isFilterRefreshEnabled = false;

        SearchBox.Text = "";
        BarberFilter.SelectedIndex = 0;
        StateFilter.SelectedIndex = 0;
        AllDatesCheck.IsChecked = false;
        DateFilter.IsEnabled = true;
        DateFilter.SelectedDate = DateTime.Today;

        isFilterRefreshEnabled = true;

        LoadAppointments();
    }

    private async void Export_Click(object? sender, RoutedEventArgs e) {
        if (!StorageProvider.CanSave) {
            StatusText.Text = "Salvarea fișierelor nu este disponibilă pe acest sistem.";
            return;
        }

        try {
            IStorageFile? file = await StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions {
                Title = "Exportă programările afișate",
                SuggestedFileName = "programari.csv",
                DefaultExtension = "csv",
                FileTypeChoices = [new FilePickerFileType("Fișier CSV") { Patterns = ["*.csv"] }]
            });

            if (file == null) {
                return;
            }

            using (file)
            using (Stream stream = await file.OpenWriteAsync()) {
                stream.SetLength(0);

                using StreamWriter writer = new(stream, new UTF8Encoding(true));
                await writer.WriteAsync(CsvExport.Create(filteredAppointments));
            }

            StatusText.Text = $"Au fost exportate {filteredAppointments.Count} programări.";
        } catch (Exception error) when (error is IOException or UnauthorizedAccessException) {
            StatusText.Text = "Fișierul nu a putut fi salvat. Alegeți un dosar în care aveți drept de scriere.";
        }
    }
}
