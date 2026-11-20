using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using ProductManagement.Models;

namespace ProductManagement {
    public static class ProductJson {
        private static readonly JsonSerializerOptions options = new() {
            WriteIndented = true,
            RespectRequiredConstructorParameters = true
        };

        public static List<Product> Import(string filePath) {
            using FileStream file = File.OpenRead(filePath);

            try {
                List<Product> products = JsonSerializer.Deserialize<List<Product>>(file, options)
                    ?? throw new FormatException("Fișierul JSON trebuie să conțină o listă de produse.");

                Product.ValidateList(products);

                return products;
            } catch (JsonException ex) {
                throw new FormatException("Fișierul JSON are o structură invalidă sau câmpuri incomplete.", ex);
            }
        }

        public static void Export(string filePath, IEnumerable<Product> products) {
            List<Product> list = [.. products];
            Product.ValidateList(list);

            File.WriteAllText(filePath, JsonSerializer.Serialize(list, options));
        }
    }
}
