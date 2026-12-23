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

namespace Signaryx.AspNetCore.Tests.Unit.Services.Foundations.SigningSessions
{
    public partial class SigningSessionServiceTests
    {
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
        public async Task ShouldRetrieveParticipantsAsync()
        {
            // given
            Guid tenantId = Guid.NewGuid();
            Guid signingSessionId = Guid.NewGuid();
            List<Participant> expectedResult = new List<Participant>();

            this.signaryxBrokerMock.Setup(broker =>
                broker.RetrieveParticipantsAsync(tenantId, signingSessionId, TestToken))
                    .ReturnsAsync(expectedResult);

            // when
            List<Participant> actualResult =
                await this.signingSessionService.RetrieveParticipantsAsync(tenantId, signingSessionId, TestToken);

            // then
            actualResult.Should().BeSameAs(expectedResult);

            this.signaryxBrokerMock.Verify(broker =>
                broker.RetrieveParticipantsAsync(tenantId, signingSessionId, TestToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRetrieveSignatureFieldsAsync()
        {
            // given
            Guid tenantId = Guid.NewGuid();
            Guid signingSessionId = Guid.NewGuid();
            List<SignatureField> expectedResult = new List<SignatureField>();

            this.signaryxBrokerMock.Setup(broker =>
                broker.RetrieveSignatureFieldsAsync(tenantId, signingSessionId, TestToken))
                    .ReturnsAsync(expectedResult);

            // when
            List<SignatureField> actualResult =
                await this.signingSessionService.RetrieveSignatureFieldsAsync(tenantId, signingSessionId, TestToken);

            // then
            actualResult.Should().BeSameAs(expectedResult);

            this.signaryxBrokerMock.Verify(broker =>
                broker.RetrieveSignatureFieldsAsync(tenantId, signingSessionId, TestToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRetrieveSigningPageAsync()
        {
            // given
            Guid tenantId = Guid.NewGuid();
            Guid signingSessionId = Guid.NewGuid();
            Guid participantId = Guid.NewGuid();
            var expectedResult = new Uri("https://example.com/s/some-page");

            this.signaryxBrokerMock.Setup(broker =>
                broker.RetrieveSigningPageAsync(tenantId, signingSessionId, participantId, TestToken))
                    .ReturnsAsync(expectedResult);

            // when
            Uri actualResult =
                await this.signingSessionService.RetrieveSigningPageAsync(tenantId, signingSessionId, participantId, TestToken);

            // then
            actualResult.Should().BeSameAs(expectedResult);

            this.signaryxBrokerMock.Verify(broker =>
                broker.RetrieveSigningPageAsync(tenantId, signingSessionId, participantId, TestToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldSignDocumentAsync()
        {
            // given
            SigningAction signingAction = new SigningAction();
            byte[] signatureImage = Guid.NewGuid().ToByteArray();
            SigningSession expectedResult = new SigningSession();

            this.signaryxBrokerMock.Setup(broker =>
                broker.SignDocumentAsync(signingAction, signatureImage, TestToken))
                    .ReturnsAsync(expectedResult);

            // when
            SigningSession actualResult =
                await this.signingSessionService.SignDocumentAsync(signingAction, signatureImage, TestToken);

            // then
            actualResult.Should().BeSameAs(expectedResult);

            this.signaryxBrokerMock.Verify(broker =>
                broker.SignDocumentAsync(signingAction, signatureImage, TestToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldDeclineDocumentAsync()
        {
            // given
            SigningAction signingAction = new SigningAction();
            SigningSession expectedResult = new SigningSession();

            this.signaryxBrokerMock.Setup(broker =>
                broker.DeclineDocumentAsync(signingAction, TestToken))
                    .ReturnsAsync(expectedResult);

            // when
            SigningSession actualResult =
                await this.signingSessionService.DeclineDocumentAsync(signingAction, TestToken);

            // then
            actualResult.Should().BeSameAs(expectedResult);

            this.signaryxBrokerMock.Verify(broker =>
                broker.DeclineDocumentAsync(signingAction, TestToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldProcessSigningWebhookAsync()
        {
            // given
            Guid tenantId = Guid.NewGuid();
            SigningWebhook signingWebhook = new SigningWebhook();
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
