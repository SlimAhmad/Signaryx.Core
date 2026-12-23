// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace Signaryx.Samples.Maui
{
    public class App : Application
    {
        protected override Window CreateWindow(IActivationState activationState) =>
            new Window(new NavigationPage(new MainPage()) { BarTextColor = Colors.White });
    }
}
