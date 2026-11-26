using Avalonia.Controls;
using Avalonia.Interactivity;
using BarberDesk.Models;

namespace BarberDesk.Views;

public sealed record BarberReportRow(string Name, int Scheduled, int Completed, int Cancelled,
    decimal CompletedValue);

public partial class ReportWindow : Window {
    public ReportWindow() : this([], "") {
    }

    public ReportWindow(IReadOnlyList<Appointment> appointments, string scope) {
        InitializeComponent();

        ScopeText.Text = scope;
        List<BarberReportRow> rows = appointments
            .GroupBy(appointment => appointment.Barber)
            .OrderBy(group => group.Key, StringComparer.CurrentCultureIgnoreCase)
            .Select(group => {
                List<Appointment> completed = group.Where(appointment => appointment.Status == "Finalizată").ToList();

                return new BarberReportRow(group.Key,
                    group.Count(appointment => appointment.Status == "Programată"),
                    completed.Count,
                    group.Count(appointment => appointment.Status == "Anulată"),
                    completed.Sum(appointment => appointment.Service.Price));
            }).ToList();

        ReportRows.ItemsSource = rows;
        EmptyText.IsVisible = rows.Count == 0;
        TotalScheduled.Text = rows.Sum(row => row.Scheduled).ToString();
        TotalCompleted.Text = rows.Sum(row => row.Completed).ToString();
        TotalCancelled.Text = rows.Sum(row => row.Cancelled).ToString();
        TotalValue.Text = rows.Sum(row => row.CompletedValue).ToString("0.00");
    }

    private void Close_Click(object? sender, RoutedEventArgs e) {
        Close();
    }
}
