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
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions.Exceptions;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Services.Orchestrations.SigningSessions
{
    public partial class SigningSessionOrchestrationServiceTests
    {
        [Theory]
        [MemberData(nameof(DependencyValidationExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyValidationExceptionOnRetrieveSignerIfDependencyIsInvalidAndLogItAsync(
            Xeption dependencyValidationException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningSession someSigningSession = CreateRandomSigningSession();
            SigningAction someAction = CreateRandomSigningAction(someSigningSession);
            var sequence = new MockSequence();

            var expectedException =
                new SigningSessionOrchestrationDependencyValidationException(
                    message: "Signing session orchestration dependency validation error occurred, "
                        + "fix the errors and try again.",
                    innerException: dependencyValidationException.InnerException as Xeption);

            this.signingSessionProcessingServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSigningSessionByIdAsync(someAction.SigningSessionId, randomCancellationToken))
                    .ThrowsAsync(dependencyValidationException);

            // when
            ValueTask<Participant> retrieveSignerTask =
                this.signingSessionOrchestrationService.RetrieveSignerAsync(
                    someAction, randomCancellationToken);

            SigningSessionOrchestrationDependencyValidationException actualException =
                await Assert.ThrowsAsync<SigningSessionOrchestrationDependencyValidationException>(
                    retrieveSignerTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingSessionProcessingServiceMock.Verify(service =>
                service.RetrieveSigningSessionByIdAsync(someAction.SigningSessionId, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyExceptionOnRetrieveSignerIfDependencyErrorOccursAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningSession someSigningSession = CreateRandomSigningSession();
            SigningAction someAction = CreateRandomSigningAction(someSigningSession);
            var sequence = new MockSequence();

            var expectedException =
                new SigningSessionOrchestrationDependencyException(
                    message: "Signing session orchestration dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.signingSessionProcessingServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSigningSessionByIdAsync(someAction.SigningSessionId, randomCancellationToken))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<Participant> retrieveSignerTask =
                this.signingSessionOrchestrationService.RetrieveSignerAsync(
                    someAction, randomCancellationToken);

            SigningSessionOrchestrationDependencyException actualException =
                await Assert.ThrowsAsync<SigningSessionOrchestrationDependencyException>(
                    retrieveSignerTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingSessionProcessingServiceMock.Verify(service =>
                service.RetrieveSigningSessionByIdAsync(someAction.SigningSessionId, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRetrieveSignerIfExceptionOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningSession someSigningSession = CreateRandomSigningSession();
            SigningAction someAction = CreateRandomSigningAction(someSigningSession);
            var sequence = new MockSequence();
            var serviceException = new Exception(message: GetRandomString());
            serviceException.Data.Add("ErrorCode", new List<string> { "ServiceException" });

            var failedSigningSessionOrchestrationServiceException =
                new FailedSigningSessionOrchestrationServiceException(
                    message: "Failed signing session orchestration service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedException =
                new SigningSessionOrchestrationServiceException(
                    message: "Signing session orchestration service error occurred, contact support.",
                    innerException: failedSigningSessionOrchestrationServiceException);

            this.signingSessionProcessingServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSigningSessionByIdAsync(someAction.SigningSessionId, randomCancellationToken))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<Participant> retrieveSignerTask =
                this.signingSessionOrchestrationService.RetrieveSignerAsync(
                    someAction, randomCancellationToken);

            SigningSessionOrchestrationServiceException actualException =
                await Assert.ThrowsAsync<SigningSessionOrchestrationServiceException>(
                    retrieveSignerTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingSessionProcessingServiceMock.Verify(service =>
                service.RetrieveSigningSessionByIdAsync(someAction.SigningSessionId, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRethrowOperationCanceledExceptionOnRetrieveSignerIfCanceledAsync()
        {
            // given
            using var cancellationTokenSource = new CancellationTokenSource();
            CancellationToken inputCancellationToken = cancellationTokenSource.Token;
            SigningSession someSigningSession = CreateRandomSigningSession();
            SigningAction someAction = CreateRandomSigningAction(someSigningSession);
            var sequence = new MockSequence();
            var operationCanceledException = new OperationCanceledException();
            OperationCanceledException expectedException = operationCanceledException;

            this.signingSessionProcessingServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSigningSessionByIdAsync(someAction.SigningSessionId, inputCancellationToken))
                    .Callback(cancellationTokenSource.Cancel)
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<Participant> retrieveSignerTask =
                this.signingSessionOrchestrationService.RetrieveSignerAsync(
                    someAction, inputCancellationToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    retrieveSignerTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);

            this.signingSessionProcessingServiceMock.Verify(service =>
                service.RetrieveSigningSessionByIdAsync(someAction.SigningSessionId, inputCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnRetrieveSignerIfAlreadyCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);
            SigningSession someSigningSession = CreateRandomSigningSession();
            SigningAction someAction = CreateRandomSigningAction(someSigningSession);
            var sequence = new MockSequence();

            // when
            ValueTask<Participant> retrieveSignerTask =
                this.signingSessionOrchestrationService.RetrieveSignerAsync(
                    someAction, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                retrieveSignerTask.AsTask);

            VerifyNoOtherCalls();
        }
    }
}
