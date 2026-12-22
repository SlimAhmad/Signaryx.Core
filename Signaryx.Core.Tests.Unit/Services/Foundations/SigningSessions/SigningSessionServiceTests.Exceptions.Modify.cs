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
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Foundations.SigningSessions.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.SigningSessions
{
    public partial class SigningSessionServiceTests
    {
        [Fact]
        public async Task ShouldThrowDependencyValidationExceptionOnModifyIfConcurrencyErrorOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            SigningSession someSigningSession = CreateRandomModifiedSigningSession(randomDateTimeOffset);
            SigningSession storageSigningSession = CreateStorageSigningSession(someSigningSession);
            var dbUpdateConcurrencyException = new DbUpdateConcurrencyException();
            dbUpdateConcurrencyException.Data.Add("ErrorCode", new List<string> { "DbUpdateConcurrencyException" });

            var lockedSigningSessionException =
                new LockedSigningSessionException(
                    message: "Signing session was changed by another request, try again.",
                    innerException: dbUpdateConcurrencyException,
                    data: dbUpdateConcurrencyException.Data);

            var expectedSigningSessionDependencyValidationException =
                new SigningSessionDependencyValidationException(
                    message: "Signing session dependency validation error occurred, fix the errors and try again.",
                    innerException: lockedSigningSessionException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectSigningSessionByIdAsync(someSigningSession.Id, randomCancellationToken))
                    .ReturnsAsync(storageSigningSession);

            this.storageBrokerMock.Setup(broker =>
                broker.UpdateSigningSessionAsync(someSigningSession, storageSigningSession, randomCancellationToken))
                    .ThrowsAsync(dbUpdateConcurrencyException);

            // when
            ValueTask<SigningSession> modifySigningSessionTask =
                this.signingSessionService.ModifySigningSessionAsync(
                    someSigningSession, randomCancellationToken);

            SigningSessionDependencyValidationException actualSigningSessionDependencyValidationException =
                await Assert.ThrowsAsync<SigningSessionDependencyValidationException>(
                    modifySigningSessionTask.AsTask);

            // then
            actualSigningSessionDependencyValidationException.Should()
                .BeEquivalentTo(expectedSigningSessionDependencyValidationException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectSigningSessionByIdAsync(someSigningSession.Id, randomCancellationToken),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateSigningSessionAsync(someSigningSession, storageSigningSession, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSigningSessionDependencyValidationException))),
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
            SigningSession someSigningSession = CreateRandomModifiedSigningSession(randomDateTimeOffset);
            SigningSession storageSigningSession = CreateStorageSigningSession(someSigningSession);
            DbException dbException = CreateDbException();
            dbException.Data.Add("ErrorCode", new List<string> { "DbException" });

            var failedStorageSigningSessionException =
                new FailedStorageSigningSessionException(
                    message: "Failed signing session storage error occurred, contact support.",
                    innerException: dbException,
                    data: dbException.Data);

            var expectedSigningSessionDependencyException =
                new SigningSessionDependencyException(
                    message: "Signing session dependency error occurred, contact support.",
                    innerException: failedStorageSigningSessionException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectSigningSessionByIdAsync(someSigningSession.Id, randomCancellationToken))
                    .ReturnsAsync(storageSigningSession);

            this.storageBrokerMock.Setup(broker =>
                broker.UpdateSigningSessionAsync(someSigningSession, storageSigningSession, randomCancellationToken))
                    .ThrowsAsync(dbException);

            // when
            ValueTask<SigningSession> modifySigningSessionTask =
                this.signingSessionService.ModifySigningSessionAsync(
                    someSigningSession, randomCancellationToken);

            SigningSessionDependencyException actualSigningSessionDependencyException =
                await Assert.ThrowsAsync<SigningSessionDependencyException>(
                    modifySigningSessionTask.AsTask);

            // then
            actualSigningSessionDependencyException.Should()
                .BeEquivalentTo(expectedSigningSessionDependencyException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectSigningSessionByIdAsync(someSigningSession.Id, randomCancellationToken),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateSigningSessionAsync(someSigningSession, storageSigningSession, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogCriticalAsync(It.Is(SameExceptionAs(
                    expectedSigningSessionDependencyException))),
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
            SigningSession someSigningSession = CreateRandomModifiedSigningSession(randomDateTimeOffset);
            SigningSession storageSigningSession = CreateStorageSigningSession(someSigningSession);
            var dbUpdateException = new DbUpdateException();
            dbUpdateException.Data.Add("ErrorCode", new List<string> { "DbUpdateException" });

            var failedStorageSigningSessionException =
                new FailedStorageSigningSessionException(
                    message: "Failed signing session storage error occurred, contact support.",
                    innerException: dbUpdateException,
                    data: dbUpdateException.Data);

            var expectedSigningSessionDependencyException =
                new SigningSessionDependencyException(
                    message: "Signing session dependency error occurred, contact support.",
                    innerException: failedStorageSigningSessionException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectSigningSessionByIdAsync(someSigningSession.Id, randomCancellationToken))
                    .ReturnsAsync(storageSigningSession);

            this.storageBrokerMock.Setup(broker =>
                broker.UpdateSigningSessionAsync(someSigningSession, storageSigningSession, randomCancellationToken))
                    .ThrowsAsync(dbUpdateException);

            // when
            ValueTask<SigningSession> modifySigningSessionTask =
                this.signingSessionService.ModifySigningSessionAsync(
                    someSigningSession, randomCancellationToken);

            SigningSessionDependencyException actualSigningSessionDependencyException =
                await Assert.ThrowsAsync<SigningSessionDependencyException>(
                    modifySigningSessionTask.AsTask);

            // then
            actualSigningSessionDependencyException.Should()
                .BeEquivalentTo(expectedSigningSessionDependencyException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectSigningSessionByIdAsync(someSigningSession.Id, randomCancellationToken),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateSigningSessionAsync(someSigningSession, storageSigningSession, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSigningSessionDependencyException))),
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
            SigningSession someSigningSession = CreateRandomModifiedSigningSession(randomDateTimeOffset);
            SigningSession storageSigningSession = CreateStorageSigningSession(someSigningSession);
            var operationCanceledException = new OperationCanceledException();

            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            var timeoutSigningSessionException =
                new TimeoutSigningSessionException(
                    message: "Failed signing session timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedSigningSessionDependencyException =
                new SigningSessionDependencyException(
                    message: "Signing session dependency error occurred, contact support.",
                    innerException: timeoutSigningSessionException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectSigningSessionByIdAsync(someSigningSession.Id, randomCancellationToken))
                    .ReturnsAsync(storageSigningSession);

            this.storageBrokerMock.Setup(broker =>
                broker.UpdateSigningSessionAsync(someSigningSession, storageSigningSession, randomCancellationToken))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<SigningSession> modifySigningSessionTask =
                this.signingSessionService.ModifySigningSessionAsync(
                    someSigningSession, randomCancellationToken);

            SigningSessionDependencyException actualSigningSessionDependencyException =
                await Assert.ThrowsAsync<SigningSessionDependencyException>(
                    modifySigningSessionTask.AsTask);

            // then
            actualSigningSessionDependencyException.Should()
                .BeEquivalentTo(expectedSigningSessionDependencyException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectSigningSessionByIdAsync(someSigningSession.Id, randomCancellationToken),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateSigningSessionAsync(someSigningSession, storageSigningSession, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSigningSessionDependencyException))),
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
            SigningSession someSigningSession = CreateRandomModifiedSigningSession(randomDateTimeOffset);
            SigningSession storageSigningSession = CreateStorageSigningSession(someSigningSession);
            var serviceException = new Exception(message: GetRandomString());
            serviceException.Data.Add("ErrorCode", new List<string> { "ServiceException" });

            var failedSigningSessionServiceException =
                new FailedSigningSessionServiceException(
                    message: "Failed signing session service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedSigningSessionServiceException =
                new SigningSessionServiceException(
                    message: "Signing session service error occurred, contact support.",
                    innerException: failedSigningSessionServiceException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectSigningSessionByIdAsync(someSigningSession.Id, randomCancellationToken))
                    .ReturnsAsync(storageSigningSession);

            this.storageBrokerMock.Setup(broker =>
                broker.UpdateSigningSessionAsync(someSigningSession, storageSigningSession, randomCancellationToken))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<SigningSession> modifySigningSessionTask =
                this.signingSessionService.ModifySigningSessionAsync(
                    someSigningSession, randomCancellationToken);

            SigningSessionServiceException actualSigningSessionServiceException =
                await Assert.ThrowsAsync<SigningSessionServiceException>(
                    modifySigningSessionTask.AsTask);

            // then
            actualSigningSessionServiceException.Should()
                .BeEquivalentTo(expectedSigningSessionServiceException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectSigningSessionByIdAsync(someSigningSession.Id, randomCancellationToken),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateSigningSessionAsync(someSigningSession, storageSigningSession, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSigningSessionServiceException))),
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
            SigningSession someSigningSession = CreateRandomModifiedSigningSession(randomDateTimeOffset);
            var operationCanceledException = new OperationCanceledException();
            OperationCanceledException expectedException = operationCanceledException;

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectSigningSessionByIdAsync(someSigningSession.Id, inputCancellationToken))
                    .Callback(cancellationTokenSource.Cancel)
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<SigningSession> modifySigningSessionTask =
                this.signingSessionService.ModifySigningSessionAsync(
                    someSigningSession, inputCancellationToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    modifySigningSessionTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectSigningSessionByIdAsync(someSigningSession.Id, inputCancellationToken),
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
            SigningSession someSigningSession = CreateRandomModifiedSigningSession(randomDateTimeOffset);

            // when
            ValueTask<SigningSession> modifySigningSessionTask =
                this.signingSessionService.ModifySigningSessionAsync(
                    someSigningSession, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                modifySigningSessionTask.AsTask);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
