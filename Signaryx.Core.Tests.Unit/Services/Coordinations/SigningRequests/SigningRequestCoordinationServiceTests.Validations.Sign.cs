// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Core.Models.Services.Coordinations.SigningRequests.Exceptions;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SignatureFields;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;

namespace Signaryx.Core.Tests.Unit.Services.Coordinations.SigningRequests
{
    public partial class SigningRequestCoordinationServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnSignIfSigningActionIsNullAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            byte[] someImage = GetRandomImage();
            SigningAction nullSigningAction = null;

            var nullSigningRequestCoordinationException =
                new NullSigningRequestCoordinationException(
                    message: "Signing action is null.");

            var expectedException =
                new SigningRequestCoordinationValidationException(
                    message: "Signing request coordination validation error occurred, fix the errors and try again.",
                    innerException: nullSigningRequestCoordinationException);

            // when
            ValueTask<SigningSession> signDocumentTask =
                this.signingRequestCoordinationService.SignDocumentAsync(
                    nullSigningAction, someImage, randomCancellationToken);

            SigningRequestCoordinationValidationException actualException =
                await Assert.ThrowsAsync<SigningRequestCoordinationValidationException>(
                    signDocumentTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(InvalidSignatureImages), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowValidationExceptionOnSignIfSignatureImageIsInvalidAndLogItAsync(
            byte[] invalidImage,
            string message)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            List<Participant> randomParticipants = CreateRandomParticipants();
            SigningAction someAction = CreateRandomSigningAction();
            someAction.ParticipantId = randomParticipants[0].Id;

            List<SignatureField> retrievedSignatureFields =
                CreateRandomSignatureFields(CreateRandomSigningSession(), randomParticipants);

            var invalidSigningRequestCoordinationException =
                new InvalidSigningRequestCoordinationException(
                    message: "Signing request is invalid, fix the errors and try again.");

            invalidSigningRequestCoordinationException.AddData(
                key: "signatureImage",
                values: message);

            var sequence = new MockSequence();

            var expectedException =
                new SigningRequestCoordinationValidationException(
                    message: "Signing request coordination validation error occurred, fix the errors and try again.",
                    innerException: invalidSigningRequestCoordinationException);

            this.signatureFieldOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSignatureFieldsAsync(
                    someAction.TenantId, someAction.SigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedSignatureFields);

            // when
            ValueTask<SigningSession> signDocumentTask =
                this.signingRequestCoordinationService.SignDocumentAsync(
                    someAction, invalidImage, randomCancellationToken);

            SigningRequestCoordinationValidationException actualException =
                await Assert.ThrowsAsync<SigningRequestCoordinationValidationException>(
                    signDocumentTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signatureFieldOrchestrationServiceMock.Verify(service =>
                service.RetrieveSignatureFieldsAsync(
                    someAction.TenantId, someAction.SigningSessionId, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
