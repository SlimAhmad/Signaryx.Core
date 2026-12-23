// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.IO;
using System.Linq;
using AngleSharp.Dom;
using Bunit;
using Microsoft.AspNetCore.Components;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Samples.Blazor.Models.Views.AgreementViews;
using Xeptions;

namespace Signaryx.Samples.Blazor.Tests.Unit.Views.Components
{
    // What the component tests share. Each one renders a component with a stand-in for its view service.
    public abstract class ComponentTests : BunitContext
    {
        protected ComponentTests() =>
            JSInterop.Mode = JSRuntimeMode.Loose;

        protected static byte[] ReadSamplePdf() =>
            File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, "offer-letter.pdf"));

        protected static AgreementView CreateAgreementView(
            string providerName = null,
            SigningSessionStatus status = SigningSessionStatus.InProgress)
        {
            return new AgreementView
            {
                Id = Guid.NewGuid(),
                DocumentName = "Offer letter.pdf",
                ProviderName = providerName,
                Status = status,

                Signers =
                [
                    new SignerView
                    {
                        Id = Guid.NewGuid(),
                        Name = "Ada Obi",
                        Email = "ada@acme.example",
                        SigningOrder = 1
                    },
                    new SignerView
                    {
                        Id = Guid.NewGuid(),
                        Name = "Tunde Bello",
                        Email = "tunde@mail.example",
                        SigningOrder = 2,
                        RequiresCode = true
                    }
                ]
            };
        }

        protected static Xeption CreateRefusal(string key, string reason)
        {
            var innerException = new Xeption(message: "Request is invalid.");
            innerException.UpsertDataList(key, reason);

            return new Xeption(message: "Validation error occurred.", innerException);
        }

        protected static IElement FindButton<T>(IRenderedComponent<T> component, string label)
            where T : IComponent
        {
            return component.FindAll("button")
                .Single(button => button.TextContent.Trim() == label);
        }
    }
}
