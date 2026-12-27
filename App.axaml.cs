using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using ClipboardApp.Services;
using Avalonia.Threading;
using ClipboardApp.Models;

namespace ClipboardApp;

public partial class App : Application
{
    private HistoryWindow? _window;
    private ClipboardHistory? _history;
    private ClipboardWatcher? _watcher;
    private HotkeyServices? _hotkeys;
    private HistoryStorage? _historyStorage;
    private ImageStore? _imageStore;
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.ShutdownMode = ShutdownMode.OnExplicitShutdown;
            _imageStore = new ImageStore();
            _history = new ClipboardHistory(20);
            _historyStorage = new HistoryStorage();

            var saved = _historyStorage.Load();
            saved.Reverse();
            foreach (var entry in saved)
            {
                var item = ClipItem.FromText(entry.Text);
                _history.Add(item);
                if (entry.Pinned) _history.TogglePin(item);
            }
            _history.Changed += () => 
                _historyStorage.Save(
                    _history.Items
                        .Where(item => !item.IsImage)
                        .Select(item => new SavedItem(item.Text!, item.IsPinned))
                    );
            _window = new HistoryWindow(_history);
            _watcher = new ClipboardWatcher(_window.Clipboard!, TimeSpan.FromMilliseconds(500), _imageStore );
            _watcher.ClipboardChanged += item => _history.Add(item);
            
            _watcher.Start();
            _hotkeys = new HotkeyServices();
            _hotkeys.HotKeyPressed += () => Dispatcher.UIThread.Post(() => { _window?.Show(); _window?.Activate();});
            _hotkeys.Start();
            _window?.ShowAtCorner();
        }
        base.OnFrameworkInitializationCompleted();
    }

    private void ShowHistory_Click(object? sender, EventArgs e)
    {

        _window?.Show();
        _window?.Activate();
    }

    private void Quit_Click(object? sender, EventArgs e)
    {
        _watcher?.Dispose();
        _hotkeys?.Dispose();
        _imageStore?.DeleteAll();
        (ApplicationLifetime as IClassicDesktopStyleApplicationLifetime)?.Shutdown();
    }
    private void ClearHistory_Click(object? sender, EventArgs e)
    {
        _history?.Clear();
        _imageStore?.DeleteAll();
    }
}