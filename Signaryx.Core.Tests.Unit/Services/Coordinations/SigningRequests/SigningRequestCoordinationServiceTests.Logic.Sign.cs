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
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;

namespace Signaryx.Core.Tests.Unit.Services.Coordinations.SigningRequests
{
    public partial class SigningRequestCoordinationServiceTests
    {
        [Fact]
        public async Task ShouldSignDocumentAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningAction inputAction = CreateRandomSigningAction();
            byte[] inputImage = GetRandomImage();
            SigningSession changedSigningSession = CreateRandomSigningSession();
            SigningSession expectedSigningSession = changedSigningSession.DeepClone();

            var sequence = new MockSequence();

            this.signatureFieldOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSignatureFieldsAsync(
                    inputAction.TenantId, inputAction.SigningSessionId, randomCancellationToken))
                    .ReturnsAsync([]);

            this.signingSessionOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.SignDocumentAsync(inputAction, randomCancellationToken))
                    .ReturnsAsync(changedSigningSession);

            // when
            SigningSession actualSigningSession =
                await this.signingRequestCoordinationService.SignDocumentAsync(
                    inputAction, inputImage, randomCancellationToken);

            // then
            actualSigningSession.Should().BeEquivalentTo(expectedSigningSession);

            this.signatureFieldOrchestrationServiceMock.Verify(service =>
                service.RetrieveSignatureFieldsAsync(
                    inputAction.TenantId, inputAction.SigningSessionId, randomCancellationToken),
                    Times.Once);

            this.signingSessionOrchestrationServiceMock.Verify(service =>
                service.SignDocumentAsync(inputAction, randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldSignDocumentWithSignatureFieldsAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            List<Participant> randomParticipants = CreateRandomParticipants();
            SigningAction inputAction = CreateRandomSigningAction();
            inputAction.ParticipantId = randomParticipants[0].Id;
            byte[] inputImage = GetRandomImage();
            SigningSession retrievedSigningSession = CreateRandomSigningSession();
            Document retrievedDocument = CreateRandomDocument(retrievedSigningSession);
            var retrievedContent = new MemoryStream();
            var stampedContent = new MemoryStream();

            List<SignatureField> retrievedSignatureFields =
                CreateRandomSignatureFields(retrievedSigningSession, randomParticipants);

            SignatureField signedSignatureField = retrievedSignatureFields[0].DeepClone();
            signedSignatureField.SignedDate = GetRandomDateTimeOffset();
            retrievedSignatureFields.Add(signedSignatureField);
            List<SignatureField> filledSignatureFields = [retrievedSignatureFields[0].DeepClone()];
            filledSignatureFields[0].Image = inputImage;
            SigningSession changedSigningSession = CreateRandomSigningSession();
            SigningSession expectedSigningSession = changedSigningSession.DeepClone();

            var sequence = new MockSequence();

            this.signatureFieldOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSignatureFieldsAsync(
                    inputAction.TenantId, inputAction.SigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedSignatureFields);

            this.signingSessionOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSigningSessionByIdAsync(
                    inputAction.TenantId, inputAction.SigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedSigningSession);

            this.documentOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveDocumentByIdAsync(retrievedSigningSession.DocumentId, randomCancellationToken))
                    .ReturnsAsync(retrievedDocument);

            this.documentOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveDocumentContentAsync(retrievedDocument, randomCancellationToken))
                    .ReturnsAsync(retrievedContent);

            this.signatureFieldOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.StampSignatureFieldsAsync(
                    retrievedContent, It.Is(SameSignatureFieldsAs(filledSignatureFields)), randomCancellationToken))
                    .ReturnsAsync(stampedContent);

            this.signingSessionOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.SignDocumentAsync(inputAction, randomCancellationToken))
                    .ReturnsAsync(changedSigningSession);

            this.signatureFieldOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.SignSignatureFieldsAsync(
                    It.Is(SameSignatureFieldsAs(filledSignatureFields)), randomCancellationToken))
                    .ReturnsAsync(filledSignatureFields);

            // when
            SigningSession actualSigningSession =
                await this.signingRequestCoordinationService.SignDocumentAsync(
                    inputAction, inputImage, randomCancellationToken);

            // then
            actualSigningSession.Should().BeEquivalentTo(expectedSigningSession);
            retrievedContent.CanRead.Should().BeFalse();
            stampedContent.CanRead.Should().BeFalse();

            this.signatureFieldOrchestrationServiceMock.Verify(service =>
                service.RetrieveSignatureFieldsAsync(
                    inputAction.TenantId, inputAction.SigningSessionId, randomCancellationToken),
                    Times.Once);

            this.signingSessionOrchestrationServiceMock.Verify(service =>
                service.RetrieveSigningSessionByIdAsync(
                    inputAction.TenantId, inputAction.SigningSessionId, randomCancellationToken),
                    Times.Once);

            this.documentOrchestrationServiceMock.Verify(service =>
                service.RetrieveDocumentByIdAsync(retrievedSigningSession.DocumentId, randomCancellationToken),
                    Times.Once);

            this.documentOrchestrationServiceMock.Verify(service =>
                service.RetrieveDocumentContentAsync(retrievedDocument, randomCancellationToken),
                    Times.Once);

            this.signatureFieldOrchestrationServiceMock.Verify(service =>
                service.StampSignatureFieldsAsync(
                    retrievedContent, It.Is(SameSignatureFieldsAs(filledSignatureFields)), randomCancellationToken),
                    Times.Once);

            this.signingSessionOrchestrationServiceMock.Verify(service =>
                service.SignDocumentAsync(inputAction, randomCancellationToken),
                    Times.Once);

            this.signatureFieldOrchestrationServiceMock.Verify(service =>
                service.SignSignatureFieldsAsync(
                    It.Is(SameSignatureFieldsAs(filledSignatureFields)), randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
