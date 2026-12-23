// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Avalonia;
using Avalonia.Headless;
using Avalonia.Themes.Fluent;
using Signaryx.Avalonia.Tests.Unit;

[assembly: AvaloniaTestApplication(typeof(TestApplication))]

namespace Signaryx.Avalonia.Tests.Unit
{
    public class TestApplication : Application
    {
        public override void Initialize() =>
            Styles.Add(new FluentTheme());

        public static AppBuilder BuildAvaloniaApp()
        {
            return AppBuilder.Configure<TestApplication>()
                .UseSkia()
                .UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false });
        }
    }
}
