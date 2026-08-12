using MiniAutomationToolkit.Core.Pages;

var pages = new List<BasePage>
{
    new LoginPage(),
    new HomePage()
};

foreach (var page in pages)
{
    page.Load();
}

// проверка уникальности URL через LINQ
var uniqueUrlCount = pages.Select(p => p.Url).Distinct().Count();

if (uniqueUrlCount != pages.Count)
{
    throw new InvalidOperationException("Duplicate page URLs found.");
}

Console.WriteLine("All page URLs are unique");