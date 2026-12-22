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
using Signaryx.Core.Models.Services.Foundations.SignatureFields;
using Signaryx.Core.Models.Services.Foundations.SignatureFields.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.SignatureFields
{
    public partial class SignatureFieldServiceTests
    {
        [Fact]
        public async Task ShouldThrowDependencyValidationExceptionOnModifyIfConcurrencyErrorOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            SignatureField someSignatureField = CreateRandomModifiedSignatureField(randomDateTimeOffset);
            SignatureField storageSignatureField = CreateStorageSignatureField(someSignatureField);
            var dbUpdateConcurrencyException = new DbUpdateConcurrencyException();
            dbUpdateConcurrencyException.Data.Add("ErrorCode", new List<string> { "DbUpdateConcurrencyException" });

            var lockedSignatureFieldException =
                new LockedSignatureFieldException(
                    message: "Signature field was changed by another request, try again.",
                    innerException: dbUpdateConcurrencyException,
                    data: dbUpdateConcurrencyException.Data);

            var expectedSignatureFieldDependencyValidationException =
                new SignatureFieldDependencyValidationException(
                    message: "Signature field dependency validation error occurred, fix the errors and try again.",
                    innerException: lockedSignatureFieldException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectSignatureFieldByIdAsync(someSignatureField.Id, randomCancellationToken))
                    .ReturnsAsync(storageSignatureField);

            this.storageBrokerMock.Setup(broker =>
                broker.UpdateSignatureFieldAsync(someSignatureField, storageSignatureField, randomCancellationToken))
                    .ThrowsAsync(dbUpdateConcurrencyException);

            // when
            ValueTask<SignatureField> modifySignatureFieldTask =
                this.signatureFieldService.ModifySignatureFieldAsync(
                    someSignatureField, randomCancellationToken);

            SignatureFieldDependencyValidationException actualSignatureFieldDependencyValidationException =
                await Assert.ThrowsAsync<SignatureFieldDependencyValidationException>(
                    modifySignatureFieldTask.AsTask);

            // then
            actualSignatureFieldDependencyValidationException.Should()
                .BeEquivalentTo(expectedSignatureFieldDependencyValidationException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectSignatureFieldByIdAsync(someSignatureField.Id, randomCancellationToken),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateSignatureFieldAsync(someSignatureField, storageSignatureField, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSignatureFieldDependencyValidationException))),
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
            SignatureField someSignatureField = CreateRandomModifiedSignatureField(randomDateTimeOffset);
            SignatureField storageSignatureField = CreateStorageSignatureField(someSignatureField);
            DbException dbException = CreateDbException();
            dbException.Data.Add("ErrorCode", new List<string> { "DbException" });

            var failedStorageSignatureFieldException =
                new FailedStorageSignatureFieldException(
                    message: "Failed signature field storage error occurred, contact support.",
                    innerException: dbException,
                    data: dbException.Data);

            var expectedSignatureFieldDependencyException =
                new SignatureFieldDependencyException(
                    message: "Signature field dependency error occurred, contact support.",
                    innerException: failedStorageSignatureFieldException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectSignatureFieldByIdAsync(someSignatureField.Id, randomCancellationToken))
                    .ReturnsAsync(storageSignatureField);

            this.storageBrokerMock.Setup(broker =>
                broker.UpdateSignatureFieldAsync(someSignatureField, storageSignatureField, randomCancellationToken))
                    .ThrowsAsync(dbException);

            // when
            ValueTask<SignatureField> modifySignatureFieldTask =
                this.signatureFieldService.ModifySignatureFieldAsync(
                    someSignatureField, randomCancellationToken);

            SignatureFieldDependencyException actualSignatureFieldDependencyException =
                await Assert.ThrowsAsync<SignatureFieldDependencyException>(
                    modifySignatureFieldTask.AsTask);

            // then
            actualSignatureFieldDependencyException.Should()
                .BeEquivalentTo(expectedSignatureFieldDependencyException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectSignatureFieldByIdAsync(someSignatureField.Id, randomCancellationToken),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateSignatureFieldAsync(someSignatureField, storageSignatureField, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogCriticalAsync(It.Is(SameExceptionAs(
                    expectedSignatureFieldDependencyException))),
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
            SignatureField someSignatureField = CreateRandomModifiedSignatureField(randomDateTimeOffset);
            SignatureField storageSignatureField = CreateStorageSignatureField(someSignatureField);
            var dbUpdateException = new DbUpdateException();
            dbUpdateException.Data.Add("ErrorCode", new List<string> { "DbUpdateException" });

            var failedStorageSignatureFieldException =
                new FailedStorageSignatureFieldException(
                    message: "Failed signature field storage error occurred, contact support.",
                    innerException: dbUpdateException,
                    data: dbUpdateException.Data);

            var expectedSignatureFieldDependencyException =
                new SignatureFieldDependencyException(
                    message: "Signature field dependency error occurred, contact support.",
                    innerException: failedStorageSignatureFieldException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectSignatureFieldByIdAsync(someSignatureField.Id, randomCancellationToken))
                    .ReturnsAsync(storageSignatureField);

            this.storageBrokerMock.Setup(broker =>
                broker.UpdateSignatureFieldAsync(someSignatureField, storageSignatureField, randomCancellationToken))
                    .ThrowsAsync(dbUpdateException);

            // when
            ValueTask<SignatureField> modifySignatureFieldTask =
                this.signatureFieldService.ModifySignatureFieldAsync(
                    someSignatureField, randomCancellationToken);

            SignatureFieldDependencyException actualSignatureFieldDependencyException =
                await Assert.ThrowsAsync<SignatureFieldDependencyException>(
                    modifySignatureFieldTask.AsTask);

            // then
            actualSignatureFieldDependencyException.Should()
                .BeEquivalentTo(expectedSignatureFieldDependencyException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectSignatureFieldByIdAsync(someSignatureField.Id, randomCancellationToken),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateSignatureFieldAsync(someSignatureField, storageSignatureField, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSignatureFieldDependencyException))),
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
            SignatureField someSignatureField = CreateRandomModifiedSignatureField(randomDateTimeOffset);
            SignatureField storageSignatureField = CreateStorageSignatureField(someSignatureField);
            var operationCanceledException = new OperationCanceledException();

            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            var timeoutSignatureFieldException =
                new TimeoutSignatureFieldException(
                    message: "Failed signature field timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedSignatureFieldDependencyException =
                new SignatureFieldDependencyException(
                    message: "Signature field dependency error occurred, contact support.",
                    innerException: timeoutSignatureFieldException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectSignatureFieldByIdAsync(someSignatureField.Id, randomCancellationToken))
                    .ReturnsAsync(storageSignatureField);

            this.storageBrokerMock.Setup(broker =>
                broker.UpdateSignatureFieldAsync(someSignatureField, storageSignatureField, randomCancellationToken))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<SignatureField> modifySignatureFieldTask =
                this.signatureFieldService.ModifySignatureFieldAsync(
                    someSignatureField, randomCancellationToken);

            SignatureFieldDependencyException actualSignatureFieldDependencyException =
                await Assert.ThrowsAsync<SignatureFieldDependencyException>(
                    modifySignatureFieldTask.AsTask);

            // then
            actualSignatureFieldDependencyException.Should()
                .BeEquivalentTo(expectedSignatureFieldDependencyException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectSignatureFieldByIdAsync(someSignatureField.Id, randomCancellationToken),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateSignatureFieldAsync(someSignatureField, storageSignatureField, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSignatureFieldDependencyException))),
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
            SignatureField someSignatureField = CreateRandomModifiedSignatureField(randomDateTimeOffset);
            SignatureField storageSignatureField = CreateStorageSignatureField(someSignatureField);
            var serviceException = new Exception(message: GetRandomString());
            serviceException.Data.Add("ErrorCode", new List<string> { "ServiceException" });

            var failedSignatureFieldServiceException =
                new FailedSignatureFieldServiceException(
                    message: "Failed signature field service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedSignatureFieldServiceException =
                new SignatureFieldServiceException(
                    message: "Signature field service error occurred, contact support.",
                    innerException: failedSignatureFieldServiceException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectSignatureFieldByIdAsync(someSignatureField.Id, randomCancellationToken))
                    .ReturnsAsync(storageSignatureField);

            this.storageBrokerMock.Setup(broker =>
                broker.UpdateSignatureFieldAsync(someSignatureField, storageSignatureField, randomCancellationToken))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<SignatureField> modifySignatureFieldTask =
                this.signatureFieldService.ModifySignatureFieldAsync(
                    someSignatureField, randomCancellationToken);

            SignatureFieldServiceException actualSignatureFieldServiceException =
                await Assert.ThrowsAsync<SignatureFieldServiceException>(
                    modifySignatureFieldTask.AsTask);

            // then
            actualSignatureFieldServiceException.Should()
                .BeEquivalentTo(expectedSignatureFieldServiceException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectSignatureFieldByIdAsync(someSignatureField.Id, randomCancellationToken),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateSignatureFieldAsync(someSignatureField, storageSignatureField, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSignatureFieldServiceException))),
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
            SignatureField someSignatureField = CreateRandomModifiedSignatureField(randomDateTimeOffset);
            var operationCanceledException = new OperationCanceledException();
            OperationCanceledException expectedException = operationCanceledException;

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectSignatureFieldByIdAsync(someSignatureField.Id, inputCancellationToken))
                    .Callback(cancellationTokenSource.Cancel)
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<SignatureField> modifySignatureFieldTask =
                this.signatureFieldService.ModifySignatureFieldAsync(
                    someSignatureField, inputCancellationToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    modifySignatureFieldTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectSignatureFieldByIdAsync(someSignatureField.Id, inputCancellationToken),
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
            SignatureField someSignatureField = CreateRandomModifiedSignatureField(randomDateTimeOffset);

            // when
            ValueTask<SignatureField> modifySignatureFieldTask =
                this.signatureFieldService.ModifySignatureFieldAsync(
                    someSignatureField, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                modifySignatureFieldTask.AsTask);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
