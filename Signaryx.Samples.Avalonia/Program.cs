// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using Avalonia;

namespace Signaryx.Samples.Avalonia
{
    public static class Program
    {
        [STAThread]
        public static void Main(string[] arguments) =>
            BuildAvaloniaApp().StartWithClassicDesktopLifetime(arguments);

        public static AppBuilder BuildAvaloniaApp()
        {
            return AppBuilder.Configure<App>()
                .UsePlatformDetect()
                .WithInterFont();
        }
    }
}
