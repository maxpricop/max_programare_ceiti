using Avalonia.Controls;
using Avalonia.Interactivity;
using BarberDesk.Data;
using BarberDesk.Models;

namespace BarberDesk.Views;

public partial class BarbersWindow : Window {
    private readonly ShopData shopData;

    public BarbersWindow() : this(new ShopData()) {
    }

    public BarbersWindow(ShopData shopData) {
        InitializeComponent();

        this.shopData = shopData;

        if (Design.IsDesignMode) {
            return;
        }

        RefreshList();
    }

    private void RefreshList() {
        try {
            BarberList.ItemsSource = shopData.GetBarbers();
            ClearForm();
        } catch (Exception error) when (ShopDatabase.IsStorageError(error)) {
            ErrorText.Text = ShopDatabase.ErrorMessage(error);
        }
    }

    private void ClearForm() {
        BarberList.SelectedItem = null;
        EditorTitle.Text = "Frizer nou";
        NameBox.Text = "";
        DeleteButton.IsEnabled = false;
        ErrorText.Text = "";
    }

    private void BarberList_Changed(object? sender, SelectionChangedEventArgs e) {
        if (BarberList.SelectedItem is Barber barber) {
            EditorTitle.Text = "Editează frizerul";
            NameBox.Text = barber.Name;
            DeleteButton.IsEnabled = true;
            ErrorText.Text = "";
        }
    }

    private void Save_Click(object? sender, RoutedEventArgs e) {
        string barberName = (NameBox.Text ?? "").Trim();
        Barber? selectedBarber = BarberList.SelectedItem as Barber;

        if (barberName.Length < 2) {
            ErrorText.Text = "Introduceți un nume de cel puțin două caractere.";
            return;
        }

        RefreshAfterWrite(shopData.SaveBarber(barberName, selectedBarber));
    }

    private async void Delete_Click(object? sender, RoutedEventArgs e) {
        if (BarberList.SelectedItem is not Barber selectedBarber) {
            return;
        }

        ConfirmWindow confirmationDialog = new($"Ștergeți frizerul {selectedBarber.Name}?");

        if (await confirmationDialog.ShowDialog<bool>(this)) {
            RefreshAfterWrite(shopData.DeleteBarber(selectedBarber));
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
