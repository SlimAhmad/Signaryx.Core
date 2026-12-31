// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Signaryx.Blazor.Services.Views.AgreementViews;
using Signaryx.Blazor.Services.Views.ApprovalViews;
using Signaryx.Blazor.Services.Views.SavedSignatureViews;
using Signaryx.Blazor.Services.Views.SignedDocumentViews;
using Signaryx.Blazor.Services.Views.SigningViews;
using Signaryx.Blazor.Services.Views.TrackingViews;
using Signaryx.Core.Clients;

namespace Signaryx.Blazor.Tests.Unit
{
    public class BlazorSignaryxBuilderExtensionsTests
    {
        [Fact]
        public void ShouldRegisterEverythingThatComponentsNeed()
        {
            // given
            var services = new ServiceCollection();
            services.AddLogging();
            services.AddSingleton(new Mock<ISignaryxClient>().Object);

            Type[] viewServices =
            [
                typeof(IAgreementViewService),
                typeof(IApprovalViewService),
                typeof(ISavedSignatureViewService),
                typeof(ISignedDocumentViewService),
                typeof(ISigningViewService),
                typeof(ITrackingViewService)
            ];

            // when
            using ServiceProvider serviceProvider =
                services.AddSignaryx().AddComponents()
                    .Services.BuildServiceProvider(validateScopes: true);

            // then
            viewServices.Should().OnlyContain(viewService =>
                serviceProvider.GetService(viewService) != null);
        }
    }
}
