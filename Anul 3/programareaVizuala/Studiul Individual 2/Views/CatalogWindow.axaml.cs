using System.Globalization;
using Avalonia.Controls;
using Avalonia.Interactivity;
using BarberDesk.Data;
using BarberDesk.Models;

namespace BarberDesk.Views;

public partial class CatalogWindow : Window {
    private readonly ShopData shopData;

    public CatalogWindow() : this(new ShopData()) {
    }

    public CatalogWindow(ShopData shopData) {
        InitializeComponent();

        this.shopData = shopData;

        if (Design.IsDesignMode) {
            return;
        }

        RefreshList();
    }

    private void RefreshList() {
        try {
            ServiceList.ItemsSource = shopData.GetServices();
            ClearForm();
        } catch (Exception error) when (ShopDatabase.IsStorageError(error)) {
            ErrorText.Text = ShopDatabase.ErrorMessage(error);
        }
    }

    private void ClearForm() {
        ServiceList.SelectedItem = null;
        EditorTitle.Text = "Serviciu nou";
        NameBox.Text = "";
        PriceBox.Text = "";
        MinutesBox.Value = 30;
        DeleteButton.IsEnabled = false;
        ErrorText.Text = "";
    }

    private void ServiceList_Changed(object? sender, SelectionChangedEventArgs e) {
        if (ServiceList.SelectedItem is Service service) {
            EditorTitle.Text = "Editează serviciul";
            NameBox.Text = service.Name;
            PriceBox.Text = service.Price.ToString("0.##");
            MinutesBox.Value = service.Minutes;
            DeleteButton.IsEnabled = true;
            ErrorText.Text = "";
        }
    }

    private void Save_Click(object? sender, RoutedEventArgs e) {
        string serviceName = (NameBox.Text ?? "").Trim();

        // Acceptăm atât virgula, cât și punctul ca separator zecimal.
        string priceText = (PriceBox.Text ?? "").Trim().Replace(',', '.');

        if (serviceName.Length < 2) {
            ErrorText.Text = "Introduceți o denumire de cel puțin două caractere.";
            return;
        }

        if (!decimal.TryParse(priceText, NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture, out decimal servicePrice)
            || servicePrice <= 0 || servicePrice > 10000 || decimal.Round(servicePrice, 2) != servicePrice) {
            ErrorText.Text = "Introduceți un preț între 0,01 și 10000 MDL, cu cel mult două zecimale.";
            return;
        }

        if (MinutesBox.Value == null || MinutesBox.Value < 5 || MinutesBox.Value > 180
            || MinutesBox.Value % 1 != 0) {
            ErrorText.Text = "Durata trebuie să fie un număr întreg între 5 și 180 de minute.";
            return;
        }

        Service? selectedService = ServiceList.SelectedItem as Service;

        Service savedService = new() {
            Name = serviceName,
            Price = servicePrice,
            Minutes = (int)MinutesBox.Value.Value
        };

        string? error = shopData.SaveService(savedService, selectedService);
        RefreshAfterWrite(error);
    }

    private async void Delete_Click(object? sender, RoutedEventArgs e) {
        if (ServiceList.SelectedItem is not Service selectedService) {
            return;
        }

        ConfirmWindow confirmationDialog = new(
            $"Ștergeți serviciul {selectedService.Name} din catalog? Programările existente se păstrează.");

        if (await confirmationDialog.ShowDialog<bool>(this)) {
            RefreshAfterWrite(shopData.DeleteService(selectedService));
        }
    }

    private void RefreshAfterWrite(string? error) {
        if (error == null) {
            RefreshList();
        } else {
            ErrorText.Text = error;
        }
    }

    private void New_Click(object? sender, RoutedEventArgs e) {
        ClearForm();
    }

    private void Close_Click(object? sender, RoutedEventArgs e) {
        Close();
    }
}
