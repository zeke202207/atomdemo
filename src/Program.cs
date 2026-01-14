using AtomUI;
using AtomUI.Fonts.AlibabaSans;
using Avalonia;
using ReactiveUI.Avalonia;
using System;

namespace AvaloniaApplication2
{
    internal class Program
    {
        [STAThread]
        public static void Main(string[] args) => BuildAvaloniaApp()
         .StartWithClassicDesktopLifetime(args);
        public static AppBuilder BuildAvaloniaApp()
        {
            return AppBuilder.Configure<App>()
                         .UseReactiveUI()
               .UsePlatformDetect()
               .WithAlibabaSansFont()
               .With(new Win32PlatformOptions())
               .LogToTrace();
        }
    }
}
