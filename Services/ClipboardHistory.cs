using System;
using System.Collections.ObjectModel;
using ClipboardApp.Models;

namespace ClipboardApp.Services;

public class ClipboardHistory
{

    public ObservableCollection<ClipItem> Items { get; } = new();

    public int MaxItems { get; }

    public ClipboardHistory(int maxItems = 20)
    {
        if (maxItems < 1) throw new ArgumentOutOfRangeException(nameof(maxItems), "Must be at least 1.");
        MaxItems = maxItems;
    }

    public bool Add(ClipItem? item)
    {
        if (item is null) return false;
        if (!item.IsImage && string.IsNullOrWhiteSpace(item.Text)) return false;
        
        var index = Items.IndexOf(item);
        
        if (Items.Count > 0 && index == 0) return false;
        
        if (index >= 0)
        {
            Items.Move(index, 0);
        } else
        {
            Items.Insert(0, item);
        }
        
        if (Items.Count > MaxItems) Items.RemoveAt(Items.Count - 1);

        return true;
    }
    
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
    // Input: the item to remove. Output: true if it was found and removed.
    public bool Remove(ClipItem item)
    {
        return RemoveAt(Items.IndexOf(item));

    }
}