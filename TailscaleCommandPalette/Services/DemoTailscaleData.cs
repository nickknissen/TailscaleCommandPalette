using System.Collections.Generic;
using TailscaleCommandPalette.Models;

namespace TailscaleCommandPalette.Services;

/// <summary>
/// Made-up tailnet shown by DEMO_MODE builds, so screenshots don't expose a
/// real one. Never ships to end users.
/// </summary>
internal static class DemoTailscaleData
{
    public const string TailnetName = "demo-tail.ts.net";
    private const long SelfUserId = 1;

    public static TailscaleQueryResult Status() => new()
    {
        Status = new TailscaleStatus
        {
            IsConnected = true,
            TailnetName = TailnetName,
            SelfHostName = "alice-laptop",
            SelfDnsName = $"alice-laptop.{TailnetName}",
            SelfIPv4 = "100.64.1.10",
            SelfIPv6 = "fd7a:115c:a1e0::1",
            SelfUserId = SelfUserId,
            Devices =
            [
                Device("alice-laptop", "100.64.1.10", "fd7a:115c:a1e0::1", "windows", true, isSelf: true),
                Device("alice-desktop", "100.64.1.20", "fd7a:115c:a1e0::2", "windows", true),
                Device("alice-phone", "100.64.1.30", "fd7a:115c:a1e0::3", "android", true),
                Device("bob-laptop", "100.64.2.10", "fd7a:115c:a1e0::10", "linux", true, 2, "bob@example.com"),
                Device("ci-runner", "100.64.3.100", "fd7a:115c:a1e0::100", "linux", true, 3, "ci@example.com"),
                Device("exit-node-eu", "100.64.5.1", "fd7a:115c:a1e0::300", "linux", true, 2, "bob@example.com", exitNodeOption: true),
                Device("homelab-pi", "100.64.4.1", "fd7a:115c:a1e0::200", "linux", true, ssh: true),
                Device("alice-macbook", "100.64.1.40", "fd7a:115c:a1e0::4", "macOS", false),
                Device("warehouse-pi", "100.64.6.1", "fd7a:115c:a1e0::400", "linux", false, 3, "ci@example.com"),
            ],
        },
        ErrorKind = TailscaleErrorKind.None,
    };

    public static IReadOnlyList<TailscaleService> Services() =>
    [
        Service("docs", "100.64.10.1", "fd7a:115c:a1e0::a01", "tcp:443"),
        Service("git", "100.64.10.2", "fd7a:115c:a1e0::a02", "tcp:443", "tcp:22"),
        Service("grafana", "100.64.10.3", "fd7a:115c:a1e0::a03", "tcp:443"),
        Service("home-assistant", "100.64.10.4", "fd7a:115c:a1e0::a04", "tcp:443"),
        Service("photos", "100.64.10.5", "fd7a:115c:a1e0::a05", "tcp:443"),
        Service("postgres", "100.64.10.6", "fd7a:115c:a1e0::a06", "tcp:5432"),
    ];

    private static TailscaleDevice Device(string host, string ipv4, string ipv6, string os, bool online,
        long userId = SelfUserId, string login = "alice@example.com",
        bool isSelf = false, bool exitNodeOption = false, bool ssh = false) => new()
        {
            Id = host,
            HostName = host,
            DNSName = $"{host}.{TailnetName}",
            OS = os,
            TailscaleIPv4 = ipv4,
            TailscaleIPv6 = ipv6,
            Online = online,
            IsSelf = isSelf,
            ExitNodeOption = exitNodeOption,
            Ssh = ssh,
            UserId = userId,
            UserDisplayName = login,
            UserLoginName = login,
        };

    private static TailscaleService Service(string name, string ipv4, string ipv6, params string[] ports) => new()
    {
        Name = $"svc:{name}",
        Hostname = $"{name}.{TailnetName}",
        TailscaleIPv4 = ipv4,
        TailscaleIPv6 = ipv6,
        Ports = ports,
    };
}
