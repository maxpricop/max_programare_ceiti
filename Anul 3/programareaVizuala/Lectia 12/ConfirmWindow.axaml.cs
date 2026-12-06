using Avalonia.Controls;
using Avalonia.Interactivity;

namespace Lectia12;

public partial class ConfirmWindow : Window {
    public ConfirmWindow() : this("Ștergi înregistrarea selectată?") {
    }

    public ConfirmWindow(string intrebare) {
        InitializeComponent();
        IntrebareText.Text = intrebare;
        Opened += (_, _) => AnuleazaButton.Focus();
    }

    private void Anuleaza_Click(object? sender, RoutedEventArgs e) => Close(false);

    private void Confirma_Click(object? sender, RoutedEventArgs e) => Close(true);
}
