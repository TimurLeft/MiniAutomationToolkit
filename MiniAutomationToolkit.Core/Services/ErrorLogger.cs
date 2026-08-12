namespace MiniAutomationToolkit.Core.Services;

public class ErrorLogger
{
    public string? TryReadFile(string sourceFilePath, string logFilePath)
    {
        try
        {
            return File.ReadAllText(sourceFilePath);
        }
        catch (FileNotFoundException ex)
        {
            LogError(logFilePath, ex);
            return null;
        }
        catch (UnauthorizedAccessException ex)
        {
            LogError(logFilePath, ex);
            return null;
        }
    }

    private void LogError(string logFilePath, Exception ex)
    {
        string entry = $"{DateTime.Now} | {ex.GetType().Name} | {ex.Message}{Environment.NewLine}";
        File.AppendAllText(logFilePath, entry);
    }
}