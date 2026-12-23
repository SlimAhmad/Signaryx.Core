// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Bunit;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Samples.Blazor.Models.Views.AgreementViews;
using Signaryx.Samples.Blazor.Models.Views.TrackingViews;
using Signaryx.Samples.Blazor.Services.Views.TrackingViews;
using Signaryx.Samples.Blazor.Views.Components;

namespace Signaryx.Samples.Blazor.Tests.Unit.Views.Components
{
    public class TrackingComponentTests : ComponentTests
    {
        private readonly Mock<ITrackingViewService> trackingViewServiceMock = new Mock<ITrackingViewService>();

        public TrackingComponentTests() =>
            Services.AddSingleton(this.trackingViewServiceMock.Object);

        [Fact]
        public void ShouldRenderSignersAndAuditTrail()
        {
            // given
            SetupTracking(SigningSessionStatus.InProgress);

            // when
            IRenderedComponent<TrackingComponent> component = RenderComponent(CreateAgreementView());

            // then
            component.Find(".status").TextContent.Should().Be("Out for signature");
            component.Find("li.Turn").TextContent.Should().Contain("Their turn to sign");
            component.FindAll("tbody tr").Should().ContainSingle();
            FindButton(component, "Send reminders").Should().NotBeNull();
        }

        [Fact]
        public void ShouldOfferOnlyRefreshIfAgreementIsClosed()
        {
            // given
            SetupTracking(SigningSessionStatus.Completed);

            // when
            IRenderedComponent<TrackingComponent> component = RenderComponent(CreateAgreementView());

            // then
            component.FindAll("button").Should().ContainSingle()
                .Which.TextContent.Trim().Should().Be("Refresh");
        }

        [Fact]
        public void ShouldNotOfferRemindersIfProviderSigns()
        {
            // given
            SetupTracking(SigningSessionStatus.InProgress);

            // when
            IRenderedComponent<TrackingComponent> component =
                RenderComponent(CreateAgreementView(providerName: "DocuSeal"));

            // then
            component.Markup.Should().NotContain("Send reminders");
            FindButton(component, "Ask DocuSeal for news").Should().NotBeNull();
        }

        [Theory]
        [InlineData("Ada Obi", "Reminded Ada Obi.")]
        [InlineData(null, "Nobody is due a reminder yet.")]
        public async Task ShouldRemindSignersAsync(string remindedName, string expectedResult)
        {
            // given
            SetupTracking(SigningSessionStatus.InProgress);

            this.trackingViewServiceMock.Setup(service =>
                service.RemindSignersAsync(It.IsAny<AgreementView>(), It.IsAny<CancellationToken>()))
                    .ReturnsAsync(remindedName is null ? [] : [remindedName]);

            IRenderedComponent<TrackingComponent> component = RenderComponent(CreateAgreementView());

            // when
            await FindButton(component, "Send reminders").ClickAsync();

            // then
            component.Find("[role=status]").TextContent.Should().StartWith(expectedResult);
        }

        [Fact]
        public void ShouldRenderErrorIfTrackingFails()
        {
            // given
            this.trackingViewServiceMock.Setup(service =>
                service.RetrieveTrackingViewAsync(It.IsAny<AgreementView>(), It.IsAny<CancellationToken>()))
                    .ThrowsAsync(CreateRefusal("Session", "Not found"));

            // when
            IRenderedComponent<TrackingComponent> component = RenderComponent(CreateAgreementView());

            // then
            component.Find("[role=alert]").TextContent.Should().Contain("Session: Not found");
        }

        private void SetupTracking(SigningSessionStatus status)
        {
            var trackingView = new TrackingView
            {
                Status = status,

                Signers =
                [
                    new SignerTrackingView
                    {
                        Name = "Ada Obi",
                        SigningOrder = 1,
                        Status = SignerTrackingStatus.Turn
                    }
                ],

                AuditEvents =
                [
                    new AuditEventView
                    {
                        SequenceNumber = 1,
                        Description = "Agreement created",
                        Hash = Guid.NewGuid().ToString()
                    }
                ]
            };

            this.trackingViewServiceMock.Setup(service =>
                service.RetrieveTrackingViewAsync(It.IsAny<AgreementView>(), It.IsAny<CancellationToken>()))
                    .ReturnsAsync(trackingView);
        }

        private IRenderedComponent<TrackingComponent> RenderComponent(AgreementView agreementView)
        {
            return Render<TrackingComponent>(parameters => parameters
                .Add(component => component.Agreement, agreementView));
        }
    }
}
