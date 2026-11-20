using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace ProductManagement.Models {
    public partial class Product {
        public int Id {
            get;
            set;
        }

        public string Name {
            get;
            set;
        } = "";

        public string Category {
            get;
            set;
        } = "";

        public decimal Price {
            get;
            set;
        }

        public int Quantity {
            get;
            set;
        }

        public Product(
            string? id,
            string? name,
            string? category,
            string? price,
            string? quantity) {
            if (!int.TryParse(id, out int parsedId)) {
                throw new FormatException("ID-ul trebuie să fie un număr întreg pozitiv.");
            }

            if (!decimal.TryParse(price, out decimal parsedPrice)) {
                throw new FormatException("Introduceți un preț numeric valid.");
            }

            if (!int.TryParse(quantity, out int parsedQuantity)) {
                throw new FormatException("Cantitatea trebuie să fie un număr întreg nenegativ.");
            }

            Id = parsedId;
            Name = name?.Trim() ?? "";
            Category = category?.Trim() ?? "";
            Price = parsedPrice;
            Quantity = parsedQuantity;

            Validate();
        }

        [JsonConstructor]
        public Product(int id, string? name, string? category, decimal price, int quantity) {
            Id = id;
            Name = name?.Trim() ?? "";
            Category = category?.Trim() ?? "";
            Price = price;
            Quantity = quantity;

            Validate();
        }

        public void Validate() {
            if (Id <= 0) {
                throw new FormatException("ID-ul trebuie să fie un număr întreg pozitiv.");
            }

            if (string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(Category)) {
                throw new FormatException("Denumirea și categoria sunt obligatorii.");
            }

            if (InvalidCsvCharactersRegex().IsMatch(Name) ||
                InvalidCsvCharactersRegex().IsMatch(Category)) {
                throw new FormatException("Denumirea și categoria nu pot conține virgule, ghilimele sau linii noi.");
            }

            if (Price <= 0) {
                throw new FormatException("Prețul trebuie să fie mai mare decât zero.");
            }

            if (Quantity < 0) {
                throw new FormatException("Cantitatea trebuie să fie un număr întreg nenegativ.");
            }
        }

        internal static void ValidateList(IEnumerable<Product?> products) {
            HashSet<int> productIds = [];

            foreach (Product? product in products) {
                if (product is null) {
                    throw new FormatException("Lista conține un produs lipsă.");
                }

                product.Validate();

                if (!productIds.Add(product.Id)) {
                    throw new FormatException($"ID-ul {product.Id} este duplicat.");
                }
            }
        }

        [GeneratedRegex("[,\"\\r\\n]")]
        private static partial Regex InvalidCsvCharactersRegex();
    }
}
