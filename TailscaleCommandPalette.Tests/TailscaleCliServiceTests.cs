using System;
using System.Linq;
using TailscaleCommandPalette.Models;
using TailscaleCommandPalette.Services;
using Xunit;

namespace TailscaleCommandPalette.Tests;

public class TailscaleCliServiceTests
{
    [Fact]
    public void Demo_ListsDevicesWithSelfFirstAndOfflineLast()
    {
        var service = new TailscaleCliService(new DemoTailscaleCli());

        var devices = service.GetDevices();

        Assert.Equal(
            ["alice-laptop", "alice-desktop", "alice-phone", "bob-laptop", "ci-runner", "exit-node-eu", "homelab-pi", "alice-macbook", "warehouse-pi"],
            devices.Select(d => d.HostName));
        Assert.True(devices[0].IsSelf);
        Assert.All(devices, d => Assert.EndsWith(".demo-tail.ts.net", d.DNSName, StringComparison.Ordinal));
        Assert.All(devices, d => Assert.EndsWith("@example.com", d.UserLoginName, StringComparison.Ordinal));
    }

    [Fact]
    public void Demo_ListsOnlyOwnDevicesForCurrentUser()
    {
        var service = new TailscaleCliService(new DemoTailscaleCli());

        Assert.Equal(5, service.GetDevices(onlyCurrentUser: true).Count);
    }

    [Fact]
    public void Demo_ListsServices()
    {
        var (services, error) = new TailscaleCliService(new DemoTailscaleCli()).GetServices();

        Assert.Empty(error);
        Assert.Equal(["docs", "git", "grafana", "home-assistant", "photos", "postgres"], services.Select(s => s.DisplayName));
    }

    [Theory]
    [InlineData(true, "down")]
    [InlineData(false, "up")]
    public void ToggleConnection_RunsTheOppositeCommand(bool online, string expected)
    {
        var cli = new StubCli(arguments => arguments == "status --json"
            ? (0, $$"""{ "Self": { "HostName": "web", "Online": {{(online ? "true" : "false")}} } }""", string.Empty)
            : (0, string.Empty, string.Empty));

        Assert.True(new TailscaleCliService(cli).ToggleConnection().Success);
        Assert.Equal(expected, cli.LastArguments);
    }

    [Fact]
    public void GetStatus_ReportsWhenTailscaleIsNotRunning()
    {
        var cli = new StubCli(_ => (1, string.Empty, "failed to connect to local tailscaled; is Tailscale running?"));

        Assert.Equal(TailscaleErrorKind.NotRunning, new TailscaleCliService(cli).GetStatus().ErrorKind);
    }

    private sealed class StubCli(Func<string, (int ExitCode, string Output, string Error)> respond) : ITailscaleCli
    {
        public string? LastArguments { get; private set; }

        public (int ExitCode, string Output, string Error) Execute(string arguments)
        {
            LastArguments = arguments;
            return respond(arguments);
        }
    }
}
