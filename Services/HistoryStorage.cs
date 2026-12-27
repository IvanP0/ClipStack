using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using ClipboardApp.Models;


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

    public List<SavedItem> Load()
    {
        if (!File.Exists(_filePath)) return new List<SavedItem>();
        try
        {
            var json = File.ReadAllText(_filePath);
            var list = new List<SavedItem>();
            using var doc = JsonDocument.Parse(json);
            if (doc.RootElement.ValueKind != JsonValueKind.Array) return list;
            
            foreach (var el in doc.RootElement.EnumerateArray())
            {
                if (el.ValueKind == JsonValueKind.String) list.Add(new SavedItem(el.GetString()!, false));
                else if (el.ValueKind == JsonValueKind.Object)
                {
                    var saved = el.Deserialize<SavedItem>();
                    if (saved is not null) list.Add(saved);
                }
            }

            return list;
        }
        catch (JsonException ex)
        {
            System.Diagnostics.Debug.WriteLine($"The Json returned a invalid value: {ex.Message}");
            return new List<SavedItem>();
        }
        catch (IOException ex)
        {
            System.Diagnostics.Debug.WriteLine($"There was an issue reading the file: {ex.Message}");
            return new List<SavedItem>();
        }
        catch (UnauthorizedAccessException ex)
        {
            System.Diagnostics.Debug.WriteLine($"No permission to read the history file: {ex.Message}");
            return new List<SavedItem>();
        }

    }

    public void Save(IEnumerable<SavedItem> items)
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