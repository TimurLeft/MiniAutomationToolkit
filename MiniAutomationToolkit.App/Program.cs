using MiniAutomationToolkit.Core.Validation;

int[] testValues = { 5, -5, 0 };

foreach (int value in testValues)
{
    try
    {
        Guard.EnsurePositive(value);
        Console.WriteLine($"{value} is valid");
    }
    catch (ValidationException ex)
    {
        Console.WriteLine($"Caught: {ex.Message}");
    }
}