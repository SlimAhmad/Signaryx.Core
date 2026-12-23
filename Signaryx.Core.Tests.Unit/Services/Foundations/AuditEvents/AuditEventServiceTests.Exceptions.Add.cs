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
using Signaryx.Core.Models.Services.Foundations.AuditEvents;
using Signaryx.Core.Models.Services.Foundations.AuditEvents.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.AuditEvents
{
    public partial class AuditEventServiceTests
    {
        [Fact]
        public async Task ShouldThrowCriticalDependencyExceptionOnAddIfDatabaseErrorOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            AuditEvent someAuditEvent = CreateRandomAuditEvent(randomDateTimeOffset);
            DbException dbException = CreateDbException();
            dbException.Data.Add("ErrorCode", new List<string> { "DbException" });

            var failedStorageAuditEventException =
                new FailedStorageAuditEventException(
                    message: "Failed audit event storage error occurred, contact support.",
                    innerException: dbException,
                    data: dbException.Data);

            var expectedAuditEventDependencyException =
                new AuditEventDependencyException(
                    message: "Audit event dependency error occurred, contact support.",
                    innerException: failedStorageAuditEventException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.InsertAuditEventAsync(someAuditEvent, randomCancellationToken))
                    .ThrowsAsync(dbException);

            // when
            ValueTask<AuditEvent> addAuditEventTask =
                this.auditEventService.AddAuditEventAsync(
                    someAuditEvent, randomCancellationToken);

            AuditEventDependencyException actualAuditEventDependencyException =
                await Assert.ThrowsAsync<AuditEventDependencyException>(
                    addAuditEventTask.AsTask);

            // then
            actualAuditEventDependencyException.Should()
                .BeEquivalentTo(expectedAuditEventDependencyException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertAuditEventAsync(someAuditEvent, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogCriticalAsync(It.Is(SameExceptionAs(
                    expectedAuditEventDependencyException))),
                        Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyValidationExceptionOnAddIfAuditEventAlreadyExistsAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            AuditEvent someAuditEvent = CreateRandomAuditEvent(randomDateTimeOffset);
            var duplicateKeyException = new DuplicateKeyException(GetRandomString());
            duplicateKeyException.Data.Add("ErrorCode", new List<string> { "DuplicateKeyException" });

            var alreadyExistsAuditEventException =
                new AlreadyExistsAuditEventException(
                    message: "Audit event with the same id already exists.",
                    innerException: duplicateKeyException,
                    data: duplicateKeyException.Data);

            var expectedAuditEventDependencyValidationException =
                new AuditEventDependencyValidationException(
                    message: "Audit event dependency validation error occurred, fix the errors and try again.",
                    innerException: alreadyExistsAuditEventException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.InsertAuditEventAsync(someAuditEvent, randomCancellationToken))
                    .ThrowsAsync(duplicateKeyException);

            // when
            ValueTask<AuditEvent> addAuditEventTask =
                this.auditEventService.AddAuditEventAsync(
                    someAuditEvent, randomCancellationToken);

            AuditEventDependencyValidationException actualAuditEventDependencyValidationException =
                await Assert.ThrowsAsync<AuditEventDependencyValidationException>(
                    addAuditEventTask.AsTask);

            // then
            actualAuditEventDependencyValidationException.Should()
                .BeEquivalentTo(expectedAuditEventDependencyValidationException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertAuditEventAsync(someAuditEvent, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedAuditEventDependencyValidationException))),
                        Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyValidationExceptionOnAddIfSequenceNumberIsTakenAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            AuditEvent someAuditEvent = CreateRandomAuditEvent(randomDateTimeOffset);
            var duplicateKeyWithUniqueIndexException =
                new DuplicateKeyWithUniqueIndexException(GetRandomString());

            duplicateKeyWithUniqueIndexException.Data.Add(
                "ErrorCode",
                new List<string> { "DuplicateKeyWithUniqueIndexException" });

            var alreadyExistsAuditEventException =
                new AlreadyExistsAuditEventException(
                    message: "Audit event was recorded by another request, try again.",
                    innerException: duplicateKeyWithUniqueIndexException,
                    data: duplicateKeyWithUniqueIndexException.Data);

            var expectedAuditEventDependencyValidationException =
                new AuditEventDependencyValidationException(
                    message: "Audit event dependency validation error occurred, fix the errors and try again.",
                    innerException: alreadyExistsAuditEventException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.InsertAuditEventAsync(someAuditEvent, randomCancellationToken))
                    .ThrowsAsync(duplicateKeyWithUniqueIndexException);

            // when
            ValueTask<AuditEvent> addAuditEventTask =
                this.auditEventService.AddAuditEventAsync(
                    someAuditEvent, randomCancellationToken);

            AuditEventDependencyValidationException actualAuditEventDependencyValidationException =
                await Assert.ThrowsAsync<AuditEventDependencyValidationException>(
                    addAuditEventTask.AsTask);

            // then
            actualAuditEventDependencyValidationException.Should()
                .BeEquivalentTo(expectedAuditEventDependencyValidationException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertAuditEventAsync(someAuditEvent, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedAuditEventDependencyValidationException))),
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
            AuditEvent someAuditEvent = CreateRandomAuditEvent(randomDateTimeOffset);
            var dbUpdateException = new DbUpdateException();
            dbUpdateException.Data.Add("ErrorCode", new List<string> { "DbUpdateException" });

            var failedStorageAuditEventException =
                new FailedStorageAuditEventException(
                    message: "Failed audit event storage error occurred, contact support.",
                    innerException: dbUpdateException,
                    data: dbUpdateException.Data);

            var expectedAuditEventDependencyException =
                new AuditEventDependencyException(
                    message: "Audit event dependency error occurred, contact support.",
                    innerException: failedStorageAuditEventException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.InsertAuditEventAsync(someAuditEvent, randomCancellationToken))
                    .ThrowsAsync(dbUpdateException);

            // when
            ValueTask<AuditEvent> addAuditEventTask =
                this.auditEventService.AddAuditEventAsync(
                    someAuditEvent, randomCancellationToken);

            AuditEventDependencyException actualAuditEventDependencyException =
                await Assert.ThrowsAsync<AuditEventDependencyException>(
                    addAuditEventTask.AsTask);

            // then
            actualAuditEventDependencyException.Should()
                .BeEquivalentTo(expectedAuditEventDependencyException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertAuditEventAsync(someAuditEvent, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedAuditEventDependencyException))),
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
            AuditEvent someAuditEvent = CreateRandomAuditEvent(randomDateTimeOffset);
            var operationCanceledException = new OperationCanceledException();

            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            var timeoutAuditEventException =
                new TimeoutAuditEventException(
                    message: "Failed audit event timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedAuditEventDependencyException =
                new AuditEventDependencyException(
                    message: "Audit event dependency error occurred, contact support.",
                    innerException: timeoutAuditEventException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.InsertAuditEventAsync(someAuditEvent, randomCancellationToken))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<AuditEvent> addAuditEventTask =
                this.auditEventService.AddAuditEventAsync(
                    someAuditEvent, randomCancellationToken);

            AuditEventDependencyException actualAuditEventDependencyException =
                await Assert.ThrowsAsync<AuditEventDependencyException>(
                    addAuditEventTask.AsTask);

            // then
            actualAuditEventDependencyException.Should()
                .BeEquivalentTo(expectedAuditEventDependencyException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertAuditEventAsync(someAuditEvent, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedAuditEventDependencyException))),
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
            AuditEvent someAuditEvent = CreateRandomAuditEvent(randomDateTimeOffset);
            var serviceException = new Exception(message: GetRandomString());
            serviceException.Data.Add("ErrorCode", new List<string> { "ServiceException" });

            var failedAuditEventServiceException =
                new FailedAuditEventServiceException(
                    message: "Failed audit event service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedAuditEventServiceException =
                new AuditEventServiceException(
                    message: "Audit event service error occurred, contact support.",
                    innerException: failedAuditEventServiceException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.InsertAuditEventAsync(someAuditEvent, randomCancellationToken))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<AuditEvent> addAuditEventTask =
                this.auditEventService.AddAuditEventAsync(
                    someAuditEvent, randomCancellationToken);

            AuditEventServiceException actualAuditEventServiceException =
                await Assert.ThrowsAsync<AuditEventServiceException>(
                    addAuditEventTask.AsTask);

            // then
            actualAuditEventServiceException.Should()
                .BeEquivalentTo(expectedAuditEventServiceException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertAuditEventAsync(someAuditEvent, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedAuditEventServiceException))),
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
            AuditEvent someAuditEvent = CreateRandomAuditEvent(randomDateTimeOffset);
            var operationCanceledException = new OperationCanceledException();
            OperationCanceledException expectedException = operationCanceledException;

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.InsertAuditEventAsync(someAuditEvent, inputCancellationToken))
                    .Callback(cancellationTokenSource.Cancel)
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<AuditEvent> addAuditEventTask =
                this.auditEventService.AddAuditEventAsync(
                    someAuditEvent, inputCancellationToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    addAuditEventTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertAuditEventAsync(someAuditEvent, inputCancellationToken),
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
            AuditEvent someAuditEvent = CreateRandomAuditEvent(randomDateTimeOffset);

            // when
            ValueTask<AuditEvent> addAuditEventTask =
                this.auditEventService.AddAuditEventAsync(
                    someAuditEvent, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                addAuditEventTask.AsTask);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
