using System;
using System.Collections.ObjectModel;
using ClipboardApp.Models;
using System.Linq;

namespace ClipboardApp.Services;

public class ClipboardHistory
{
    private readonly ObservableCollection<ClipItem> _items = new();
    public ReadOnlyObservableCollection<ClipItem> Items { get; }
    public event Action? Changed;

    public int MaxItems { get; }

    private int PinnedCount => _items.Count(i => i.IsPinned);

    public ClipboardHistory(int maxItems = 20)
    {
        if (maxItems < 1) throw new ArgumentOutOfRangeException(nameof(maxItems), "Must be at least 1.");
        MaxItems = maxItems;
        Items = new ReadOnlyObservableCollection<ClipItem>(_items);
        _items.CollectionChanged += (_, _) => Changed?.Invoke();
    }

    public bool Add(ClipItem? item)
    {
        if (item is null) return false;
        if (!item.IsImage && string.IsNullOrWhiteSpace(item.Text)) return false;
        
        var index = _items.IndexOf(item);
        
        if (index >= 0 && _items[index].IsPinned) return false;
        
        if (index == PinnedCount) return false;

        if (index >= 0)
        {
            _items.Move(index, PinnedCount);
        }
        else
        {
            _items.Insert(PinnedCount, item);
        }

        if (_items.Count > MaxItems)
        {
            for (int i = _items.Count - 1; i >= 0; i--)
            {
                if (!_items[i].IsPinned)
                {
                    _items.RemoveAt(i);
                    break;
                }
            }
        }

        return true;
    }

    public bool RemoveAt(int index)
    {
        if (index < 0 || index >= _items.Count) return false;
        _items.RemoveAt(index);
        return true;
    }

    /// <summary>Empties the history.</summary>
    public void Clear()
    {
        var pinned = PinnedCount;
        while (_items.Count > pinned) _items.RemoveAt(_items.Count - 1);
    }

    // Input: the item to remove. Output: true if it was found and removed.
    public bool Remove(ClipItem item)
    {
        return RemoveAt(_items.IndexOf(item));
    }

    public bool TogglePin(ClipItem item)
    {
        if (item.IsImage) return false;
        var index = _items.IndexOf(item);
        if (index < 0) return false;
        var updated = _items[index] with { IsPinned = !_items[index].IsPinned };
        _items.RemoveAt(index);
        
        if (updated.IsPinned) _items.Insert(0, updated);
        else _items.Insert(PinnedCount, updated);
        return true;
    }
}
