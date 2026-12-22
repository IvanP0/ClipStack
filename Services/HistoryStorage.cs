using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;


namespace ClipboardApp.Services;

public class HistoryStorage
{
    private readonly string _filePath;

    public HistoryStorage()
    {
        var baseDir = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        var appDir = Path.Combine(baseDir, "ClipboardApp");
        Directory.CreateDirectory(appDir);
        _filePath = Path.Combine(appDir, "history.json");
    }

    public List<string> Load()
    {
        if (!File.Exists(_filePath)) return new List<string>();
        try
        {
            var json = File.ReadAllText(_filePath);
            return JsonSerializer.Deserialize<List<string>>(json) ?? new List<string>();
        }
        catch (JsonException ex)
        {
            System.Diagnostics.Debug.WriteLine($"The Json returned a invalid value: {ex.Message}");
            return new List<string>();
        }
        catch (IOException ex)
        {
            System.Diagnostics.Debug.WriteLine($"There was an issue reading the file: {ex.Message}");
            return new List<string>();
        }
        catch (UnauthorizedAccessException ex)
        {
            System.Diagnostics.Debug.WriteLine($"No permission to read the history file: {ex.Message}");
            return new List<string>();
        }

    }

    public void Save(IEnumerable<string> items)
    {
        try
        {
            var json = JsonSerializer.Serialize(items, new JsonSerializerOptions{WriteIndented = true});
            File.WriteAllText(_filePath, json);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            System.Diagnostics.Debug.WriteLine($"Could not save history file: {ex.Message}");
        }

    }
}