using MiniAutomationToolkit.Core.Helpers;

var fileNames = new List<string>
{
    "screen_001.png", "error_2024.log", "screen_002.png", "debug.txt",
    "report.txt", "screen_003.PNG", "system.log", "notes.txt",
    "screen_004.png", "trace.log", "backup.txt", "screen_005.png",
    "info.log", "readme.txt", "screen_006.png", "warning.log",
    "data.txt", "screen_007.png", "output.log", "summary.txt"
};

string firstScreenshot = FileSearcher.FindFirstScreenshot(fileNames);
Console.WriteLine($"First screenshot: {firstScreenshot}");

var fileNamesWithoutScreenshots = new List<string>
{
    "error.log", "debug.txt", "system.log", "notes.txt", "report.txt"
};

try
{
    FileSearcher.FindFirstScreenshot(fileNamesWithoutScreenshots);
}
catch (FileNotFoundException ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}