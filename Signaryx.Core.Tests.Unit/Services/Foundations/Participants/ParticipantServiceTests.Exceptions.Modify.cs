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
using Microsoft.EntityFrameworkCore;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.Participants.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.Participants
{
    public partial class ParticipantServiceTests
    {
        [Fact]
        public async Task ShouldThrowDependencyValidationExceptionOnModifyIfConcurrencyErrorOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            Participant someParticipant = CreateRandomModifiedParticipant(randomDateTimeOffset);
            Participant storageParticipant = CreateStorageParticipant(someParticipant);
            var dbUpdateConcurrencyException = new DbUpdateConcurrencyException();
            dbUpdateConcurrencyException.Data.Add("ErrorCode", new List<string> { "DbUpdateConcurrencyException" });

            var lockedParticipantException =
                new LockedParticipantException(
                    message: "Participant was changed by another request, try again.",
                    innerException: dbUpdateConcurrencyException,
                    data: dbUpdateConcurrencyException.Data);

            var expectedParticipantDependencyValidationException =
                new ParticipantDependencyValidationException(
                    message: "Participant dependency validation error occurred, fix the errors and try again.",
                    innerException: lockedParticipantException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectParticipantByIdAsync(someParticipant.Id, randomCancellationToken))
                    .ReturnsAsync(storageParticipant);

            this.storageBrokerMock.Setup(broker =>
                broker.UpdateParticipantAsync(someParticipant, storageParticipant, randomCancellationToken))
                    .ThrowsAsync(dbUpdateConcurrencyException);

            // when
            ValueTask<Participant> modifyParticipantTask =
                this.participantService.ModifyParticipantAsync(
                    someParticipant, randomCancellationToken);

            ParticipantDependencyValidationException actualParticipantDependencyValidationException =
                await Assert.ThrowsAsync<ParticipantDependencyValidationException>(
                    modifyParticipantTask.AsTask);

            // then
            actualParticipantDependencyValidationException.Should()
                .BeEquivalentTo(expectedParticipantDependencyValidationException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectParticipantByIdAsync(someParticipant.Id, randomCancellationToken),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateParticipantAsync(someParticipant, storageParticipant, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedParticipantDependencyValidationException))),
                        Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowCriticalDependencyExceptionOnModifyIfDatabaseErrorOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            Participant someParticipant = CreateRandomModifiedParticipant(randomDateTimeOffset);
            Participant storageParticipant = CreateStorageParticipant(someParticipant);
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

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectParticipantByIdAsync(someParticipant.Id, randomCancellationToken))
                    .ReturnsAsync(storageParticipant);

            this.storageBrokerMock.Setup(broker =>
                broker.UpdateParticipantAsync(someParticipant, storageParticipant, randomCancellationToken))
                    .ThrowsAsync(dbException);

            // when
            ValueTask<Participant> modifyParticipantTask =
                this.participantService.ModifyParticipantAsync(
                    someParticipant, randomCancellationToken);

            ParticipantDependencyException actualParticipantDependencyException =
                await Assert.ThrowsAsync<ParticipantDependencyException>(
                    modifyParticipantTask.AsTask);

            // then
            actualParticipantDependencyException.Should()
                .BeEquivalentTo(expectedParticipantDependencyException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectParticipantByIdAsync(someParticipant.Id, randomCancellationToken),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateParticipantAsync(someParticipant, storageParticipant, randomCancellationToken),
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
        public async Task ShouldThrowDependencyExceptionOnModifyIfDatabaseUpdateErrorOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            Participant someParticipant = CreateRandomModifiedParticipant(randomDateTimeOffset);
            Participant storageParticipant = CreateStorageParticipant(someParticipant);
            var dbUpdateException = new DbUpdateException();
            dbUpdateException.Data.Add("ErrorCode", new List<string> { "DbUpdateException" });

            var failedStorageParticipantException =
                new FailedStorageParticipantException(
                    message: "Failed participant storage error occurred, contact support.",
                    innerException: dbUpdateException,
                    data: dbUpdateException.Data);

            var expectedParticipantDependencyException =
                new ParticipantDependencyException(
                    message: "Participant dependency error occurred, contact support.",
                    innerException: failedStorageParticipantException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectParticipantByIdAsync(someParticipant.Id, randomCancellationToken))
                    .ReturnsAsync(storageParticipant);

            this.storageBrokerMock.Setup(broker =>
                broker.UpdateParticipantAsync(someParticipant, storageParticipant, randomCancellationToken))
                    .ThrowsAsync(dbUpdateException);

            // when
            ValueTask<Participant> modifyParticipantTask =
                this.participantService.ModifyParticipantAsync(
                    someParticipant, randomCancellationToken);

            ParticipantDependencyException actualParticipantDependencyException =
                await Assert.ThrowsAsync<ParticipantDependencyException>(
                    modifyParticipantTask.AsTask);

            // then
            actualParticipantDependencyException.Should()
                .BeEquivalentTo(expectedParticipantDependencyException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectParticipantByIdAsync(someParticipant.Id, randomCancellationToken),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateParticipantAsync(someParticipant, storageParticipant, randomCancellationToken),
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
        public async Task ShouldThrowDependencyExceptionOnModifyIfTimeoutOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            Participant someParticipant = CreateRandomModifiedParticipant(randomDateTimeOffset);
            Participant storageParticipant = CreateStorageParticipant(someParticipant);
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

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectParticipantByIdAsync(someParticipant.Id, randomCancellationToken))
                    .ReturnsAsync(storageParticipant);

            this.storageBrokerMock.Setup(broker =>
                broker.UpdateParticipantAsync(someParticipant, storageParticipant, randomCancellationToken))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<Participant> modifyParticipantTask =
                this.participantService.ModifyParticipantAsync(
                    someParticipant, randomCancellationToken);

            ParticipantDependencyException actualParticipantDependencyException =
                await Assert.ThrowsAsync<ParticipantDependencyException>(
                    modifyParticipantTask.AsTask);

            // then
            actualParticipantDependencyException.Should()
                .BeEquivalentTo(expectedParticipantDependencyException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectParticipantByIdAsync(someParticipant.Id, randomCancellationToken),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateParticipantAsync(someParticipant, storageParticipant, randomCancellationToken),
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
        public async Task ShouldThrowServiceExceptionOnModifyIfExceptionOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            Participant someParticipant = CreateRandomModifiedParticipant(randomDateTimeOffset);
            Participant storageParticipant = CreateStorageParticipant(someParticipant);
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

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectParticipantByIdAsync(someParticipant.Id, randomCancellationToken))
                    .ReturnsAsync(storageParticipant);

            this.storageBrokerMock.Setup(broker =>
                broker.UpdateParticipantAsync(someParticipant, storageParticipant, randomCancellationToken))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<Participant> modifyParticipantTask =
                this.participantService.ModifyParticipantAsync(
                    someParticipant, randomCancellationToken);

            ParticipantServiceException actualParticipantServiceException =
                await Assert.ThrowsAsync<ParticipantServiceException>(
                    modifyParticipantTask.AsTask);

            // then
            actualParticipantServiceException.Should()
                .BeEquivalentTo(expectedParticipantServiceException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectParticipantByIdAsync(someParticipant.Id, randomCancellationToken),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateParticipantAsync(someParticipant, storageParticipant, randomCancellationToken),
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
        public async Task ShouldRethrowOperationCanceledExceptionOnModifyIfCanceledWhileModifyingAsync()
        {
            // given
            using var cancellationTokenSource = new CancellationTokenSource();
            CancellationToken inputCancellationToken = cancellationTokenSource.Token;
            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            Participant someParticipant = CreateRandomModifiedParticipant(randomDateTimeOffset);
            var operationCanceledException = new OperationCanceledException();
            OperationCanceledException expectedException = operationCanceledException;

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectParticipantByIdAsync(someParticipant.Id, inputCancellationToken))
                    .Callback(cancellationTokenSource.Cancel)
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<Participant> modifyParticipantTask =
                this.participantService.ModifyParticipantAsync(
                    someParticipant, inputCancellationToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    modifyParticipantTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectParticipantByIdAsync(someParticipant.Id, inputCancellationToken),
                    Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnModifyIfAlreadyCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);
            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            Participant someParticipant = CreateRandomModifiedParticipant(randomDateTimeOffset);

            // when
            ValueTask<Participant> modifyParticipantTask =
                this.participantService.ModifyParticipantAsync(
                    someParticipant, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                modifyParticipantTask.AsTask);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
