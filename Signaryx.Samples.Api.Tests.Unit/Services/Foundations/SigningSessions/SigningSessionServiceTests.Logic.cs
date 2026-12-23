// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Abstractions.SigningProviders;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SignatureFields;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;

namespace Signaryx.Samples.Api.Tests.Unit.Services.Foundations.SigningSessions
{
    public partial class SigningSessionServiceTests
    {
        [Fact]
        public async Task ShouldAddSigningSessionAsync()
        {
            // given
            var signingSession = new SigningSession();
            var participants = new List<Participant>();
            var signatureFields = new List<SignatureField>();
            SigningSession expectedResult = new SigningSession();

            this.signaryxBrokerMock.Setup(broker =>
                broker.CreateSigningSessionAsync(signingSession, participants, signatureFields, TestToken))
                    .ReturnsAsync(expectedResult);

            // when
            SigningSession actualResult =
                await this.signingSessionService.AddSigningSessionAsync(
                    signingSession, participants, signatureFields, TestToken);

            // then
            actualResult.Should().BeSameAs(expectedResult);

            this.signaryxBrokerMock.Verify(broker =>
                broker.CreateSigningSessionAsync(signingSession, participants, signatureFields, TestToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldSendSigningSessionAsync()
        {
            // given
            var signingAction = new SigningAction();
            SigningSession expectedResult = new SigningSession();

            this.signaryxBrokerMock.Setup(broker =>
                broker.SendSigningSessionAsync(signingAction, TestToken))
                    .ReturnsAsync(expectedResult);

            // when
            SigningSession actualResult =
                await this.signingSessionService.SendSigningSessionAsync(signingAction, TestToken);

            // then
            actualResult.Should().BeSameAs(expectedResult);

            this.signaryxBrokerMock.Verify(broker =>
                broker.SendSigningSessionAsync(signingAction, TestToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRetrieveSigningSessionByIdAsync()
        {
            // given
            Guid tenantId = Guid.NewGuid();
            Guid signingSessionId = Guid.NewGuid();
            SigningSession expectedResult = new SigningSession();

            this.signaryxBrokerMock.Setup(broker =>
                broker.RetrieveSigningSessionByIdAsync(tenantId, signingSessionId, TestToken))
                    .ReturnsAsync(expectedResult);

            // when
            SigningSession actualResult =
                await this.signingSessionService.RetrieveSigningSessionByIdAsync(tenantId, signingSessionId, TestToken);

            // then
            actualResult.Should().BeSameAs(expectedResult);

            this.signaryxBrokerMock.Verify(broker =>
                broker.RetrieveSigningSessionByIdAsync(tenantId, signingSessionId, TestToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRefreshSigningSessionAsync()
        {
            // given
            Guid tenantId = Guid.NewGuid();
            Guid signingSessionId = Guid.NewGuid();
            SigningSession expectedResult = new SigningSession();

            this.signaryxBrokerMock.Setup(broker =>
                broker.RefreshSigningSessionAsync(tenantId, signingSessionId, TestToken))
                    .ReturnsAsync(expectedResult);

            // when
            SigningSession actualResult =
                await this.signingSessionService.RefreshSigningSessionAsync(tenantId, signingSessionId, TestToken);

            // then
            actualResult.Should().BeSameAs(expectedResult);

            this.signaryxBrokerMock.Verify(broker =>
                broker.RefreshSigningSessionAsync(tenantId, signingSessionId, TestToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldProcessSigningWebhookAsync()
        {
            // given
            Guid tenantId = Guid.NewGuid();
            var signingWebhook = new SigningWebhook();
            SigningSession expectedResult = new SigningSession();

            this.signaryxBrokerMock.Setup(broker =>
                broker.ProcessSigningWebhookAsync(tenantId, signingWebhook, TestToken))
                    .ReturnsAsync(expectedResult);

            // when
            SigningSession actualResult =
                await this.signingSessionService.ProcessSigningWebhookAsync(tenantId, signingWebhook, TestToken);

            // then
            actualResult.Should().BeSameAs(expectedResult);

            this.signaryxBrokerMock.Verify(broker =>
                broker.ProcessSigningWebhookAsync(tenantId, signingWebhook, TestToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
