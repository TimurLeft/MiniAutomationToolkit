using MiniAutomationToolkit.Core.Models;
using MiniAutomationToolkit.Core.Services;

var testCases = new (decimal amount, ClientType type)[]
{
    (500, ClientType.Vip),
    (2000, ClientType.Vip),
    (800, ClientType.Premium),
    (1000, ClientType.Premium),
    (1500, ClientType.Premium),
    (500, ClientType.Regular),
    (1500, ClientType.Regular),
    (1000, ClientType.Regular)
};

foreach (var (amount, type) in testCases)
{
    decimal discount = DiscountCalculator.CalculateDiscount(amount, type);
    Console.WriteLine($"Client: {type}, amount: {amount}, discount: {discount}");
}