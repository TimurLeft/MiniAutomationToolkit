namespace MiniAutomationToolkit.Core.Helpers;

public static class FileSearcher
{
    public static string FindFirstScreenshot(List<string> fileNames)
    {
        var screenshots = fileNames.Where(name => name.ToLower().EndsWith(".png"));

        if (!screenshots.Any())
        {
            throw new FileNotFoundException("No screenshots found in the provided list.");
        }

        return screenshots.FirstOrDefault();
    }
}