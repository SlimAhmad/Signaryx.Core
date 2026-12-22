// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Threading;
using System.Threading.Tasks;
using EFxceptions.Models.Exceptions;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.Participants.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.Participants
{
    public partial class ParticipantServiceTests
    {
        [Fact]
        public async Task ShouldThrowCriticalDependencyExceptionOnAddIfDatabaseErrorOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            Participant someParticipant = CreateRandomParticipant(randomDateTimeOffset);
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
                broker.InsertParticipantAsync(someParticipant, randomCancellationToken))
                    .ThrowsAsync(dbException);

            // when
            ValueTask<Participant> addParticipantTask =
                this.participantService.AddParticipantAsync(
                    someParticipant, randomCancellationToken);

            ParticipantDependencyException actualParticipantDependencyException =
                await Assert.ThrowsAsync<ParticipantDependencyException>(
                    addParticipantTask.AsTask);

            // then
            actualParticipantDependencyException.Should()
                .BeEquivalentTo(expectedParticipantDependencyException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertParticipantAsync(someParticipant, randomCancellationToken),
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
        public async Task ShouldThrowDependencyValidationExceptionOnAddIfParticipantAlreadyExistsAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            Participant someParticipant = CreateRandomParticipant(randomDateTimeOffset);
            var duplicateKeyException = new DuplicateKeyException(GetRandomString());
            duplicateKeyException.Data.Add("ErrorCode", new List<string> { "DuplicateKeyException" });

            var alreadyExistsParticipantException =
                new AlreadyExistsParticipantException(
                    message: "Participant with the same id already exists.",
                    innerException: duplicateKeyException,
                    data: duplicateKeyException.Data);

            var expectedParticipantDependencyValidationException =
                new ParticipantDependencyValidationException(
                    message: "Participant dependency validation error occurred, fix the errors and try again.",
                    innerException: alreadyExistsParticipantException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.InsertParticipantAsync(someParticipant, randomCancellationToken))
                    .ThrowsAsync(duplicateKeyException);

            // when
            ValueTask<Participant> addParticipantTask =
                this.participantService.AddParticipantAsync(
                    someParticipant, randomCancellationToken);

            ParticipantDependencyValidationException actualParticipantDependencyValidationException =
                await Assert.ThrowsAsync<ParticipantDependencyValidationException>(
                    addParticipantTask.AsTask);

            // then
            actualParticipantDependencyValidationException.Should()
                .BeEquivalentTo(expectedParticipantDependencyValidationException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertParticipantAsync(someParticipant, randomCancellationToken),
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
        public async Task ShouldThrowDependencyExceptionOnAddIfDatabaseUpdateErrorOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            Participant someParticipant = CreateRandomParticipant(randomDateTimeOffset);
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
                broker.InsertParticipantAsync(someParticipant, randomCancellationToken))
                    .ThrowsAsync(dbUpdateException);

            // when
            ValueTask<Participant> addParticipantTask =
                this.participantService.AddParticipantAsync(
                    someParticipant, randomCancellationToken);

            ParticipantDependencyException actualParticipantDependencyException =
                await Assert.ThrowsAsync<ParticipantDependencyException>(
                    addParticipantTask.AsTask);

            // then
            actualParticipantDependencyException.Should()
                .BeEquivalentTo(expectedParticipantDependencyException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertParticipantAsync(someParticipant, randomCancellationToken),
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
        public async Task ShouldThrowDependencyExceptionOnAddIfTimeoutOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            Participant someParticipant = CreateRandomParticipant(randomDateTimeOffset);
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
                broker.InsertParticipantAsync(someParticipant, randomCancellationToken))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<Participant> addParticipantTask =
                this.participantService.AddParticipantAsync(
                    someParticipant, randomCancellationToken);

            ParticipantDependencyException actualParticipantDependencyException =
                await Assert.ThrowsAsync<ParticipantDependencyException>(
                    addParticipantTask.AsTask);

            // then
            actualParticipantDependencyException.Should()
                .BeEquivalentTo(expectedParticipantDependencyException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertParticipantAsync(someParticipant, randomCancellationToken),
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
        public async Task ShouldThrowServiceExceptionOnAddIfExceptionOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            Participant someParticipant = CreateRandomParticipant(randomDateTimeOffset);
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
                broker.InsertParticipantAsync(someParticipant, randomCancellationToken))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<Participant> addParticipantTask =
                this.participantService.AddParticipantAsync(
                    someParticipant, randomCancellationToken);

            ParticipantServiceException actualParticipantServiceException =
                await Assert.ThrowsAsync<ParticipantServiceException>(
                    addParticipantTask.AsTask);

            // then
            actualParticipantServiceException.Should()
                .BeEquivalentTo(expectedParticipantServiceException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertParticipantAsync(someParticipant, randomCancellationToken),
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
        public async Task ShouldRethrowOperationCanceledExceptionOnAddIfCanceledWhileAddingAsync()
        {
            // given
            using var cancellationTokenSource = new CancellationTokenSource();
            CancellationToken inputCancellationToken = cancellationTokenSource.Token;
            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            Participant someParticipant = CreateRandomParticipant(randomDateTimeOffset);
            var operationCanceledException = new OperationCanceledException();
            OperationCanceledException expectedException = operationCanceledException;

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.InsertParticipantAsync(someParticipant, inputCancellationToken))
                    .Callback(cancellationTokenSource.Cancel)
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<Participant> addParticipantTask =
                this.participantService.AddParticipantAsync(
                    someParticipant, inputCancellationToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    addParticipantTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertParticipantAsync(someParticipant, inputCancellationToken),
                    Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnAddIfAlreadyCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);
            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            Participant someParticipant = CreateRandomParticipant(randomDateTimeOffset);

            // when
            ValueTask<Participant> addParticipantTask =
                this.participantService.AddParticipantAsync(
                    someParticipant, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                addParticipantTask.AsTask);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
