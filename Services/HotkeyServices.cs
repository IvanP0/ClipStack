using System;
using SharpHook;
using SharpHook.Data;

namespace ClipboardApp.Services;

public class HotkeyServices : IDisposable
{
    private readonly SimpleGlobalHook _hook = new();
    public event Action? HotKeyPressed;

    public void Start()
    {
        _hook.KeyPressed += OnKeyPressed;
        _hook.RunAsync();
    }

    private void OnKeyPressed(object? sender, KeyboardHookEventArgs e)
    {
        var mask = e.RawEvent.Mask;
        bool cmd = mask.HasMeta();
        bool shift = mask.HasShift();
        if (e.Data.KeyCode == KeyCode.VcV && cmd && shift)
        {
            HotKeyPressed?.Invoke();
        }
    }
    public void Dispose()
    {
        _hook.Dispose();
    }
}