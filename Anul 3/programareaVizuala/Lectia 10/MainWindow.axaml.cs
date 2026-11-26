using System;
using System.Collections.Generic;
using System.IO;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Microsoft.Data.Sqlite;

namespace Lectia10;

public partial class MainWindow : Window {
    private const string DatabaseFileName = "test.sqlite";
    private readonly PersonDatabase _database;
    private string _activeSearch = string.Empty;

    public MainWindow() {
        InitializeComponent();

        string databasePath = Path.Combine(AppContext.BaseDirectory, DatabaseFileName);
        _database = new PersonDatabase(databasePath);
        ToolTip.SetTip(ConnectionText, databasePath);
    }

    private void Connect_Click(object? sender, RoutedEventArgs e) {
        RunDatabaseAction(() => {
            _database.Initialize();

            int count = LoadPeople(string.Empty);

            SearchInput.Text = string.Empty;
            ConnectionText.Text = $"Conectat la {DatabaseFileName}";
            PeoplePanel.IsEnabled = true;
            MessageText.Text = $"{count} persoane în tabel.";
        }, "Conectarea a eșuat.");
    }

    private void Search_Click(object? sender, RoutedEventArgs e) {
        RunDatabaseAction(() => {
            int count = LoadPeople(SearchInput.Text?.Trim() ?? string.Empty);
            MessageText.Text = count == 0 ? "Nu s-au găsit persoane." : $"Rezultate găsite ({count}).";
        }, "Căutarea a eșuat.");
    }

    private void ShowAll_Click(object? sender, RoutedEventArgs e) {
        RunDatabaseAction(() => {
            int count = LoadPeople(string.Empty);
            SearchInput.Text = string.Empty;
            MessageText.Text = $"{count} persoane în tabel.";
        }, "Lista nu a putut fi încărcată.");
    }

    private void Add_Click(object? sender, RoutedEventArgs e) {
        if (!ReadForm(out string name, out int age)) {
            return;
        }

        RunDatabaseAction(() => {
            _database.InsertPerson(name, age);
            RefreshAfterChange("Persoana a fost adăugată.");
        }, "Persoana nu a putut fi adăugată.");
    }

    private void Update_Click(object? sender, RoutedEventArgs e) {
        if (PeopleGrid.SelectedItem is not Person person || !ReadForm(out string name, out int age)) {
            return;
        }

        RunDatabaseAction(() => {
            bool updated = _database.UpdatePerson(person.Id, name, age);
            RefreshAfterChange(updated ? "Persoana a fost modificată." : "Persoana nu mai există în bază.");
        }, "Persoana nu a putut fi modificată.");
    }

    private void Delete_Click(object? sender, RoutedEventArgs e) {
        if (PeopleGrid.SelectedItem is not Person person) {
            return;
        }

        RunDatabaseAction(() => {
            bool deleted = _database.DeletePerson(person.Id);
            RefreshAfterChange(deleted ? "Persoana a fost ștearsă." : "Persoana nu mai există în bază.");
        }, "Persoana nu a putut fi ștearsă.");
    }

    private void PeopleGrid_SelectionChanged(object? sender, SelectionChangedEventArgs e) {
        Person? person = PeopleGrid.SelectedItem as Person;
        NameInput.Text = person?.Name ?? string.Empty;
        AgeInput.Text = person?.Age.ToString() ?? string.Empty;
        UpdateButton.IsEnabled = person is not null;
        DeleteButton.IsEnabled = person is not null;
    }

    private void ClearForm() {
        PeopleGrid.SelectedItem = null;
        NameInput.Text = string.Empty;
        AgeInput.Text = string.Empty;
    }

    private bool ReadForm(out string name, out int age) {
        name = NameInput.Text?.Trim() ?? string.Empty;
        age = 0;
        if (name.Length == 0) {
            MessageText.Text = "Introdu numele persoanei.";
            return false;
        }

        if (!int.TryParse(AgeInput.Text, out age) || age < 0) {
            MessageText.Text = "Introdu o vârstă întreagă, mai mare sau egală cu zero.";
            return false;
        }

        return true;
    }

    private int LoadPeople(string search) {
        List<Person> people = _database.FindPeople(search);
        ClearForm();
        PeopleGrid.ItemsSource = people;
        _activeSearch = search;
        return people.Count;
    }

    private void RefreshAfterChange(string message) {
        ClearForm();
        RunDatabaseAction(() => {
            PeopleGrid.ItemsSource = _database.FindPeople(_activeSearch);
            MessageText.Text = message;
        }, $"{message} Lista nu a putut fi reîncărcată.");
    }

    private void RunDatabaseAction(Action action, string errorMessage) {
        try {
            action();
        } catch (SqliteException exception) {
            MessageText.Text = $"{errorMessage} {exception.Message}";
        }
    }
}
