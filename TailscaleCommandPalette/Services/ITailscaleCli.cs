namespace TailscaleCommandPalette.Services;

public interface ITailscaleCli
{
    (int ExitCode, string Output, string Error) Execute(string arguments);
}
