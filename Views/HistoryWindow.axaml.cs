using System;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.Media.Imaging;
using ClipboardApp.Models;
using ClipboardApp.Services;
using Avalonia;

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
        // click anywhere outside → hide (like Spotlight)
        Deactivated += (_, _) => Hide();

// Esc → hide
        KeyDown += (_, e) =>
        {
            if (e.Key == Key.Escape) Hide();
        };

// keep the count badge in sync
        CountText.Text = _history.Items.Count.ToString();
        _history.Items.CollectionChanged += (_, _) => CountText.Text = _history.Items.Count.ToString();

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
    public void ShowAtCorner()
    {
        var screen = Screens.ScreenFromWindow(this) ?? Screens.Primary;
        if (screen is not null)
        {
            var area = screen.WorkingArea;        // screen area minus the menu bar and Dock, in PIXELS
            var scale = screen.Scaling;           // 2.0 on a Retina display
            var widthPx = (int)(Width * scale);   // window Width is in "logical" units → convert to pixels
            var gap = (int)(8 * scale);

            Position = new PixelPoint(area.Right - widthPx - gap, area.Y + gap);
        }

        Show();
        Activate();
    }
}