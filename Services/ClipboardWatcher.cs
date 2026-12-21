using Avalonia.Input.Platform;
using Avalonia.Threading;
using System;

namespace ClipboardApp.Services;

public class ClipboardWatcher : IDisposable
{
    private readonly IClipboard _clipboard;
    private readonly DispatcherTimer _timer;
    private string? _lastText;
    private bool _busy;                       // prevents overlapping ticks
    
    public event Action<string>? ClipboardChanged;
    
    public ClipboardWatcher(IClipboard clipboard, TimeSpan interval)
    {
        _clipboard = clipboard;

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

            if (!string.IsNullOrWhiteSpace(text) && text != _lastText)
            {
                _lastText = text;
                ClipboardChanged?.Invoke(text);
            }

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