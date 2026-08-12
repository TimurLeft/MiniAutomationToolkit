using MiniAutomationToolkit.Core.Models;
using MiniAutomationToolkit.Core.Repositories;

var csvPath = Path.Combine(AppContext.BaseDirectory, "data", "products.csv");
var products = ProductRepository.LoadFromCsv(csvPath);

Console.WriteLine($"Loaded products: {products.Count}");

// Food дешевле 10
Console.WriteLine("Food under 10:");
var food10 = ProductRepository.GetAffordableProducts(products, ProductCategory.Food, 10);
if (food10.Count == 0)
{
    Console.WriteLine("No products found");
}
else
{
    foreach (var name in food10)
    {
        Console.WriteLine($"- {name}");
    }
}

// Food дешевле 1
Console.WriteLine("Food under 1:");
var food1 = ProductRepository.GetAffordableProducts(products, ProductCategory.Food, 1);
if (food1.Count == 0)
{
    Console.WriteLine("No products found");
}
else
{
    foreach (var name in food1)
    {
        Console.WriteLine($"- {name}");
    }
}