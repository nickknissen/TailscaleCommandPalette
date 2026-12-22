namespace TailscaleCommandPalette.Services;

/// <summary>
/// Answers with a made-up tailnet, so screenshots don't expose a real one.
/// Only used by DEMO_MODE builds.
/// </summary>
internal sealed class DemoTailscaleCli : ITailscaleCli
{
    public (int ExitCode, string Output, string Error) Execute(string arguments) => arguments switch
    {
        "status --json" => (0, StatusJson, string.Empty),
        "service list --json" => (0, ServicesJson, string.Empty),
        "up" or "down" => (0, string.Empty, string.Empty),
        _ => (1, string.Empty, $"The demo has no answer for 'tailscale {arguments}'."),
    };

    private const string StatusJson = """
        {
          "CurrentTailnet": { "Name": "demo-tail.ts.net" },
          "User": {
            "1": { "DisplayName": "Alice", "LoginName": "alice@example.com" },
            "2": { "DisplayName": "Bob", "LoginName": "bob@example.com" },
            "3": { "DisplayName": "CI", "LoginName": "ci@example.com" }
          },
          "Self": { "HostName": "alice-laptop", "DNSName": "alice-laptop.demo-tail.ts.net.", "OS": "windows", "UserID": 1, "Online": true, "TailscaleIPs": ["100.64.1.10", "fd7a:115c:a1e0::1"] },
          "Peer": {
            "a": { "HostName": "alice-desktop", "DNSName": "alice-desktop.demo-tail.ts.net.", "OS": "windows", "UserID": 1, "Online": true, "TailscaleIPs": ["100.64.1.20", "fd7a:115c:a1e0::2"] },
            "b": { "HostName": "alice-phone", "DNSName": "alice-phone.demo-tail.ts.net.", "OS": "android", "UserID": 1, "Online": true, "TailscaleIPs": ["100.64.1.30", "fd7a:115c:a1e0::3"] },
            "c": { "HostName": "alice-macbook", "DNSName": "alice-macbook.demo-tail.ts.net.", "OS": "macOS", "UserID": 1, "Online": false, "TailscaleIPs": ["100.64.1.40", "fd7a:115c:a1e0::4"] },
            "d": { "HostName": "homelab-pi", "DNSName": "homelab-pi.demo-tail.ts.net.", "OS": "linux", "UserID": 1, "Online": true, "sshHostKeys": ["ssh-ed25519 demo"], "TailscaleIPs": ["100.64.4.1", "fd7a:115c:a1e0::200"] },
            "e": { "HostName": "bob-laptop", "DNSName": "bob-laptop.demo-tail.ts.net.", "OS": "linux", "UserID": 2, "Online": true, "TailscaleIPs": ["100.64.2.10", "fd7a:115c:a1e0::10"] },
            "f": { "HostName": "exit-node-eu", "DNSName": "exit-node-eu.demo-tail.ts.net.", "OS": "linux", "UserID": 2, "Online": true, "ExitNodeOption": true, "TailscaleIPs": ["100.64.5.1", "fd7a:115c:a1e0::300"] },
            "g": { "HostName": "ci-runner", "DNSName": "ci-runner.demo-tail.ts.net.", "OS": "linux", "UserID": 3, "Online": true, "TailscaleIPs": ["100.64.3.100", "fd7a:115c:a1e0::100"] },
            "h": { "HostName": "warehouse-pi", "DNSName": "warehouse-pi.demo-tail.ts.net.", "OS": "linux", "UserID": 3, "Online": false, "TailscaleIPs": ["100.64.6.1", "fd7a:115c:a1e0::400"] }
          }
        }
        """;

    private const string ServicesJson = """
        [
          { "Name": "svc:docs", "Hostname": "docs.demo-tail.ts.net", "Ports": ["tcp:443"], "Addrs": ["100.64.10.1", "fd7a:115c:a1e0::a01"] },
          { "Name": "svc:git", "Hostname": "git.demo-tail.ts.net", "Ports": ["tcp:443", "tcp:22"], "Addrs": ["100.64.10.2", "fd7a:115c:a1e0::a02"] },
          { "Name": "svc:grafana", "Hostname": "grafana.demo-tail.ts.net", "Ports": ["tcp:443"], "Addrs": ["100.64.10.3", "fd7a:115c:a1e0::a03"] },
          { "Name": "svc:home-assistant", "Hostname": "home-assistant.demo-tail.ts.net", "Ports": ["tcp:443"], "Addrs": ["100.64.10.4", "fd7a:115c:a1e0::a04"] },
          { "Name": "svc:photos", "Hostname": "photos.demo-tail.ts.net", "Ports": ["tcp:443"], "Addrs": ["100.64.10.5", "fd7a:115c:a1e0::a05"] },
          { "Name": "svc:postgres", "Hostname": "postgres.demo-tail.ts.net", "Ports": ["tcp:5432"], "Addrs": ["100.64.10.6", "fd7a:115c:a1e0::a06"] }
        ]
        """;
}
