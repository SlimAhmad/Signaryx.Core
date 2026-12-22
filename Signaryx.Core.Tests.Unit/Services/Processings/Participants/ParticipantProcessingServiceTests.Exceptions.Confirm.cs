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
using Signaryx.Core.Models.Services.Processings.Participants.Exceptions;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Services.Processings.Participants
{
    public partial class ParticipantProcessingServiceTests
    {
        [Theory]
        [MemberData(nameof(DependencyValidationExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyValidationExceptionOnConfirmIfDependencyIsInvalidAndLogItAsync(
            Xeption dependencyValidationException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someSigningSessionId = Guid.NewGuid();
            Guid someParticipantId = Guid.NewGuid();

            var expectedException =
                new ParticipantProcessingDependencyValidationException(
                    message: "Participant processing dependency validation error occurred, "
                        + "fix the errors and try again.",
                    innerException: dependencyValidationException.InnerException as Xeption);

            this.participantServiceMock.Setup(service =>
                service.RetrieveParticipantsBySigningSessionIdAsync(someSigningSessionId, randomCancellationToken))
                    .ThrowsAsync(dependencyValidationException);

            // when
            ValueTask<Participant> confirmParticipantTask =
                this.participantProcessingService.ConfirmParticipantAsync(
                    someSigningSessionId, someParticipantId, randomCancellationToken);

            ParticipantProcessingDependencyValidationException actualException =
                await Assert.ThrowsAsync<ParticipantProcessingDependencyValidationException>(
                    confirmParticipantTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.participantServiceMock.Verify(service =>
                service.RetrieveParticipantsBySigningSessionIdAsync(someSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyExceptionOnConfirmIfDependencyErrorOccursAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someSigningSessionId = Guid.NewGuid();
            Guid someParticipantId = Guid.NewGuid();

            var expectedException =
                new ParticipantProcessingDependencyException(
                    message: "Participant processing dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.participantServiceMock.Setup(service =>
                service.RetrieveParticipantsBySigningSessionIdAsync(someSigningSessionId, randomCancellationToken))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<Participant> confirmParticipantTask =
                this.participantProcessingService.ConfirmParticipantAsync(
                    someSigningSessionId, someParticipantId, randomCancellationToken);

            ParticipantProcessingDependencyException actualException =
                await Assert.ThrowsAsync<ParticipantProcessingDependencyException>(
                    confirmParticipantTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.participantServiceMock.Verify(service =>
                service.RetrieveParticipantsBySigningSessionIdAsync(someSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnConfirmIfExceptionOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someSigningSessionId = Guid.NewGuid();
            Guid someParticipantId = Guid.NewGuid();
            var serviceException = new Exception(message: GetRandomString());
            serviceException.Data.Add("ErrorCode", new List<string> { "ServiceException" });

            var failedParticipantProcessingServiceException =
                new FailedParticipantProcessingServiceException(
                    message: "Failed participant processing service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedException =
                new ParticipantProcessingServiceException(
                    message: "Participant processing service error occurred, contact support.",
                    innerException: failedParticipantProcessingServiceException);

            this.participantServiceMock.Setup(service =>
                service.RetrieveParticipantsBySigningSessionIdAsync(someSigningSessionId, randomCancellationToken))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<Participant> confirmParticipantTask =
                this.participantProcessingService.ConfirmParticipantAsync(
                    someSigningSessionId, someParticipantId, randomCancellationToken);

            ParticipantProcessingServiceException actualException =
                await Assert.ThrowsAsync<ParticipantProcessingServiceException>(
                    confirmParticipantTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.participantServiceMock.Verify(service =>
                service.RetrieveParticipantsBySigningSessionIdAsync(someSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRethrowOperationCanceledExceptionOnConfirmIfCanceledAsync()
        {
            // given
            using var cancellationTokenSource = new CancellationTokenSource();
            CancellationToken inputCancellationToken = cancellationTokenSource.Token;
            Guid someSigningSessionId = Guid.NewGuid();
            Guid someParticipantId = Guid.NewGuid();
            var operationCanceledException = new OperationCanceledException();
            OperationCanceledException expectedException = operationCanceledException;

            this.participantServiceMock.Setup(service =>
                service.RetrieveParticipantsBySigningSessionIdAsync(someSigningSessionId, inputCancellationToken))
                    .Callback(cancellationTokenSource.Cancel)
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<Participant> confirmParticipantTask =
                this.participantProcessingService.ConfirmParticipantAsync(
                    someSigningSessionId, someParticipantId, inputCancellationToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    confirmParticipantTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);

            this.participantServiceMock.Verify(service =>
                service.RetrieveParticipantsBySigningSessionIdAsync(someSigningSessionId, inputCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnConfirmIfAlreadyCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);
            Guid someSigningSessionId = Guid.NewGuid();
            Guid someParticipantId = Guid.NewGuid();

            // when
            ValueTask<Participant> confirmParticipantTask =
                this.participantProcessingService.ConfirmParticipantAsync(
                    someSigningSessionId, someParticipantId, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                confirmParticipantTask.AsTask);

            VerifyNoOtherCalls();
        }
    }
}
