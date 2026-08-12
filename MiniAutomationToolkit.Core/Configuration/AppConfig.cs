namespace MiniAutomationToolkit.Core.Configuration;

public class AppConfig
{
    private readonly Dictionary<string, string> _settings = new();

    public AppConfig(string filePath)
    {
        var lines = File.ReadAllLines(filePath);

        foreach (var line in lines)
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            if (line.TrimStart().StartsWith("#"))
            {
                continue;
            }

            var parts = line.Split('=', 2);

            if (parts.Length != 2 || string.IsNullOrWhiteSpace(parts[0]))
            {
                throw new InvalidDataException($"Invalid configuration line: {line}");
            }

            var key = parts[0].Trim();
            var value = parts[1].Trim();

            if (_settings.ContainsKey(key))
            {
                throw new InvalidDataException($"Duplicate configuration key: {key}");
            }

            _settings[key] = value;
        }
    }

    public T GetSetting<T>(string key)
    {
        if (!_settings.ContainsKey(key))
        {
            throw new KeyNotFoundException($"Setting not found: {key}");
        }

        try
        {
            return (T)Convert.ChangeType(_settings[key], typeof(T));
        }
        catch
        {
            throw new InvalidDataException($"Cannot convert key '{key}' to type {typeof(T).Name}");
        }
    }
}