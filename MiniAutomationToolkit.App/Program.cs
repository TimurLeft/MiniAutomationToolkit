using MiniAutomationToolkit.Core.Models;

// создание
var user = new UserDto("Alex Smith", "alex@example.com");
Console.WriteLine($"Created user: {user.Name}, {user.Email}");

// Равенство объектов с одинаковыми значениями
var user2 = new UserDto("Alex Smith", "alex@example.com");
Console.WriteLine($"Users are equal: {user == user2}");

// Неизменяемость — эту строку раскомментировать нельзя, она не скомпилируется:
// user.Name = "Bob";   // ошибка компиляции — свойство только для чтения

// Некорректные данные — все ошибки перехватываются м, программа не падает
var invalidCases = new (string name, string email)[]
{
    ("", "alex@example.com"),          // пустое имя
    ("Alex Smith", ""),                 // пустой email
    ("Alex Smith", "alexexample.com"),  // нет @
    ("Alex Smith", "alex @example.com") // пробел в email
};

foreach (var (name, email) in invalidCases)
{
    try
    {
        var invalid = new UserDto(name, email);
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine($"Validation error: {ex.Message}");
    }
}