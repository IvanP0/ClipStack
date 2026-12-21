using System;
using System.Collections.ObjectModel;

namespace ClipboardApp.Services;

public class ClipboardHistory
{

    public ObservableCollection<string> Items { get; } = new();

    public int MaxItems { get; }

    public ClipboardHistory(int maxItems = 20)
    {
        if (maxItems < 1) throw new ArgumentOutOfRangeException(nameof(maxItems), "Must be at least 1.");
        MaxItems = maxItems;
    }

    public bool Add(string? text)
    {
        if (string.IsNullOrWhiteSpace(text)) return false;

        if (Items.Count > 0 && Items[0] == text) return false;

        if (Items.Contains(text))
        {
            Items.Move(Items.IndexOf(text), 0);
        } else Items.Insert(0, text);
        
        if (Items.Count > MaxItems) Items.RemoveAt(Items.Count - 1);

        return true;
    }

    /// <summary>Removes the item at the given position.</summary>
    /// <returns>true if removed, false if the index was out of range.</returns>
    public bool RemoveAt(int index)
    {
        if (index < 0 || index >= Items.Count) return false;
        Items.RemoveAt(index);
        return true;
    }

    /// <summary>Empties the history.</summary>
    public void Clear()
    {
        Items.Clear();
    }
}