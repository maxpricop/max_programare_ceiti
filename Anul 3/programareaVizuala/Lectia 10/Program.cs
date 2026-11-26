using System;
using Avalonia;

namespace Lectia10;

internal static class Program {
    [STAThread]
    public static void Main(string[] args) {
        AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .LogToTrace()
            .StartWithClassicDesktopLifetime(args);
    }
}
