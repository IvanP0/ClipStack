using Avalonia.Input.Platform;
using Avalonia.Threading;
using System;
using ClipboardApp.Models;


namespace ClipboardApp.Services;

public class ClipboardWatcher : IDisposable
{
    private readonly IClipboard _clipboard;
    private readonly DispatcherTimer _timer;
    private string? _lastText;
    private bool _busy;                       // prevents overlapping ticks
    private readonly ImageStore _images;
    private string? _lastImageHash;
    public event Action<ClipItem>? ClipboardChanged;
    
    public ClipboardWatcher(IClipboard clipboard, TimeSpan interval, ImageStore images)
    {
        _clipboard = clipboard;
        _images = images;
        
        _timer = new DispatcherTimer
        {
            Interval = interval
        };
        _timer.Tick += OnTick;
    }

    public void Start() { _timer.Start(); }
    public void Stop()  { _timer.Stop(); }
    
    private async void OnTick(object? sender, EventArgs e)
    {
        if (_busy) return;
        _busy = true;
        try
        {
            var text = await _clipboard.TryGetTextAsync();

            if (!string.IsNullOrWhiteSpace(text))
            {
                if (text != _lastText)
                {
                    _lastText = text;
                    _lastImageHash = null;
                    ClipboardChanged?.Invoke(ClipItem.FromText(text));
                }

                return;
            }

            using var bitmap = await _clipboard.TryGetBitmapAsync();
            if (bitmap is null) return;
            
            var (bytes, hash) = _images.Encode(bitmap);

            if (hash == _lastImageHash) return;
            
            _lastImageHash = hash;
            _lastText = null;
            var path = _images.Save(bytes, hash);
            ClipboardChanged?.Invoke(ClipItem.FromImage(path));


        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Clipboard read failed: {ex.Message}");
        }
        finally
        {
            _busy = false;
        }

    }

    public void Dispose()
    {
        Stop();
        _timer.Tick -= OnTick;
    }
    
}