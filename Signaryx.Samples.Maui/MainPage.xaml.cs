// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using Microsoft.Maui.Controls;
using Signaryx.Maui.Models.Configurations;
using Signaryx.Maui.Models.Configurations.Exceptions;
using Signaryx.Maui.Views.Pages;

namespace Signaryx.Samples.Maui
{
    public partial class MainPage : ContentPage
    {
        public MainPage() =>
            InitializeComponent();

        private async void OnOpenClicked(object sender, EventArgs e)
        {
            Uri.TryCreate(ApiAddressBox.Text, UriKind.Absolute, out Uri apiAddress);
            var signingPage = new SigningPage { Title = "Sign a document" };

            try
            {
                signingPage.Configuration = new SigningConfiguration
                {
                    ApiAddress = apiAddress,
                    SignerToken = SignerTokenBox.Text
                };
            }
            catch (InvalidSigningConfigurationException exception)
            {
                ProblemText.Text = exception.Message;
                ProblemText.IsVisible = true;

                return;
            }

            ProblemText.IsVisible = false;
            await Navigation.PushAsync(signingPage);
        }
    }
}
