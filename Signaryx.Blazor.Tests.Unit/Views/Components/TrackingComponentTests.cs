// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Bunit;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Signaryx.Blazor.Models.Views.TrackingViews;
using Signaryx.Blazor.Services.Views.TrackingViews;
using Signaryx.Blazor.Views.Components;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;

namespace Signaryx.Blazor.Tests.Unit.Views.Components
{
    public class TrackingComponentTests : ComponentTests
    {
        private readonly Mock<ITrackingViewService> trackingViewServiceMock = new Mock<ITrackingViewService>();
        private readonly Guid tenantId = Guid.NewGuid();
        private readonly Guid signingSessionId = Guid.NewGuid();
        private readonly List<SigningSessionStatus> readStatuses = [];

        public TrackingComponentTests() =>
            Services.AddSingleton(this.trackingViewServiceMock.Object);

        [Fact]
        public void ShouldRenderSignersAndAuditTrail()
        {
            // given
            SetupTracking(SigningSessionStatus.InProgress);

            // when
            IRenderedComponent<TrackingComponent> component = RenderComponent();

            // then
            component.Find(".status").TextContent.Should().Be("Out for signature");
            component.Find("li.Turn").TextContent.Should().Contain("Their turn to sign");
            component.FindAll("tbody tr").Should().ContainSingle();
            FindButton(component, "Send reminders").Should().NotBeNull();
            this.readStatuses.Should().Equal(SigningSessionStatus.InProgress);
        }

        [Fact]
        public void ShouldOfferOnlyRefreshIfAgreementIsClosed()
        {
            // given
            SetupTracking(SigningSessionStatus.Completed);

            // when
            IRenderedComponent<TrackingComponent> component = RenderComponent();

            // then
            component.FindAll("button").Should().ContainSingle()
                .Which.TextContent.Trim().Should().Be("Refresh");
        }

        [Fact]
        public void ShouldNotOfferRemindersIfProviderSigns()
        {
            // given
            SetupTracking(SigningSessionStatus.InProgress, providerName: "DocuSeal");

            // when
            IRenderedComponent<TrackingComponent> component = RenderComponent();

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
                service.RemindSignersAsync(It.Is(IsActionOfSender()), It.IsAny<CancellationToken>()))
                    .ReturnsAsync(remindedName is null ? [] : [remindedName]);

            IRenderedComponent<TrackingComponent> component = RenderComponent();

            // when
            await FindButton(component, "Send reminders").ClickAsync();

            // then
            component.Find("[role=status]").TextContent.Should().StartWith(expectedResult);
        }

        [Fact]
        public async Task ShouldCancelAgreementAsync()
        {
            // given
            SetupTracking(SigningSessionStatus.InProgress);

            this.trackingViewServiceMock.Setup(service =>
                service.CancelAgreementAsync(It.Is(IsActionOfSender()), It.IsAny<CancellationToken>()))
                    .ReturnsAsync(CreateTrackingView(SigningSessionStatus.Cancelled));

            IRenderedComponent<TrackingComponent> component = RenderComponent();

            // when
            await FindButton(component, "Cancel agreement").ClickAsync();

            // then
            component.Find(".status").TextContent.Should().Be("Cancelled");
            this.readStatuses.Should().Equal(SigningSessionStatus.InProgress, SigningSessionStatus.Cancelled);
        }

        [Fact]
        public void ShouldRenderErrorIfTrackingFails()
        {
            // given
            this.trackingViewServiceMock.Setup(service =>
                service.RetrieveTrackingViewAsync(It.IsAny<SigningAction>(), It.IsAny<CancellationToken>()))
                    .ThrowsAsync(CreateRefusal("Session", "Not found"));

            // when
            IRenderedComponent<TrackingComponent> component = RenderComponent();

            // then
            component.Find("[role=alert]").TextContent.Should().Contain("Session: Not found");
            this.readStatuses.Should().BeEmpty();
        }

        private Expression<Func<SigningAction, bool>> IsActionOfSender()
        {
            return signingAction =>
                signingAction.TenantId == this.tenantId
                    && signingAction.SigningSessionId == this.signingSessionId
                    && signingAction.ActorId == "hr@acme.example";
        }

        private void SetupTracking(SigningSessionStatus status, string providerName = null)
        {
            this.trackingViewServiceMock.Setup(service =>
                service.RetrieveTrackingViewAsync(It.Is(IsActionOfSender()), It.IsAny<CancellationToken>()))
                    .ReturnsAsync(CreateTrackingView(status, providerName));
        }

        private static TrackingView CreateTrackingView(SigningSessionStatus status, string providerName = null)
        {
            return new TrackingView
            {
                DocumentName = "Offer letter.pdf",
                ProviderName = providerName,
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
        }

        private IRenderedComponent<TrackingComponent> RenderComponent()
        {
            return Render<TrackingComponent>(parameters => parameters
                .Add(component => component.TenantId, this.tenantId)
                .Add(component => component.SigningSessionId, this.signingSessionId)
                .Add(component => component.ActorId, "hr@acme.example")
                .Add(component => component.OnStatusRead, status => this.readStatuses.Add(status)));
        }
    }
}
