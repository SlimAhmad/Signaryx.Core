// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using Signaryx.Abstractions.SigningProviders;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.ProviderRequests;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;

namespace Signaryx.Core.Tests.Unit.Services.Coordinations.ProviderSignings
{
    public partial class ProviderSigningCoordinationServiceTests
    {
        [Fact]
        public async Task ShouldSendSigningSessionAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningSession retrievedSigningSession = CreateRandomSigningSession(SigningSessionStatus.Created);
            SigningAction inputAction = CreateRandomSigningAction(retrievedSigningSession);
            SigningAction providerAction = inputAction.DeepClone();
            providerAction.ProviderName = retrievedSigningSession.ProviderName;
            Document retrievedDocument = CreateRandomDocument(retrievedSigningSession);
            var retrievedContent = new MemoryStream();

            List<Participant> retrievedParticipants =
                [CreateRandomParticipant(signingOrder: 1), CreateRandomParticipant(signingOrder: 2)];

            SigningRequest signingRequest =
                CreateSigningRequest(retrievedSigningSession, retrievedDocument, retrievedParticipants);

            SigningSession startedSigningSession = retrievedSigningSession.DeepClone();
            startedSigningSession.Status = SigningSessionStatus.InProgress;
            SigningSession expectedSigningSession = startedSigningSession.DeepClone();

            var sequence = new MockSequence();

            this.signingSessionOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSigningSessionByIdAsync(
                    inputAction.TenantId, inputAction.SigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedSigningSession);

            this.documentOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveDocumentByIdAsync(retrievedSigningSession.DocumentId, randomCancellationToken))
                    .ReturnsAsync(retrievedDocument);

            this.signingSessionOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveParticipantsAsync(
                    inputAction.TenantId, inputAction.SigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedParticipants);

            this.documentOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveDocumentContentAsync(retrievedDocument, randomCancellationToken))
                    .ReturnsAsync(retrievedContent);

            this.signingSessionOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.StartSigningSessionAsync(
                    It.Is(SameAs(providerAction)), randomCancellationToken))
                    .ReturnsAsync(startedSigningSession);

            this.providerRequestOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.SendSigningRequestAsync(
                    retrievedSigningSession.ProviderName,
                    It.Is(SameAs(signingRequest)),
                    retrievedContent,
                    randomCancellationToken))
                    .ReturnsAsync(new ProviderRequest());

            // when
            SigningSession actualSigningSession =
                await this.providerSigningCoordinationService.SendSigningSessionAsync(
                    inputAction, randomCancellationToken);

            // then
            actualSigningSession.Should().BeEquivalentTo(expectedSigningSession);
            retrievedContent.CanRead.Should().BeFalse();

            this.signingSessionOrchestrationServiceMock.Verify(service =>
                service.RetrieveSigningSessionByIdAsync(
                    inputAction.TenantId, inputAction.SigningSessionId, randomCancellationToken),
                    Times.Once);

            this.documentOrchestrationServiceMock.Verify(service =>
                service.RetrieveDocumentByIdAsync(retrievedSigningSession.DocumentId, randomCancellationToken),
                    Times.Once);

            this.signingSessionOrchestrationServiceMock.Verify(service =>
                service.RetrieveParticipantsAsync(
                    inputAction.TenantId, inputAction.SigningSessionId, randomCancellationToken),
                    Times.Once);

            this.documentOrchestrationServiceMock.Verify(service =>
                service.RetrieveDocumentContentAsync(retrievedDocument, randomCancellationToken),
                    Times.Once);

            this.signingSessionOrchestrationServiceMock.Verify(service =>
                service.StartSigningSessionAsync(
                    It.Is(SameAs(providerAction)), randomCancellationToken),
                    Times.Once);

            this.providerRequestOrchestrationServiceMock.Verify(service =>
                service.SendSigningRequestAsync(
                    retrievedSigningSession.ProviderName,
                    It.Is(SameAs(signingRequest)),
                    retrievedContent,
                    randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
