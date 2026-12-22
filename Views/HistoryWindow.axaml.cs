using System;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.Media.Imaging;
using ClipboardApp.Models;
using ClipboardApp.Services;

namespace ClipboardApp;

public partial class HistoryWindow : Window
{
    private readonly ClipboardHistory? _history;
    
    public HistoryWindow()
    {
        InitializeComponent();
    }
    
    public HistoryWindow(ClipboardHistory history) : this()  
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
        if (HistoryList.SelectedItem is not ClipItem item) return;
        if (Clipboard is null) return;

        if (item.IsImage)
        {
            // full-size image for pasting (not the thumbnail); no `using`, the clipboard may still need it
            var bitmap = new Bitmap(item.ImagePath!);
            await Clipboard.SetBitmapAsync(bitmap);
        }
        else
        {
            await Clipboard.SetTextAsync(item.Text);
        }

        Hide();
    }
}