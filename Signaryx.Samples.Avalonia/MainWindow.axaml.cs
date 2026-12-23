// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Signaryx.Avalonia.Models.Configurations;
using Signaryx.Avalonia.Models.Configurations.Exceptions;

namespace Signaryx.Samples.Avalonia
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            ApiAddressBox.Text = Environment.GetEnvironmentVariable("SIGNARYX_API_ADDRESS");
            SignerTokenBox.Text = Environment.GetEnvironmentVariable("SIGNARYX_SIGNER_TOKEN");
        }

        private void OnOpenClick(object sender, RoutedEventArgs e)
        {
            Uri.TryCreate(ApiAddressBox.Text, UriKind.Absolute, out Uri apiAddress);

            try
            {
                SigningPage.Configuration = new SigningConfiguration
                {
                    ApiAddress = apiAddress,
                    SignerToken = SignerTokenBox.Text
                };

                LinkPanel.IsVisible = false;
            }
            catch (InvalidSigningConfigurationException exception)
            {
                ProblemText.Text = exception.Message;
                ProblemText.IsVisible = true;
            }
        }
    }
}
