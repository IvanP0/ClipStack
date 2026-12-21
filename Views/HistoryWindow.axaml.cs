using System;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Input.Platform;
using ClipboardApp.Services;

namespace ClipboardApp;

public partial class HistoryWindow : Window
{
    private readonly ClipboardHistory? _history;

    // Required by Avalonia's designer/previewer - keep it.
    public HistoryWindow()
    {
        InitializeComponent();
    }

    /// <param name="history">The shared history; its Items are shown in the list.</param>
    public HistoryWindow(ClipboardHistory history) : this()   // ': this()' runs the constructor above first
    {
        _history = history;
        HistoryList.ItemsSource = _history.Items;
        Closing += (sender, e) =>
        {
            if (e.CloseReason == WindowCloseReason.WindowClosing)
            {
                e.Cancel = true;
                Hide();
            }
        };

    }
    
    private async void HistoryList_DoubleTapped(object? sender, TappedEventArgs e)
    {
        if (HistoryList.SelectedItem is not string text) return;
        await Clipboard!.SetTextAsync(text);
        Hide();

    }
}