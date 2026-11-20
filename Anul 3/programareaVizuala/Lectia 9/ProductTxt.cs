using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using ProductManagement.Models;

namespace ProductManagement {
    public static class ProductTxt {
        public static List<Product> Import(string filePath) {
            string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);

            if (lines.Length == 0) {
                throw new FormatException("Fișierul este gol.");
            }

            List<Product> products = [];
            HashSet<int> productIds = [];

            for (int lineIndex = 0; lineIndex < lines.Length; lineIndex++) {
                string[] fields = lines[lineIndex].Split(';');

                if (fields.Length != 5) {
                    throw new FormatException($"Linia {lineIndex + 1}: sunt necesare exact cinci câmpuri.");
                }

                try {
                    Product product = new(fields[0], fields[1], fields[2], fields[3], fields[4]);

                    if (!productIds.Add(product.Id)) {
                        throw new FormatException($"ID-ul {product.Id} este duplicat.");
                    }

                    products.Add(product);
                } catch (FormatException ex) {
                    throw new FormatException($"Linia {lineIndex + 1}: {ex.Message}", ex);
                }
            }

            return products;
        }

        public static void Export(string filePath, IEnumerable<Product> products) {
            List<string> lines = [];
            HashSet<int> productIds = [];

            foreach (Product product in products) {
                product.Validate();

                if (product.Name.Contains(';') || product.Category.Contains(';')) {
                    throw new FormatException(
                        "Denumirea și categoria nu pot conține punct și virgulă la exportul TXT.");
                }

                if (!productIds.Add(product.Id)) {
                    throw new FormatException($"ID-ul {product.Id} este duplicat.");
                }

                lines.Add($"{product.Id};{product.Name};{product.Category};{product.Price};{product.Quantity}");
            }

            File.WriteAllLines(filePath, lines, Encoding.UTF8);
        }
    }
}
