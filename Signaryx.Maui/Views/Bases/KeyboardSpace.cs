// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.PlatformConfiguration;
using Microsoft.Maui.Controls.PlatformConfiguration.AndroidSpecific;
using Application = Microsoft.Maui.Controls.Application;

namespace Signaryx.Maui.Views.Bases
{
    // Android slides the whole screen up behind the keyboard, unless the app asks it to make the screen smaller.
    // This asks for that while people sign, and gives the app its own choice back afterwards.
    internal class KeyboardSpace
    {
        private Application application;
        private WindowSoftInputModeAdjust originalAdjust;

        public void Start(Application application)
        {
            Stop();

            if (application is not null)
            {
                this.application = application;
                this.originalAdjust = application.On<Android>().GetWindowSoftInputModeAdjust();
                application.On<Android>().UseWindowSoftInputModeAdjust(WindowSoftInputModeAdjust.Resize);
            }
        }

        public void Stop()
        {
            this.application?.On<Android>().UseWindowSoftInputModeAdjust(this.originalAdjust);
            this.application = null;
        }
    }
}
