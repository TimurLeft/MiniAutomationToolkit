using MiniAutomationToolkit.Core.Models;

namespace MiniAutomationToolkit.Core.Services;

public static class DiscountCalculator
{
    public static decimal CalculateDiscount(decimal orderAmount, ClientType clientType)
    {
        if (orderAmount < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(orderAmount),
                "Order amount cannot be negative.");
        }

        decimal rate = clientType switch
        {
            ClientType.Vip => 0.15m,
            ClientType.Premium => orderAmount > 1000 ? 0.10m : 0.05m,
            ClientType.Regular => orderAmount > 1000 ? 0.05m : 0m,
            _ => 0m
        };

        return orderAmount * rate;
    }
}