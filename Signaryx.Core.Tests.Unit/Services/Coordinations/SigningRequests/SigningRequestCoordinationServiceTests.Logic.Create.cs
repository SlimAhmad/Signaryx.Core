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
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SignatureFields;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;

namespace Signaryx.Core.Tests.Unit.Services.Coordinations.SigningRequests
{
    public partial class SigningRequestCoordinationServiceTests
    {
        [Fact]
        public async Task ShouldCreateSigningSessionAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningSession inputSigningSession = CreateRandomSigningSession();
            List<Participant> inputParticipants = CreateRandomParticipants();
            List<SignatureField> inputSignatureFields = [];
            Document retrievedDocument = CreateRandomDocument(inputSigningSession);
            var retrievedContent = new MemoryStream();
            SigningSession createdSigningSession = inputSigningSession.DeepClone();
            SigningSession expectedSigningSession = createdSigningSession.DeepClone();

            var sequence = new MockSequence();

            this.documentOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveDocumentByIdAsync(inputSigningSession.DocumentId, randomCancellationToken))
                    .ReturnsAsync(retrievedDocument);

            this.documentOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveDocumentContentAsync(retrievedDocument, randomCancellationToken))
                    .ReturnsAsync(retrievedContent);

            this.signingSessionOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.CreateSigningSessionAsync(
                    inputSigningSession, inputParticipants, randomCancellationToken))
                    .ReturnsAsync(createdSigningSession);

            // when
            SigningSession actualSigningSession =
                await this.signingRequestCoordinationService.CreateSigningSessionAsync(
                    inputSigningSession, inputParticipants, inputSignatureFields, randomCancellationToken);

            // then
            actualSigningSession.Should().BeEquivalentTo(expectedSigningSession);
            retrievedContent.CanRead.Should().BeFalse();

            this.documentOrchestrationServiceMock.Verify(service =>
                service.RetrieveDocumentByIdAsync(inputSigningSession.DocumentId, randomCancellationToken),
                    Times.Once);

            this.documentOrchestrationServiceMock.Verify(service =>
                service.RetrieveDocumentContentAsync(retrievedDocument, randomCancellationToken),
                    Times.Once);

            this.signingSessionOrchestrationServiceMock.Verify(service =>
                service.CreateSigningSessionAsync(
                    inputSigningSession, inputParticipants, randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
