// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Avalonia;
using Avalonia.Headless;
using Avalonia.Themes.Fluent;

namespace Signaryx.Core.Tests.Acceptance.Brokers
{
    public class AvaloniaScreenApplication : Application
    {
        public override void Initialize() =>
            Styles.Add(new FluentTheme());

        public static AppBuilder BuildAvaloniaApp()
        {
            return AppBuilder.Configure<AvaloniaScreenApplication>()
                .UseSkia()
                .UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false });
        }
    }
}
