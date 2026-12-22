// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.Participants.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.Participants
{
    public partial class ParticipantServiceTests
    {
        [Fact]
        public async Task ShouldThrowCriticalDependencyExceptionOnRetrieveBySigningSessionIdIfDatabaseErrorOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someSigningSessionId = Guid.NewGuid();
            DbException dbException = CreateDbException();
            dbException.Data.Add("ErrorCode", new List<string> { "DbException" });

            var failedStorageParticipantException =
                new FailedStorageParticipantException(
                    message: "Failed participant storage error occurred, contact support.",
                    innerException: dbException,
                    data: dbException.Data);

            var expectedParticipantDependencyException =
                new ParticipantDependencyException(
                    message: "Participant dependency error occurred, contact support.",
                    innerException: failedStorageParticipantException);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectParticipantsBySigningSessionIdAsync(someSigningSessionId, randomCancellationToken))
                    .ThrowsAsync(dbException);

            // when
            ValueTask<List<Participant>> retrieveParticipantsBySigningSessionIdTask =
                this.participantService.RetrieveParticipantsBySigningSessionIdAsync(
                    someSigningSessionId, randomCancellationToken);

            ParticipantDependencyException actualParticipantDependencyException =
                await Assert.ThrowsAsync<ParticipantDependencyException>(
                    retrieveParticipantsBySigningSessionIdTask.AsTask);

            // then
            actualParticipantDependencyException.Should()
                .BeEquivalentTo(expectedParticipantDependencyException);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectParticipantsBySigningSessionIdAsync(someSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogCriticalAsync(It.Is(SameExceptionAs(
                    expectedParticipantDependencyException))),
                        Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnRetrieveBySigningSessionIdIfTimeoutOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someSigningSessionId = Guid.NewGuid();
            var operationCanceledException = new OperationCanceledException();

            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            var timeoutParticipantException =
                new TimeoutParticipantException(
                    message: "Failed participant timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedParticipantDependencyException =
                new ParticipantDependencyException(
                    message: "Participant dependency error occurred, contact support.",
                    innerException: timeoutParticipantException);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectParticipantsBySigningSessionIdAsync(someSigningSessionId, randomCancellationToken))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<List<Participant>> retrieveParticipantsBySigningSessionIdTask =
                this.participantService.RetrieveParticipantsBySigningSessionIdAsync(
                    someSigningSessionId, randomCancellationToken);

            ParticipantDependencyException actualParticipantDependencyException =
                await Assert.ThrowsAsync<ParticipantDependencyException>(
                    retrieveParticipantsBySigningSessionIdTask.AsTask);

            // then
            actualParticipantDependencyException.Should()
                .BeEquivalentTo(expectedParticipantDependencyException);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectParticipantsBySigningSessionIdAsync(someSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedParticipantDependencyException))),
                        Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRetrieveBySigningSessionIdIfExceptionOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someSigningSessionId = Guid.NewGuid();
            var serviceException = new Exception(message: GetRandomString());
            serviceException.Data.Add("ErrorCode", new List<string> { "ServiceException" });

            var failedParticipantServiceException =
                new FailedParticipantServiceException(
                    message: "Failed participant service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedParticipantServiceException =
                new ParticipantServiceException(
                    message: "Participant service error occurred, contact support.",
                    innerException: failedParticipantServiceException);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectParticipantsBySigningSessionIdAsync(someSigningSessionId, randomCancellationToken))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<List<Participant>> retrieveParticipantsBySigningSessionIdTask =
                this.participantService.RetrieveParticipantsBySigningSessionIdAsync(
                    someSigningSessionId, randomCancellationToken);

            ParticipantServiceException actualParticipantServiceException =
                await Assert.ThrowsAsync<ParticipantServiceException>(
                    retrieveParticipantsBySigningSessionIdTask.AsTask);

            // then
            actualParticipantServiceException.Should()
                .BeEquivalentTo(expectedParticipantServiceException);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectParticipantsBySigningSessionIdAsync(someSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedParticipantServiceException))),
                        Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRethrowOperationCanceledExceptionOnRetrieveBySigningSessionIdIfCanceledWhileRetrievingAsync()
        {
            // given
            using var cancellationTokenSource = new CancellationTokenSource();
            CancellationToken inputCancellationToken = cancellationTokenSource.Token;
            Guid someSigningSessionId = Guid.NewGuid();
            var operationCanceledException = new OperationCanceledException();
            OperationCanceledException expectedException = operationCanceledException;

            this.storageBrokerMock.Setup(broker =>
                broker.SelectParticipantsBySigningSessionIdAsync(someSigningSessionId, inputCancellationToken))
                    .Callback(cancellationTokenSource.Cancel)
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<List<Participant>> retrieveParticipantsBySigningSessionIdTask =
                this.participantService.RetrieveParticipantsBySigningSessionIdAsync(
                    someSigningSessionId, inputCancellationToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    retrieveParticipantsBySigningSessionIdTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectParticipantsBySigningSessionIdAsync(someSigningSessionId, inputCancellationToken),
                    Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnRetrieveBySigningSessionIdIfAlreadyCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);
            Guid someSigningSessionId = Guid.NewGuid();

            // when
            ValueTask<List<Participant>> retrieveParticipantsBySigningSessionIdTask =
                this.participantService.RetrieveParticipantsBySigningSessionIdAsync(
                    someSigningSessionId, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                retrieveParticipantsBySigningSessionIdTask.AsTask);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
