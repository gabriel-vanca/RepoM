using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using Microsoft.Extensions.Logging;
using RepoM.Api.IO;

var lines = new List<string>();
var logger = new ListLogger(lines);
var before = Windows();

ProcessHelper.StartProcess(args[0], string.Empty, logger);
Thread.Sleep(8000);

var found = 0;
foreach (var window in Windows())
{
    if (!before.ContainsKey(window.Key))
    {
        lines.Add($"  new visible window: {window.Value}");
        found++;
    }
}

lines.Add($"  RESULT: {found} new visible window(s)");
File.AppendAllLines(args[1], lines);

static Dictionary<IntPtr, string> Windows()
{
    var result = new Dictionary<IntPtr, string>();
    Native.EnumWindows((handle, _) =>
    {
        if (Native.IsWindowVisible(handle))
        {
            var name = new StringBuilder(256);
            Native.GetClassName(handle, name, name.Capacity);
            var title = new StringBuilder(256);
            Native.GetWindowText(handle, title, title.Capacity);
            Native.GetWindowThreadProcessId(handle, out var id);
            var process = "?";
            try { process = Process.GetProcessById((int)id).ProcessName; } catch (ArgumentException) { }
            result[handle] = $"process={process} class={name} title={title}";
        }

        return true;
    }, IntPtr.Zero);
    return result;
}

internal static class Native
{
    public delegate bool EnumProc(IntPtr handle, IntPtr parameter);

    [DllImport("user32.dll")] public static extern bool EnumWindows(EnumProc callback, IntPtr parameter);
    [DllImport("user32.dll")] public static extern bool IsWindowVisible(IntPtr handle);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern int GetClassName(IntPtr handle, StringBuilder text, int count);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern int GetWindowText(IntPtr handle, StringBuilder text, int count);
    [DllImport("user32.dll")] public static extern uint GetWindowThreadProcessId(IntPtr handle, out uint processId);
}

internal sealed class ListLogger(List<string> lines) : ILogger
{
    public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

    public bool IsEnabled(LogLevel logLevel) => true;

    public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        => lines.Add($"  log {logLevel}: {formatter(state, exception)}");
}
