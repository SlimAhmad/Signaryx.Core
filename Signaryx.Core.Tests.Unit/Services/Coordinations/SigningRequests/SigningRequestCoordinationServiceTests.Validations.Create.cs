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
using Signaryx.Core.Models.Services.Coordinations.SigningRequests.Exceptions;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SignatureFields;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;

namespace Signaryx.Core.Tests.Unit.Services.Coordinations.SigningRequests
{
    public partial class SigningRequestCoordinationServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnCreateIfSigningSessionIsNullAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            List<Participant> someParticipants = CreateRandomParticipants();
            List<SignatureField> someSignatureFields = [];
            SigningSession nullSigningSession = null;

            var nullSigningRequestCoordinationException =
                new NullSigningRequestCoordinationException(
                    message: "Signing session is null.");

            var expectedException =
                new SigningRequestCoordinationValidationException(
                    message: "Signing request coordination validation error occurred, fix the errors and try again.",
                    innerException: nullSigningRequestCoordinationException);

            // when
            ValueTask<SigningSession> createSigningSessionTask =
                this.signingRequestCoordinationService.CreateSigningSessionAsync(
                    nullSigningSession, someParticipants, someSignatureFields, randomCancellationToken);

            SigningRequestCoordinationValidationException actualException =
                await Assert.ThrowsAsync<SigningRequestCoordinationValidationException>(
                    createSigningSessionTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnCreateIfDocumentDoesNotMatchAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningSession someSigningSession = CreateRandomSigningSession();
            List<Participant> someParticipants = CreateRandomParticipants();
            List<SignatureField> someSignatureFields = [];
            Document retrievedDocument = CreateRandomDocument(someSigningSession);
            retrievedDocument.TenantId = Guid.NewGuid();
            retrievedDocument.Hash = GetRandomString();

            var invalidSigningRequestCoordinationException =
                new InvalidSigningRequestCoordinationException(
                    message: "Signing request is invalid, fix the errors and try again.");

            invalidSigningRequestCoordinationException.AddData(
                key: nameof(SigningSession.TenantId),
                values: "Document belongs to another tenant");

            invalidSigningRequestCoordinationException.AddData(
                key: nameof(SigningSession.DocumentHash),
                values: "Does not match the document");

            var sequence = new MockSequence();

            var expectedException =
                new SigningRequestCoordinationValidationException(
                    message: "Signing request coordination validation error occurred, fix the errors and try again.",
                    innerException: invalidSigningRequestCoordinationException);

            this.documentOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveDocumentByIdAsync(someSigningSession.DocumentId, randomCancellationToken))
                    .ReturnsAsync(retrievedDocument);

            // when
            ValueTask<SigningSession> createSigningSessionTask =
                this.signingRequestCoordinationService.CreateSigningSessionAsync(
                    someSigningSession, someParticipants, someSignatureFields, randomCancellationToken);

            SigningRequestCoordinationValidationException actualException =
                await Assert.ThrowsAsync<SigningRequestCoordinationValidationException>(
                    createSigningSessionTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.documentOrchestrationServiceMock.Verify(service =>
                service.RetrieveDocumentByIdAsync(someSigningSession.DocumentId, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnCreateIfParticipantsAreNullAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningSession someSigningSession = CreateRandomSigningSession();
            List<SignatureField> someSignatureFields = [];
            List<Participant> nullParticipants = null;

            var nullSigningRequestCoordinationException =
                new NullSigningRequestCoordinationException(
                    message: "Participants are null.");

            var expectedException =
                new SigningRequestCoordinationValidationException(
                    message: "Signing request coordination validation error occurred, fix the errors and try again.",
                    innerException: nullSigningRequestCoordinationException);

            // when
            ValueTask<SigningSession> createSigningSessionTask =
                this.signingRequestCoordinationService.CreateSigningSessionAsync(
                    someSigningSession, nullParticipants, someSignatureFields, randomCancellationToken);

            SigningRequestCoordinationValidationException actualException =
                await Assert.ThrowsAsync<SigningRequestCoordinationValidationException>(
                    createSigningSessionTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnCreateIfSignatureFieldsAreNullAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningSession someSigningSession = CreateRandomSigningSession();
            List<Participant> someParticipants = CreateRandomParticipants();
            List<SignatureField> nullSignatureFields = null;

            var nullSigningRequestCoordinationException =
                new NullSigningRequestCoordinationException(
                    message: "Signature fields are null.");

            var expectedException =
                new SigningRequestCoordinationValidationException(
                    message: "Signing request coordination validation error occurred, fix the errors and try again.",
                    innerException: nullSigningRequestCoordinationException);

            // when
            ValueTask<SigningSession> createSigningSessionTask =
                this.signingRequestCoordinationService.CreateSigningSessionAsync(
                    someSigningSession, someParticipants, nullSignatureFields, randomCancellationToken);

            SigningRequestCoordinationValidationException actualException =
                await Assert.ThrowsAsync<SigningRequestCoordinationValidationException>(
                    createSigningSessionTask.AsTask);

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
        [MemberData(nameof(MismatchedSignatureFields), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowValidationExceptionOnCreateIfSignatureFieldDoesNotMatchAndLogItAsync(
            Action<SignatureField> changeSignatureField,
            string parameter,
            string message)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningSession someSigningSession = CreateRandomSigningSession();
            List<Participant> someParticipants = CreateRandomParticipants();

            List<SignatureField> someSignatureFields =
                CreateRandomSignatureFields(someSigningSession, someParticipants);

            changeSignatureField(someSignatureFields[1]);

            var invalidSigningRequestCoordinationException =
                new InvalidSigningRequestCoordinationException(
                    message: "Signing request is invalid, fix the errors and try again.");

            invalidSigningRequestCoordinationException.AddData(
                key: parameter,
                values: message);

            var expectedException =
                new SigningRequestCoordinationValidationException(
                    message: "Signing request coordination validation error occurred, fix the errors and try again.",
                    innerException: invalidSigningRequestCoordinationException);

            // when
            ValueTask<SigningSession> createSigningSessionTask =
                this.signingRequestCoordinationService.CreateSigningSessionAsync(
                    someSigningSession, someParticipants, someSignatureFields, randomCancellationToken);

            SigningRequestCoordinationValidationException actualException =
                await Assert.ThrowsAsync<SigningRequestCoordinationValidationException>(
                    createSigningSessionTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnCreateIfProviderHasNoPlaceToSignAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningSession someSigningSession = CreateRandomSigningSession();
            List<Participant> someParticipants = CreateRandomParticipants();

            List<SignatureField> someSignatureFields =
                CreateRandomSignatureFields(someSigningSession, someParticipants);

            someSigningSession.ProviderName = GetRandomString();
            someParticipants.ForEach(participant => participant.RequiresCode = false);

            someSignatureFields.RemoveAll(signatureField =>
                signatureField.ParticipantId == someParticipants[1].Id);

            var invalidSigningRequestCoordinationException =
                new InvalidSigningRequestCoordinationException(
                    message: "Signing request is invalid, fix the errors and try again.");

            invalidSigningRequestCoordinationException.AddData(
                key: nameof(SignatureField.ParticipantId),
                values: "Every participant needs one when a provider handles the signing");

            var expectedException =
                new SigningRequestCoordinationValidationException(
                    message: "Signing request coordination validation error occurred, fix the errors and try again.",
                    innerException: invalidSigningRequestCoordinationException);

            // when
            ValueTask<SigningSession> createSigningSessionTask =
                this.signingRequestCoordinationService.CreateSigningSessionAsync(
                    someSigningSession, someParticipants, someSignatureFields, randomCancellationToken);

            SigningRequestCoordinationValidationException actualException =
                await Assert.ThrowsAsync<SigningRequestCoordinationValidationException>(
                    createSigningSessionTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnCreateIfProviderParticipantRequiresCodeAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningSession someSigningSession = CreateRandomSigningSession();
            List<Participant> someParticipants = CreateRandomParticipants();

            List<SignatureField> someSignatureFields =
                CreateRandomSignatureFields(someSigningSession, someParticipants);

            someSigningSession.ProviderName = GetRandomString();
            someParticipants.ForEach(participant => participant.RequiresCode = false);
            someParticipants[1].RequiresCode = true;

            var invalidSigningRequestCoordinationException =
                new InvalidSigningRequestCoordinationException(
                    message: "Signing request is invalid, fix the errors and try again.");

            invalidSigningRequestCoordinationException.AddData(
                key: nameof(Participant.RequiresCode),
                values: "One-time codes only work for people who sign in Signaryx");

            var expectedException =
                new SigningRequestCoordinationValidationException(
                    message: "Signing request coordination validation error occurred, fix the errors and try again.",
                    innerException: invalidSigningRequestCoordinationException);

            // when
            ValueTask<SigningSession> createSigningSessionTask =
                this.signingRequestCoordinationService.CreateSigningSessionAsync(
                    someSigningSession, someParticipants, someSignatureFields, randomCancellationToken);

            SigningRequestCoordinationValidationException actualException =
                await Assert.ThrowsAsync<SigningRequestCoordinationValidationException>(
                    createSigningSessionTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
