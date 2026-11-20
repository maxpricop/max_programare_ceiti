using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml;
using System.Xml.Linq;
using ProductManagement.Models;

namespace ProductManagement {
    public static class ProductXml {
        public static List<Product> Import(string filePath) {
            using FileStream file = File.OpenRead(filePath);
            using XmlReader reader = XmlReader.Create(file);

            try {
                XElement? root = XDocument.Load(reader).Root;

                if (root is null || root.Name != "Products") {
                    throw new FormatException("Fișierul XML trebuie să aibă elementul rădăcină Products.");
                }

                if (HasUnexpectedText(root)) {
                    throw new FormatException("Elementul XML Products trebuie să conțină o listă de produse.");
                }

                List<Product> products = [];

                foreach (XElement row in root.Elements()) {
                    if (row.Name != "Product" || row.Elements().Count() != 5 || HasUnexpectedText(row)) {
                        throw new FormatException("Fiecare element Product trebuie să conțină exact cinci câmpuri.");
                    }

                    products.Add(new Product(
                        XmlConvert.ToInt32(ReadField(row, nameof(Product.Id))),
                        ReadField(row, nameof(Product.Name)),
                        ReadField(row, nameof(Product.Category)),
                        XmlConvert.ToDecimal(ReadField(row, nameof(Product.Price))),
                        XmlConvert.ToInt32(ReadField(row, nameof(Product.Quantity)))));
                }

                Product.ValidateList(products);

                return products;
            } catch (XmlException ex) {
                throw new FormatException("Fișierul XML are o structură invalidă.", ex);
            } catch (OverflowException ex) {
                throw new FormatException("Fișierul XML conține un număr prea mare sau prea mic.", ex);
            }
        }

        public static void Export(string filePath, IEnumerable<Product> products) {
            List<Product> list = [.. products];
            Product.ValidateList(list);

            XElement root = new("Products", list.Select(static product => new XElement(
                "Product",
                new XElement(nameof(Product.Id), product.Id),
                new XElement(nameof(Product.Name), product.Name),
                new XElement(nameof(Product.Category), product.Category),
                new XElement(nameof(Product.Price), product.Price),
                new XElement(nameof(Product.Quantity), product.Quantity))));

            File.WriteAllText(filePath, root.ToString());
        }

        private static string ReadField(XElement row, string name) {
            XElement? field = row.Element(name);

            return field is null || field.HasElements
                ? throw new FormatException($"Câmpul XML {name} lipsește sau este invalid.")
                : field.Value;
        }

        private static bool HasUnexpectedText(XElement element) {
            return element.Nodes().OfType<XText>().Any(static text => !string.IsNullOrWhiteSpace(text.Value));
        }
    }
}
