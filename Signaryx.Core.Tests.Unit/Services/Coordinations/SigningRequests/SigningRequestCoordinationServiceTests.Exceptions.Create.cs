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
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SignatureFields;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Services.Coordinations.SigningRequests
{
    public partial class SigningRequestCoordinationServiceTests
    {
        [Theory]
        [MemberData(nameof(DependencyValidationExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyValidationExceptionOnCreateIfDependencyIsInvalidAndLogItAsync(
            Xeption dependencyValidationException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningSession someSigningSession = CreateRandomSigningSession();
            List<Participant> someParticipants = CreateRandomParticipants();
            List<SignatureField> someSignatureFields = [];
            var sequence = new MockSequence();

            var expectedException =
                new SigningRequestCoordinationDependencyValidationException(
                    message: "Signing request coordination dependency validation error occurred, "
                        + "fix the errors and try again.",
                    innerException: dependencyValidationException.InnerException as Xeption);

            this.documentOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveDocumentByIdAsync(someSigningSession.DocumentId, randomCancellationToken))
                    .ThrowsAsync(dependencyValidationException);

            // when
            ValueTask<SigningSession> createSigningSessionTask =
                this.signingRequestCoordinationService.CreateSigningSessionAsync(
                    someSigningSession, someParticipants, someSignatureFields, randomCancellationToken);

            SigningRequestCoordinationDependencyValidationException actualException =
                await Assert.ThrowsAsync<SigningRequestCoordinationDependencyValidationException>(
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

        [Theory]
        [MemberData(nameof(DependencyExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyExceptionOnCreateIfDependencyErrorOccursAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningSession someSigningSession = CreateRandomSigningSession();
            List<Participant> someParticipants = CreateRandomParticipants();
            List<SignatureField> someSignatureFields = [];
            var sequence = new MockSequence();

            var expectedException =
                new SigningRequestCoordinationDependencyException(
                    message: "Signing request coordination dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.documentOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveDocumentByIdAsync(someSigningSession.DocumentId, randomCancellationToken))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<SigningSession> createSigningSessionTask =
                this.signingRequestCoordinationService.CreateSigningSessionAsync(
                    someSigningSession, someParticipants, someSignatureFields, randomCancellationToken);

            SigningRequestCoordinationDependencyException actualException =
                await Assert.ThrowsAsync<SigningRequestCoordinationDependencyException>(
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
        public async Task ShouldThrowServiceExceptionOnCreateIfExceptionOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningSession someSigningSession = CreateRandomSigningSession();
            List<Participant> someParticipants = CreateRandomParticipants();
            List<SignatureField> someSignatureFields = [];
            var sequence = new MockSequence();
            var serviceException = new Exception(message: GetRandomString());
            serviceException.Data.Add("ErrorCode", new List<string> { "ServiceException" });

            var failedSigningRequestCoordinationServiceException =
                new FailedSigningRequestCoordinationServiceException(
                    message: "Failed signing request coordination service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedException =
                new SigningRequestCoordinationServiceException(
                    message: "Signing request coordination service error occurred, contact support.",
                    innerException: failedSigningRequestCoordinationServiceException);

            this.documentOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveDocumentByIdAsync(someSigningSession.DocumentId, randomCancellationToken))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<SigningSession> createSigningSessionTask =
                this.signingRequestCoordinationService.CreateSigningSessionAsync(
                    someSigningSession, someParticipants, someSignatureFields, randomCancellationToken);

            SigningRequestCoordinationServiceException actualException =
                await Assert.ThrowsAsync<SigningRequestCoordinationServiceException>(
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
        public async Task ShouldRethrowOperationCanceledExceptionOnCreateIfCanceledAsync()
        {
            // given
            using var cancellationTokenSource = new CancellationTokenSource();
            CancellationToken inputCancellationToken = cancellationTokenSource.Token;
            SigningSession someSigningSession = CreateRandomSigningSession();
            List<Participant> someParticipants = CreateRandomParticipants();
            List<SignatureField> someSignatureFields = [];
            var sequence = new MockSequence();
            var operationCanceledException = new OperationCanceledException();
            OperationCanceledException expectedException = operationCanceledException;

            this.documentOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveDocumentByIdAsync(someSigningSession.DocumentId, inputCancellationToken))
                    .Callback(cancellationTokenSource.Cancel)
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<SigningSession> createSigningSessionTask =
                this.signingRequestCoordinationService.CreateSigningSessionAsync(
                    someSigningSession, someParticipants, someSignatureFields, inputCancellationToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    createSigningSessionTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);

            this.documentOrchestrationServiceMock.Verify(service =>
                service.RetrieveDocumentByIdAsync(someSigningSession.DocumentId, inputCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnCreateIfAlreadyCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);
            SigningSession someSigningSession = CreateRandomSigningSession();
            List<Participant> someParticipants = CreateRandomParticipants();
            List<SignatureField> someSignatureFields = [];
            var sequence = new MockSequence();

            // when
            ValueTask<SigningSession> createSigningSessionTask =
                this.signingRequestCoordinationService.CreateSigningSessionAsync(
                    someSigningSession, someParticipants, someSignatureFields, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                createSigningSessionTask.AsTask);

            VerifyNoOtherCalls();
        }
    }
}
