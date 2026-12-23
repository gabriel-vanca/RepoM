namespace RepoM.Api.IO;

using System;
using System.Diagnostics;
using System.IO;
using Microsoft.Extensions.Logging;

public static class ProcessHelper
{
    public static void StartProcess(string process, string arguments, ILogger logger)
    {
        try
        {
            Process.Start(process, arguments);
            return;
        }
        catch (Exception)
        {
            // swallow, retry below.
        }

        try
        {
            Process.Start(CreateShellStartInfo(process, arguments));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to start process {Process} with arguments {Arguments}", process, arguments);
        }
    }

    internal static ProcessStartInfo CreateShellStartInfo(string process, string arguments)
    {
        return new ProcessStartInfo(process, arguments)
            {
                UseShellExecute = true,
                WindowStyle = IsCommand(process) ? ProcessWindowStyle.Hidden : ProcessWindowStyle.Normal,
            };
    }

    // Commands open a console window when launched through the shell.
    // Folders, files and URLs must stay visible.
    private static bool IsCommand(string process)
    {
        var target = process.Trim('"');
        var extension = Path.GetExtension(target);

        if (extension.Equals(".cmd", StringComparison.OrdinalIgnoreCase) ||
            extension.Equals(".bat", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        return extension.Length == 0 && target.IndexOfAny(['\\', '/', ':']) < 0;
    }
}