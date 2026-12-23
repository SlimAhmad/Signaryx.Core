// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Moq;
using Signaryx.Avalonia.Models.Services.Foundations.DocumentPages;
using Signaryx.Avalonia.Models.Views.SigningViews;
using Signaryx.Avalonia.Services.Orchestrations.SigningViews;
using Signaryx.Avalonia.Views.Bases;
using Signaryx.Avalonia.Views.Components;
using SkiaSharp;

namespace Signaryx.Avalonia.Tests.Unit.Views.Components
{
    public partial class SigningComponentTests
    {
        private readonly Mock<ISigningViewOrchestrationService> serviceMock = new();
        private readonly List<SigningViewState> raisedStates = [];
        private Window window;

        private void Render()
        {
            var signingComponent = new SigningComponent(this.serviceMock.Object, usesBrowser: true);
            signingComponent.SigningChanged += (_, signingView) => this.raisedStates.Add(signingView.State);
            this.window = new Window { Width = 800, Height = 900, Content = signingComponent };
            this.window.Show();
            Update();
        }

        private void RenderState(SigningViewState state, string providerName = null, bool requiresCode = false)
        {
            SetupSigningView(CreateSigningView(state, providerName, requiresCode));
            Render();
        }

        private void SetupSigningView(SigningView signingView)
        {
            this.serviceMock.Setup(service =>
                service.RetrieveSigningViewAsync(It.IsAny<CancellationToken>()))
                    .ReturnsAsync(signingView);

            this.serviceMock.Setup(service =>
                service.RetrieveDocumentPagesAsync(It.IsAny<CancellationToken>()))
                    .ReturnsAsync(CreatePages());
        }

        private static SigningView CreateSigningView(
            SigningViewState state,
            string providerName = null,
            bool requiresCode = false)
        {
            return new SigningView
            {
                DocumentName = "Offer letter.pdf",
                SignerName = "Ada Obi",
                ProviderName = providerName,
                RequiresCode = requiresCode,

                HasDocument = state
                    is not SigningViewState.Declined
                    and not SigningViewState.Expired
                    and not SigningViewState.Cancelled,

                State = state,

                Fields =
                [
                    new SigningFieldView { PageNumber = 2, Left = 0.5, Top = 0.25, Width = 0.3, Height = 0.1 }
                ]
            };
        }

        private static List<DocumentPage> CreatePages()
        {
            using var bitmap = new SKBitmap(width: 60, height: 80);
            using SKData image = bitmap.Encode(SKEncodedImageFormat.Png, quality: 100);

            return
            [
                new DocumentPage { Number = 1, Image = image.ToArray() },
                new DocumentPage { Number = 2, Image = image.ToArray() }
            ];
        }

        private T Find<T>(string name) where T : Control
        {
            return this.window.GetVisualDescendants().OfType<T>().SingleOrDefault(control => control.Name == name)
                ?? throw new InvalidOperationException($"There is no {name} on the screen.");
        }

        private bool IsShown(string name) =>
            this.window.GetVisualDescendants().OfType<Control>().Any(control =>
                control.Name == name && control.IsEffectivelyVisible);

        private void Click(string name)
        {
            Button button = Find<Button>(name);

            if (button.IsEffectivelyVisible is false || button.IsEffectivelyEnabled is false)
            {
                throw new InvalidOperationException($"{name} can't be clicked.");
            }

            button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Update();
        }

        private void DrawSignature()
        {
            SignaturePad signaturePad = Find<SignaturePad>("Pad");
            Point start = signaturePad.TranslatePoint(new Point(40, 40), this.window).Value;
            this.window.MouseDown(start, MouseButton.Left);
            this.window.MouseMove(start + new Point(60, 30));
            this.window.MouseUp(start + new Point(60, 30), MouseButton.Left);
            Update();
        }

        private static void Update() =>
            Dispatcher.UIThread.RunJobs();
    }
}
