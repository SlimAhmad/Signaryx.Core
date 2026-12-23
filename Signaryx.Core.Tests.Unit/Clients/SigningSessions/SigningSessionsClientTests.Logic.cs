// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Core.Models.Services.Foundations.AuditEvents;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SignatureFields;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;

namespace Signaryx.Core.Tests.Unit.Clients.SigningSessions
{
    public partial class SigningSessionsClientTests
    {
        [Fact]
        public async Task ShouldCreateSigningSessionAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            var inputSigningSession = new SigningSession();
            var inputParticipants = new List<Participant>();
            var inputSignatureFields = new List<SignatureField>();
            var expectedSigningSession = new SigningSession();

            this.signingRequestCoordinationServiceMock.Setup(service =>
                service.CreateSigningSessionAsync(
                    inputSigningSession, inputParticipants, inputSignatureFields, randomCancellationToken))
                        .ReturnsAsync(expectedSigningSession);

            // when
            SigningSession actualSigningSession =
                await this.signingSessionsClient.CreateSigningSessionAsync(
                    inputSigningSession, inputParticipants, inputSignatureFields, randomCancellationToken);

            // then
            actualSigningSession.Should().BeSameAs(expectedSigningSession);

            this.signingRequestCoordinationServiceMock.Verify(service =>
                service.CreateSigningSessionAsync(
                    inputSigningSession, inputParticipants, inputSignatureFields, randomCancellationToken),
                        Times.Once);

            this.signingRequestCoordinationServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRetrieveSigningSessionByIdAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid inputTenantId = Guid.NewGuid();
            Guid inputSigningSessionId = Guid.NewGuid();
            var expectedSigningSession = new SigningSession();

            this.signingRequestCoordinationServiceMock.Setup(service =>
                service.RetrieveSigningSessionByIdAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken))
                        .ReturnsAsync(expectedSigningSession);

            // when
            SigningSession actualSigningSession =
                await this.signingSessionsClient.RetrieveSigningSessionByIdAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken);

            // then
            actualSigningSession.Should().BeSameAs(expectedSigningSession);

            this.signingRequestCoordinationServiceMock.Verify(service =>
                service.RetrieveSigningSessionByIdAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken),
                        Times.Once);

            this.signingRequestCoordinationServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldStartSigningSessionAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            var inputSigningAction = new SigningAction();
            var expectedSigningSession = new SigningSession();

            this.signingRequestCoordinationServiceMock.Setup(service =>
                service.StartSigningSessionAsync(
                    inputSigningAction, randomCancellationToken))
                        .ReturnsAsync(expectedSigningSession);

            // when
            SigningSession actualSigningSession =
                await this.signingSessionsClient.StartSigningSessionAsync(
                    inputSigningAction, randomCancellationToken);

            // then
            actualSigningSession.Should().BeSameAs(expectedSigningSession);

            this.signingRequestCoordinationServiceMock.Verify(service =>
                service.StartSigningSessionAsync(
                    inputSigningAction, randomCancellationToken),
                        Times.Once);

            this.signingRequestCoordinationServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldSignDocumentAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            var inputSigningAction = new SigningAction();
            byte[] inputImage = Guid.NewGuid().ToByteArray();
            var expectedSigningSession = new SigningSession();

            this.signingRequestCoordinationServiceMock.Setup(service =>
                service.SignDocumentAsync(
                    inputSigningAction, inputImage, randomCancellationToken))
                        .ReturnsAsync(expectedSigningSession);

            // when
            SigningSession actualSigningSession =
                await this.signingSessionsClient.SignDocumentAsync(
                    inputSigningAction, inputImage, randomCancellationToken);

            // then
            actualSigningSession.Should().BeSameAs(expectedSigningSession);

            this.signingRequestCoordinationServiceMock.Verify(service =>
                service.SignDocumentAsync(
                    inputSigningAction, inputImage, randomCancellationToken),
                        Times.Once);

            this.signingRequestCoordinationServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldDeclineDocumentAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            var inputSigningAction = new SigningAction();
            var expectedSigningSession = new SigningSession();

            this.signingRequestCoordinationServiceMock.Setup(service =>
                service.DeclineDocumentAsync(
                    inputSigningAction, randomCancellationToken))
                        .ReturnsAsync(expectedSigningSession);

            // when
            SigningSession actualSigningSession =
                await this.signingSessionsClient.DeclineDocumentAsync(
                    inputSigningAction, randomCancellationToken);

            // then
            actualSigningSession.Should().BeSameAs(expectedSigningSession);

            this.signingRequestCoordinationServiceMock.Verify(service =>
                service.DeclineDocumentAsync(
                    inputSigningAction, randomCancellationToken),
                        Times.Once);

            this.signingRequestCoordinationServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldCancelSigningSessionAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            var inputSigningAction = new SigningAction();
            var expectedSigningSession = new SigningSession();

            this.signingRequestCoordinationServiceMock.Setup(service =>
                service.CancelSigningSessionAsync(
                    inputSigningAction, randomCancellationToken))
                        .ReturnsAsync(expectedSigningSession);

            // when
            SigningSession actualSigningSession =
                await this.signingSessionsClient.CancelSigningSessionAsync(
                    inputSigningAction, randomCancellationToken);

            // then
            actualSigningSession.Should().BeSameAs(expectedSigningSession);

            this.signingRequestCoordinationServiceMock.Verify(service =>
                service.CancelSigningSessionAsync(
                    inputSigningAction, randomCancellationToken),
                        Times.Once);

            this.signingRequestCoordinationServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRetrieveAuditTrailAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid inputTenantId = Guid.NewGuid();
            Guid inputSigningSessionId = Guid.NewGuid();
            var expectedAuditTrail = new List<AuditEvent>();

            this.signingRequestCoordinationServiceMock.Setup(service =>
                service.RetrieveAuditTrailAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken))
                        .ReturnsAsync(expectedAuditTrail);

            // when
            List<AuditEvent> actualAuditTrail =
                await this.signingSessionsClient.RetrieveAuditTrailAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken);

            // then
            actualAuditTrail.Should().BeSameAs(expectedAuditTrail);

            this.signingRequestCoordinationServiceMock.Verify(service =>
                service.RetrieveAuditTrailAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken),
                        Times.Once);

            this.signingRequestCoordinationServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRetrieveParticipantsAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid inputTenantId = Guid.NewGuid();
            Guid inputSigningSessionId = Guid.NewGuid();
            var expectedParticipants = new List<Participant>();

            this.signingRequestCoordinationServiceMock.Setup(service =>
                service.RetrieveParticipantsAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken))
                        .ReturnsAsync(expectedParticipants);

            // when
            List<Participant> actualParticipants =
                await this.signingSessionsClient.RetrieveParticipantsAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken);

            // then
            actualParticipants.Should().BeSameAs(expectedParticipants);

            this.signingRequestCoordinationServiceMock.Verify(service =>
                service.RetrieveParticipantsAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken),
                        Times.Once);

            this.signingRequestCoordinationServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRetrieveSignatureFieldsAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid inputTenantId = Guid.NewGuid();
            Guid inputSigningSessionId = Guid.NewGuid();
            var expectedSignatureFields = new List<SignatureField>();

            this.signingRequestCoordinationServiceMock.Setup(service =>
                service.RetrieveSignatureFieldsAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken))
                        .ReturnsAsync(expectedSignatureFields);

            // when
            List<SignatureField> actualSignatureFields =
                await this.signingSessionsClient.RetrieveSignatureFieldsAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken);

            // then
            actualSignatureFields.Should().BeSameAs(expectedSignatureFields);

            this.signingRequestCoordinationServiceMock.Verify(service =>
                service.RetrieveSignatureFieldsAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken),
                        Times.Once);

            this.signingRequestCoordinationServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRetrieveSigningSessionsByStatusAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid inputTenantId = Guid.NewGuid();
            SigningSessionStatus inputStatus = SigningSessionStatus.InProgress;
            var expectedSigningSessions = new List<SigningSession>();

            this.signingRequestCoordinationServiceMock.Setup(service =>
                service.RetrieveSigningSessionsByStatusAsync(
                    inputTenantId, inputStatus, randomCancellationToken))
                        .ReturnsAsync(expectedSigningSessions);

            // when
            List<SigningSession> actualSigningSessions =
                await this.signingSessionsClient.RetrieveSigningSessionsByStatusAsync(
                    inputTenantId, inputStatus, randomCancellationToken);

            // then
            actualSigningSessions.Should().BeSameAs(expectedSigningSessions);

            this.signingRequestCoordinationServiceMock.Verify(service =>
                service.RetrieveSigningSessionsByStatusAsync(
                    inputTenantId, inputStatus, randomCancellationToken),
                        Times.Once);

            this.signingRequestCoordinationServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldExpireSigningSessionAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            var inputSigningAction = new SigningAction();
            var expectedSigningSession = new SigningSession();

            this.signingRequestCoordinationServiceMock.Setup(service =>
                service.ExpireSigningSessionAsync(
                    inputSigningAction, randomCancellationToken))
                        .ReturnsAsync(expectedSigningSession);

            // when
            SigningSession actualSigningSession =
                await this.signingSessionsClient.ExpireSigningSessionAsync(
                    inputSigningAction, randomCancellationToken);

            // then
            actualSigningSession.Should().BeSameAs(expectedSigningSession);

            this.signingRequestCoordinationServiceMock.Verify(service =>
                service.ExpireSigningSessionAsync(
                    inputSigningAction, randomCancellationToken),
                        Times.Once);

            this.signingRequestCoordinationServiceMock.VerifyNoOtherCalls();
        }
    }
}
