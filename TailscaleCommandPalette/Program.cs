// Copyright (c) Microsoft Corporation
// The Microsoft Corporation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using Microsoft.CommandPalette.Extensions;
using Shmuelie.WinRTServer;
using Shmuelie.WinRTServer.CsWinRT;
using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace TailscaleCommandPalette;

public class Program
{
    [MTAThread]
    public static void Main(string[] args)
    {
        if (args.Length > 0 && args[0] == "-RegisterProcessAsComServer")
        {
            global::Shmuelie.WinRTServer.ComServer server = new();

            ManualResetEvent extensionDisposedEvent = new(false);
            
            // We are instantiating an extension instance once above, and returning it every time the callback in RegisterExtension below is called.
            // This makes sure that only one instance of SampleExtension is alive, which is returned every time the host asks for the IExtension object.
            // If you want to instantiate a new instance each time the host asks, create the new instance inside the delegate.
            TailscaleCommandPalette extensionInstance = new(extensionDisposedEvent);
            server.RegisterClass<TailscaleCommandPalette, IExtension>(() => extensionInstance);
            server.Start();
            
            // This will make the main thread wait until the event is signalled by the extension class.
            // Since we have single instance of the extension object, we exit as soon as it is disposed.
            extensionDisposedEvent.WaitOne();
            server.Stop();
            server.UnsafeDispose();
        }
        else
        {
            // Opened from the Start menu or the Store, where exiting silently looks like a crash.
            _ = MessageBoxW(
                IntPtr.Zero,
                "This is an extension for PowerToys Command Palette, so it has no window of its own.\n\n" +
                "To use it, open Command Palette (Win+Alt+Space by default) and type \"Tailscale\".\n\n" +
                "Command Palette is part of Microsoft PowerToys, which must be installed first.",
                "Tailscale for Command Palette",
                MB_ICONINFORMATION | MB_SETFOREGROUND);
        }
    }

    private const uint MB_ICONINFORMATION = 0x00000040;
    private const uint MB_SETFOREGROUND = 0x00010000;

    [DllImport("user32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    private static extern int MessageBoxW(IntPtr hWnd, string text, string caption, uint type);
}
