using System;
using Avalonia;

namespace ProductManagement {
    internal sealed class Program {
        [STAThread]
        public static void Main(string[] args) {
            _ = BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
        }

        public static AppBuilder BuildAvaloniaApp() {
            return AppBuilder.Configure<App>()
                .UsePlatformDetect()
                .LogToTrace();
        }
    }
}
