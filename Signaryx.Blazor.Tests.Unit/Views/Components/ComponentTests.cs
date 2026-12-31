// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AngleSharp.Dom;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Moq;
using Signaryx.Blazor.Views.Bases;
using Xeptions;

namespace Signaryx.Blazor.Tests.Unit.Views.Components
{
    // What the component tests share. Each one renders a component with a stand-in for its view service.
    public abstract class ComponentTests : BunitContext
    {
        private static readonly TimeSpan drawingTime = TimeSpan.FromSeconds(30);

        protected ComponentTests() =>
            JSInterop.Mode = JSRuntimeMode.Loose;

        protected static byte[] ReadSamplePdf() =>
            File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, "offer-letter.pdf"));

        protected static Xeption CreateRefusal(string key, string reason)
        {
            var innerException = new Xeption(message: "Request is invalid.");
            innerException.UpsertDataList(key, reason);

            return new Xeption(message: "Validation error occurred.", innerException);
        }

        // Pretends that a person drew this image on the signature pad.
        protected void SetupDrawnSignature(byte[] image)
        {
            var streamReferenceMock = new Mock<IJSStreamReference>();

            streamReferenceMock.Setup(streamReference =>
                streamReference.OpenReadStreamAsync(It.IsAny<long>(), It.IsAny<CancellationToken>()))
                    .ReturnsAsync(() => new MemoryStream(image));

            BunitJSModuleInterop module = JSInterop.SetupModule(
                "./_content/Signaryx.Blazor/Views/Bases/SignaturePad.razor.js");

            module.Mode = JSRuntimeMode.Loose;
            module.Setup<bool>("hasInk", _ => true).SetResult(true);
            module.Setup<IJSStreamReference>("read", _ => true).SetResult(streamReferenceMock.Object);
        }

        protected static void WaitForPages<T>(IRenderedComponent<T> component)
            where T : IComponent
        {
            component.WaitForState(() => component.FindAll(".page").Count > 0, drawingTime);
        }

        protected static void WaitForUnreadableDocument<T>(IRenderedComponent<T> component)
            where T : IComponent
        {
            component.WaitForState(
                () => component.Markup.Contains("This document can't be shown."),
                drawingTime);
        }

        // Does what the page's script does when a person clicks a page.
        protected static async Task PickPointAsync<T>(IRenderedComponent<T> component, double left, double top)
            where T : class, IComponent
        {
            PdfPagesBase pdfPages = component.FindComponent<PdfPagesBase>().Instance;
            await component.InvokeAsync(() => pdfPages.PickPointAsync(pageNumber: 1, left, top));
        }

        // Does what the page's script does when a person lets go of a box.
        protected static async Task ChangeMarkAsync<T>(
            IRenderedComponent<T> component,
            int index,
            double left,
            double top,
            double width,
            double height)
                where T : class, IComponent
        {
            PdfPagesBase pdfPages = component.FindComponent<PdfPagesBase>().Instance;

            await component.InvokeAsync(() =>
                pdfPages.ChangeMarkAsync(index, left, top, width, height));
        }

        protected static IElement FindButton<T>(IRenderedComponent<T> component, string label)
            where T : IComponent
        {
            return component.FindAll("button")
                .Single(button => button.TextContent.Trim() == label);
        }

        protected static bool IsDisabled<T>(IRenderedComponent<T> component, string label)
            where T : IComponent
        {
            return FindButton(component, label).HasAttribute("disabled");
        }
    }
}
