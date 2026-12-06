using Avalonia;

namespace Lectia12;

internal static class Program {
    [STAThread]
    public static void Main(string[] args) {
        AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .LogToTrace()
            .StartWithClassicDesktopLifetime(args);
    }
}
