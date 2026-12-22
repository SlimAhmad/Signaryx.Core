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
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions.Exceptions;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Services.Orchestrations.SigningSessions
{
    public partial class SigningSessionOrchestrationServiceTests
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
            List<Participant> someParticipants = CreateRandomParticipants(someSigningSession);
            var sequence = new MockSequence();

            var expectedException =
                new SigningSessionOrchestrationDependencyValidationException(
                    message: "Signing session orchestration dependency validation error occurred, "
                        + "fix the errors and try again.",
                    innerException: dependencyValidationException.InnerException as Xeption);

            this.signingSessionProcessingServiceMock.InSequence(sequence).Setup(service =>
                service.EnsureSigningSessionAsync(someSigningSession, randomCancellationToken))
                    .ThrowsAsync(dependencyValidationException);

            // when
            ValueTask<SigningSession> createSigningSessionTask =
                this.signingSessionOrchestrationService.CreateSigningSessionAsync(
                    someSigningSession, someParticipants, randomCancellationToken);

            SigningSessionOrchestrationDependencyValidationException actualException =
                await Assert.ThrowsAsync<SigningSessionOrchestrationDependencyValidationException>(
                    createSigningSessionTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingSessionProcessingServiceMock.Verify(service =>
                service.EnsureSigningSessionAsync(someSigningSession, randomCancellationToken),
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
            List<Participant> someParticipants = CreateRandomParticipants(someSigningSession);
            var sequence = new MockSequence();

            var expectedException =
                new SigningSessionOrchestrationDependencyException(
                    message: "Signing session orchestration dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.signingSessionProcessingServiceMock.InSequence(sequence).Setup(service =>
                service.EnsureSigningSessionAsync(someSigningSession, randomCancellationToken))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<SigningSession> createSigningSessionTask =
                this.signingSessionOrchestrationService.CreateSigningSessionAsync(
                    someSigningSession, someParticipants, randomCancellationToken);

            SigningSessionOrchestrationDependencyException actualException =
                await Assert.ThrowsAsync<SigningSessionOrchestrationDependencyException>(
                    createSigningSessionTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingSessionProcessingServiceMock.Verify(service =>
                service.EnsureSigningSessionAsync(someSigningSession, randomCancellationToken),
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
            List<Participant> someParticipants = CreateRandomParticipants(someSigningSession);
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
                service.EnsureSigningSessionAsync(someSigningSession, randomCancellationToken))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<SigningSession> createSigningSessionTask =
                this.signingSessionOrchestrationService.CreateSigningSessionAsync(
                    someSigningSession, someParticipants, randomCancellationToken);

            SigningSessionOrchestrationServiceException actualException =
                await Assert.ThrowsAsync<SigningSessionOrchestrationServiceException>(
                    createSigningSessionTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingSessionProcessingServiceMock.Verify(service =>
                service.EnsureSigningSessionAsync(someSigningSession, randomCancellationToken),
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
            List<Participant> someParticipants = CreateRandomParticipants(someSigningSession);
            var sequence = new MockSequence();
            var operationCanceledException = new OperationCanceledException();
            OperationCanceledException expectedException = operationCanceledException;

            this.signingSessionProcessingServiceMock.InSequence(sequence).Setup(service =>
                service.EnsureSigningSessionAsync(someSigningSession, inputCancellationToken))
                    .Callback(cancellationTokenSource.Cancel)
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<SigningSession> createSigningSessionTask =
                this.signingSessionOrchestrationService.CreateSigningSessionAsync(
                    someSigningSession, someParticipants, inputCancellationToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    createSigningSessionTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);

            this.signingSessionProcessingServiceMock.Verify(service =>
                service.EnsureSigningSessionAsync(someSigningSession, inputCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnCreateIfAlreadyCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);
            SigningSession someSigningSession = CreateRandomSigningSession();
            List<Participant> someParticipants = CreateRandomParticipants(someSigningSession);
            var sequence = new MockSequence();

            // when
            ValueTask<SigningSession> createSigningSessionTask =
                this.signingSessionOrchestrationService.CreateSigningSessionAsync(
                    someSigningSession, someParticipants, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                createSigningSessionTask.AsTask);

            VerifyNoOtherCalls();
        }
    }
}
