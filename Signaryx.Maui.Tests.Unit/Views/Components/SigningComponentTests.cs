// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using Moq;
using Signaryx.Maui.Models.Services.Foundations.DocumentPages;
using Signaryx.Maui.Models.Views.SigningViews;
using Signaryx.Maui.Services.Orchestrations.SigningViews;
using Signaryx.Maui.Views.Bases;
using Signaryx.Maui.Views.Components;
using SkiaSharp;

namespace Signaryx.Maui.Tests.Unit.Views.Components
{
    public partial class SigningComponentTests
    {
        private readonly Mock<ISigningViewOrchestrationService> serviceMock = new();
        private readonly List<SigningViewState> raisedStates = [];
        private SigningComponent signingComponent;
        private Window window;

        private void Render(bool usesBrowser = true)
        {
            var signingComponent = new SigningComponent(this.serviceMock.Object, usesBrowser);
            signingComponent.SigningChanged += (_, signingView) => this.raisedStates.Add(signingView.State);
            this.window = new Window(new ContentPage { Content = signingComponent });
            this.signingComponent = signingComponent;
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

        private T Find<T>(string name) where T : VisualElement
        {
            return this.signingComponent.FindByName<T>(name)
                ?? throw new InvalidOperationException($"There is no {name} on the screen.");
        }

        private bool IsShown(string name)
        {
            Element element = Find<VisualElement>(name);

            while (element is VisualElement { IsVisible: true })
            {
                element = element.Parent;
            }

            return element is Window;
        }

        private void Click(string name)
        {
            Button button = Find<Button>(name);

            if (IsShown(name) is false || button.IsEnabled is false)
            {
                throw new InvalidOperationException($"{name} can't be clicked.");
            }

            button.SendClicked();
        }

        private void DrawSignature()
        {
            var graphicsView = (IGraphicsView)((Grid)Find<SignaturePad>("Pad").Content).OfType<GraphicsView>().Single();
            graphicsView.StartInteraction([new PointF(40, 40)]);
            graphicsView.DragInteraction([new PointF(100, 70)]);
            graphicsView.EndInteraction([new PointF(100, 70)], isInsideBounds: true);
        }
    }
}
