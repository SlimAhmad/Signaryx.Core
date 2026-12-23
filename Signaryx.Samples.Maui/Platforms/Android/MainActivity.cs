// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Android.App;
using Android.Content.PM;
using Microsoft.Maui;

namespace Signaryx.Samples.Maui
{
    // Turning the phone must not close the document that somebody is signing.
    [Activity(
        MainLauncher = true,
        Theme = "@style/Maui.SplashTheme",
        ConfigurationChanges = ConfigChanges.ScreenSize
            | ConfigChanges.Orientation
            | ConfigChanges.UiMode
            | ConfigChanges.ScreenLayout
            | ConfigChanges.SmallestScreenSize
            | ConfigChanges.Density)]
    public class MainActivity : MauiAppCompatActivity
    { }
}
