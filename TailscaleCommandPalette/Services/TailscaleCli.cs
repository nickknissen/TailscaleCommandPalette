using System.Diagnostics;

namespace TailscaleCommandPalette.Services;

internal sealed class TailscaleCli : ITailscaleCli
{
    public (int ExitCode, string Output, string Error) Execute(string arguments)
    {
        var startInfo = new ProcessStartInfo
        {
            FileName = "tailscale",
            Arguments = arguments,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true,
        };

        using var process = Process.Start(startInfo);
        if (process is null)
        {
            return (-1, string.Empty, "Failed to start tailscale process.");
        }

        var output = process.StandardOutput.ReadToEnd();
        var error = process.StandardError.ReadToEnd();
        process.WaitForExit();
        return (process.ExitCode, output, error);
    }
}
