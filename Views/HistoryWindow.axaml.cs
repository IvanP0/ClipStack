using System;
using System.Linq;
using System.IO;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.Media.Imaging;
using ClipboardApp.Models;
using ClipboardApp.Services;
using Avalonia;
using System.Threading.Tasks;
using Avalonia.Controls.Shapes;
using Avalonia.Interactivity;
using Path = Avalonia.Controls.Shapes.Path;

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
        _history.Changed += () => CountText.Text = _history.Items.Count.ToString();

    }
    
    private async void HistoryList_DoubleTapped(object? sender, TappedEventArgs e)
    {
        if (HistoryList.SelectedItem is not ClipItem item) return;
        await CopyAndHideAsync(item);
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

        SearchBox.Text = string.Empty;
        Show();
        Activate();
        SearchBox.Focus();
    }

    private void SearchBox_TextChanged(object? sender, TextChangedEventArgs e) => ApplyFilter();
    
    private async Task CopyAndHideAsync(ClipItem item)
    {
        if (Clipboard is null) return;

        if (item.IsImage)
        {
            var bitmap = new Bitmap(item.ImagePath!);
            await Clipboard.SetBitmapAsync(bitmap);
        }
        else
        {
            await Clipboard.SetTextAsync(item.Text);
        }

        Hide();
    }
    
    private async void SearchBox_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter) return;
        
        var item = HistoryList.Items.OfType<ClipItem>().FirstOrDefault();
        
        if (item is null) return;
        e.Handled = true;
        await CopyAndHideAsync(item);

    }
    
    private void RemoveItem_Click(object? sender, RoutedEventArgs e)
    {
        if ((sender as MenuItem)?.DataContext is not ClipItem item) return;
        
        if (_history is null) return;
        
        _history.Remove(item);
        ApplyFilter();
    }
    
    private void ApplyFilter()
    {
        if (_history is null) return;
        
        var query = SearchBox.Text;
        if (string.IsNullOrWhiteSpace(query))
        {
            HistoryList.ItemsSource = _history.Items;
            return;
        }

        HistoryList.ItemsSource = _history.Items
            .Where(item => !item.IsImage && item.Text!.Contains(query, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }
    private void TogglePin_Click(object? sender, RoutedEventArgs e)
    {
        if ((sender as MenuItem)?.DataContext is not ClipItem item) return;
        _history?.TogglePin(item);
        ApplyFilter();
    }

    private void SaveImage_Click(object? sender, RoutedEventArgs e)
    {
        if ((sender as MenuItem)?.DataContext is not ClipItem item) return;
        if (!item.IsImage) return;
        try
        {
            var downloads = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                "Downloads");

            var file = $"ClipStack-{DateTime.Now:yyyyMMdd-HHmmss}.png";
            var destination = System.IO.Path.Combine(downloads, file);

            File.Copy(item.ImagePath!, destination);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            System.Diagnostics.Debug.WriteLine($"Could not save image: {ex.Message}");
        }
    }
    
    
}