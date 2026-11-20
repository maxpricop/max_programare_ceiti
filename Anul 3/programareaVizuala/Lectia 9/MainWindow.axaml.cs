using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using ProductManagement.Models;

namespace ProductManagement {
    public partial class MainWindow : Window {
        private readonly ObservableCollection<Product> products = [];

        public MainWindow() {
            InitializeComponent();

            ProductsGrid.ItemsSource = products;
            FilePathTextBox.Text = Path.Combine("Data", "produse.csv");
        }

        // Adding and deleting products.
        private void Add_Click(object? sender, RoutedEventArgs e) {
            try {
                Product product = new(IdTextBox.Text, NameTextBox.Text,
                    CategoryTextBox.Text, PriceTextBox.Text, QuantityTextBox.Text);

                if (products.Any(existingProduct => existingProduct.Id == product.Id)) {
                    throw new FormatException($"ID-ul {product.Id} există deja.");
                }

                products.Add(product);

                IdTextBox.Clear();
                NameTextBox.Clear();
                CategoryTextBox.Clear();
                PriceTextBox.Clear();
                QuantityTextBox.Clear();
                _ = IdTextBox.Focus();

                ShowMessage($"Produs adăugat. Produse în listă: {products.Count}.");
            } catch (FormatException ex) {
                ShowMessage(ex.Message, true);
            }
        }

        private void Delete_Click(object? sender, RoutedEventArgs e) {
            if (ProductsGrid.SelectedItem is not Product product) {
                ShowMessage("Selectați un produs din tabel.", true);

                return;
            }

            _ = products.Remove(product);

            ShowMessage($"Produs șters. Produse în listă: {products.Count}.");
        }

        private void Import_Click(object? sender, RoutedEventArgs e) {
            try {
                string filePath = GetFilePath();
                List<Product> importedProducts = (sender as Button)?.Name switch {
                    nameof(ImportTxtButton) => ProductTxt.Import(filePath),
                    nameof(ImportXmlButton) => ProductXml.Import(filePath),
                    nameof(ImportJsonButton) => ProductJson.Import(filePath),
                    _ => ProductCsv.Import(filePath)
                };

                products.Clear();

                foreach (Product product in importedProducts) {
                    products.Add(product);
                }

                ShowMessage($"Import reușit. Produse în listă: {products.Count}.\nFișier: {filePath}");
            } catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or
                                        FormatException or ArgumentException or NotSupportedException) {
                ShowError(ex);
            }
        }

        private void Export_Click(object? sender, RoutedEventArgs e) {
            try {
                string filePath = GetFilePath();

                switch ((sender as Button)?.Name) {
                    case nameof(ExportTxtButton):
                        ProductTxt.Export(filePath, products);
                        break;
                    case nameof(ExportXmlButton):
                        ProductXml.Export(filePath, products);
                        break;
                    case nameof(ExportJsonButton):
                        ProductJson.Export(filePath, products);
                        break;
                    default:
                        ProductCsv.Export(filePath, products);
                        break;
                }

                ShowMessage($"Export reușit. Produse salvate: {products.Count}.\nFișier: {filePath}");
            } catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or
                                        FormatException or ArgumentException or NotSupportedException) {
                ShowError(ex);
            }
        }

        private string GetFilePath() {
            string filePath = FilePathTextBox.Text?.Trim() ?? "";

            if (filePath.Length == 0) {
                throw new ArgumentException("Calea fișierului este goală.");
            }

            string fullPath = Path.GetFullPath(filePath, AppContext.BaseDirectory);
            FilePathTextBox.Text = fullPath;
            FilePathTextBox.CaretIndex = fullPath.Length;

            return fullPath;
        }

        private void ShowError(Exception ex) {
            string message = ex switch {
                FileNotFoundException => "Fișierul nu a fost găsit.",
                DirectoryNotFoundException => "Folderul nu a fost găsit.",
                UnauthorizedAccessException => "Nu aveți permisiunea de acces la fișier.",
                IOException => $"Eroare la accesarea fișierului: {ex.Message}",
                ArgumentException or NotSupportedException => "Introduceți o cale validă pentru fișier.",
                _ => ex.Message
            };

            ShowMessage(message, true);
        }

        private void ShowMessage(string text, bool isError = false) {
            MessageText.Text = text;
            MessageText.Foreground = isError ? Brushes.DarkRed : Brushes.Black;
        }
    }
}
