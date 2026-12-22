using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using ClipboardApp.Services;
using Avalonia.Threading;

namespace ClipboardApp;

public partial class App : Application
{
    private HistoryWindow? _window;
    private ClipboardHistory? _history;
    private ClipboardWatcher? _watcher;
    private HotkeyServices? _hotkeys;
    private HistoryStorage? _historyStorage;
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.ShutdownMode = ShutdownMode.OnExplicitShutdown;
            _history = new ClipboardHistory(20);
            _historyStorage = new HistoryStorage();

            var saved = _historyStorage.Load();
            saved.Reverse();
            foreach (var item in saved)
            {
                _history.Add(item);
            }
            _history.Items.CollectionChanged += (_, _) => _historyStorage.Save(_history.Items);
            _window = new HistoryWindow(_history);
            _watcher = new ClipboardWatcher(_window.Clipboard!, TimeSpan.FromMilliseconds(500));
            _watcher.ClipboardChanged += text => _history.Add(text);
            
            _watcher.Start();
            _hotkeys = new HotkeyServices();
            _hotkeys.HotKeyPressed += () => Dispatcher.UIThread.Post(() => { _window?.Show(); _window?.Activate();});
            _hotkeys.Start();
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
        (ApplicationLifetime as IClassicDesktopStyleApplicationLifetime)?.Shutdown();
    }
}