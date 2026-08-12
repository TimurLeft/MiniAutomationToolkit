using MiniAutomationToolkit.Core.Models;

namespace MiniAutomationToolkit.Core.Repositories;

public static class ProductRepository
{
    public static List<Product> LoadFromCsv(string filePath)
    {
        var products = new List<Product>();
        var lines = File.ReadAllLines(filePath);

        // начинаем с i = 1, пропуская заголовок (строка 0)
        for (int i = 1; i < lines.Length; i++)
        {
            var line = lines[i];

            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            var parts = line.Split(';');

            // физический номер строки в файле: заголовок = строка 1, значит i+1
            int lineNumber = i + 1;

            if (parts.Length != 3
                || string.IsNullOrWhiteSpace(parts[0])
                || string.IsNullOrWhiteSpace(parts[1])
                || string.IsNullOrWhiteSpace(parts[2]))
            {
                throw new InvalidDataException($"Invalid data at line {lineNumber}: {line}");
            }

            var name = parts[0].Trim();

            if (!decimal.TryParse(parts[1].Trim(), out var price) || price < 0)
            {
                throw new InvalidDataException($"Invalid price at line {lineNumber}: {line}");
            }

            if (!Enum.TryParse<ProductCategory>(parts[2].Trim(), true, out var category))
            {
                throw new InvalidDataException($"Invalid category at line {lineNumber}: {line}");
            }

            products.Add(new Product(name, price, category));
        }

        return products;
    }

    public static List<string> GetAffordableProducts(
        IEnumerable<Product> products,
        ProductCategory category,
        decimal maxPrice)
    {
        return products
            .Where(p => p.Category == category)
            .Where(p => p.Price < maxPrice)
            .OrderBy(p => p.Price)
            .ThenBy(p => p.Name)
            .Select(p => p.Name)
            .ToList();
    }
}
