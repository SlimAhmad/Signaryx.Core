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
using Signaryx.Core.Models.Services.Foundations.SigningCodes;
using Signaryx.Core.Models.Services.Foundations.SigningCodes.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.SigningCodes
{
    public partial class SigningCodeServiceTests
    {
        [Fact]
        public async Task ShouldThrowDependencyValidationExceptionOnModifyIfConcurrencyErrorOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            SigningCode someSigningCode = CreateRandomModifiedSigningCode(randomDateTimeOffset);
            SigningCode storageSigningCode = CreateStorageSigningCode(someSigningCode);
            var dbUpdateConcurrencyException = new DbUpdateConcurrencyException();
            dbUpdateConcurrencyException.Data.Add("ErrorCode", new List<string> { "DbUpdateConcurrencyException" });

            var lockedSigningCodeException =
                new LockedSigningCodeException(
                    message: "Signing code was changed by another request, try again.",
                    innerException: dbUpdateConcurrencyException,
                    data: dbUpdateConcurrencyException.Data);

            var expectedSigningCodeDependencyValidationException =
                new SigningCodeDependencyValidationException(
                    message: "Signing code dependency validation error occurred, fix the errors and try again.",
                    innerException: lockedSigningCodeException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectSigningCodeByIdAsync(someSigningCode.Id, randomCancellationToken))
                    .ReturnsAsync(storageSigningCode);

            this.storageBrokerMock.Setup(broker =>
                broker.UpdateSigningCodeAsync(someSigningCode, storageSigningCode, randomCancellationToken))
                    .ThrowsAsync(dbUpdateConcurrencyException);

            // when
            ValueTask<SigningCode> modifySigningCodeTask =
                this.signingCodeService.ModifySigningCodeAsync(
                    someSigningCode, randomCancellationToken);

            SigningCodeDependencyValidationException actualSigningCodeDependencyValidationException =
                await Assert.ThrowsAsync<SigningCodeDependencyValidationException>(
                    modifySigningCodeTask.AsTask);

            // then
            actualSigningCodeDependencyValidationException.Should()
                .BeEquivalentTo(expectedSigningCodeDependencyValidationException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectSigningCodeByIdAsync(someSigningCode.Id, randomCancellationToken),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateSigningCodeAsync(someSigningCode, storageSigningCode, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSigningCodeDependencyValidationException))),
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
            SigningCode someSigningCode = CreateRandomModifiedSigningCode(randomDateTimeOffset);
            SigningCode storageSigningCode = CreateStorageSigningCode(someSigningCode);
            DbException dbException = CreateDbException();
            dbException.Data.Add("ErrorCode", new List<string> { "DbException" });

            var failedStorageSigningCodeException =
                new FailedStorageSigningCodeException(
                    message: "Failed signing code storage error occurred, contact support.",
                    innerException: dbException,
                    data: dbException.Data);

            var expectedSigningCodeDependencyException =
                new SigningCodeDependencyException(
                    message: "Signing code dependency error occurred, contact support.",
                    innerException: failedStorageSigningCodeException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectSigningCodeByIdAsync(someSigningCode.Id, randomCancellationToken))
                    .ReturnsAsync(storageSigningCode);

            this.storageBrokerMock.Setup(broker =>
                broker.UpdateSigningCodeAsync(someSigningCode, storageSigningCode, randomCancellationToken))
                    .ThrowsAsync(dbException);

            // when
            ValueTask<SigningCode> modifySigningCodeTask =
                this.signingCodeService.ModifySigningCodeAsync(
                    someSigningCode, randomCancellationToken);

            SigningCodeDependencyException actualSigningCodeDependencyException =
                await Assert.ThrowsAsync<SigningCodeDependencyException>(
                    modifySigningCodeTask.AsTask);

            // then
            actualSigningCodeDependencyException.Should()
                .BeEquivalentTo(expectedSigningCodeDependencyException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectSigningCodeByIdAsync(someSigningCode.Id, randomCancellationToken),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateSigningCodeAsync(someSigningCode, storageSigningCode, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogCriticalAsync(It.Is(SameExceptionAs(
                    expectedSigningCodeDependencyException))),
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
            SigningCode someSigningCode = CreateRandomModifiedSigningCode(randomDateTimeOffset);
            SigningCode storageSigningCode = CreateStorageSigningCode(someSigningCode);
            var dbUpdateException = new DbUpdateException();
            dbUpdateException.Data.Add("ErrorCode", new List<string> { "DbUpdateException" });

            var failedStorageSigningCodeException =
                new FailedStorageSigningCodeException(
                    message: "Failed signing code storage error occurred, contact support.",
                    innerException: dbUpdateException,
                    data: dbUpdateException.Data);

            var expectedSigningCodeDependencyException =
                new SigningCodeDependencyException(
                    message: "Signing code dependency error occurred, contact support.",
                    innerException: failedStorageSigningCodeException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectSigningCodeByIdAsync(someSigningCode.Id, randomCancellationToken))
                    .ReturnsAsync(storageSigningCode);

            this.storageBrokerMock.Setup(broker =>
                broker.UpdateSigningCodeAsync(someSigningCode, storageSigningCode, randomCancellationToken))
                    .ThrowsAsync(dbUpdateException);

            // when
            ValueTask<SigningCode> modifySigningCodeTask =
                this.signingCodeService.ModifySigningCodeAsync(
                    someSigningCode, randomCancellationToken);

            SigningCodeDependencyException actualSigningCodeDependencyException =
                await Assert.ThrowsAsync<SigningCodeDependencyException>(
                    modifySigningCodeTask.AsTask);

            // then
            actualSigningCodeDependencyException.Should()
                .BeEquivalentTo(expectedSigningCodeDependencyException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectSigningCodeByIdAsync(someSigningCode.Id, randomCancellationToken),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateSigningCodeAsync(someSigningCode, storageSigningCode, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSigningCodeDependencyException))),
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
            SigningCode someSigningCode = CreateRandomModifiedSigningCode(randomDateTimeOffset);
            SigningCode storageSigningCode = CreateStorageSigningCode(someSigningCode);
            var operationCanceledException = new OperationCanceledException();

            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            var timeoutSigningCodeException =
                new TimeoutSigningCodeException(
                    message: "Failed signing code timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedSigningCodeDependencyException =
                new SigningCodeDependencyException(
                    message: "Signing code dependency error occurred, contact support.",
                    innerException: timeoutSigningCodeException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectSigningCodeByIdAsync(someSigningCode.Id, randomCancellationToken))
                    .ReturnsAsync(storageSigningCode);

            this.storageBrokerMock.Setup(broker =>
                broker.UpdateSigningCodeAsync(someSigningCode, storageSigningCode, randomCancellationToken))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<SigningCode> modifySigningCodeTask =
                this.signingCodeService.ModifySigningCodeAsync(
                    someSigningCode, randomCancellationToken);

            SigningCodeDependencyException actualSigningCodeDependencyException =
                await Assert.ThrowsAsync<SigningCodeDependencyException>(
                    modifySigningCodeTask.AsTask);

            // then
            actualSigningCodeDependencyException.Should()
                .BeEquivalentTo(expectedSigningCodeDependencyException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectSigningCodeByIdAsync(someSigningCode.Id, randomCancellationToken),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateSigningCodeAsync(someSigningCode, storageSigningCode, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSigningCodeDependencyException))),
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
            SigningCode someSigningCode = CreateRandomModifiedSigningCode(randomDateTimeOffset);
            SigningCode storageSigningCode = CreateStorageSigningCode(someSigningCode);
            var serviceException = new Exception(message: GetRandomString());
            serviceException.Data.Add("ErrorCode", new List<string> { "ServiceException" });

            var failedSigningCodeServiceException =
                new FailedSigningCodeServiceException(
                    message: "Failed signing code service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedSigningCodeServiceException =
                new SigningCodeServiceException(
                    message: "Signing code service error occurred, contact support.",
                    innerException: failedSigningCodeServiceException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectSigningCodeByIdAsync(someSigningCode.Id, randomCancellationToken))
                    .ReturnsAsync(storageSigningCode);

            this.storageBrokerMock.Setup(broker =>
                broker.UpdateSigningCodeAsync(someSigningCode, storageSigningCode, randomCancellationToken))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<SigningCode> modifySigningCodeTask =
                this.signingCodeService.ModifySigningCodeAsync(
                    someSigningCode, randomCancellationToken);

            SigningCodeServiceException actualSigningCodeServiceException =
                await Assert.ThrowsAsync<SigningCodeServiceException>(
                    modifySigningCodeTask.AsTask);

            // then
            actualSigningCodeServiceException.Should()
                .BeEquivalentTo(expectedSigningCodeServiceException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectSigningCodeByIdAsync(someSigningCode.Id, randomCancellationToken),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateSigningCodeAsync(someSigningCode, storageSigningCode, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSigningCodeServiceException))),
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
            SigningCode someSigningCode = CreateRandomModifiedSigningCode(randomDateTimeOffset);
            var operationCanceledException = new OperationCanceledException();
            OperationCanceledException expectedException = operationCanceledException;

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectSigningCodeByIdAsync(someSigningCode.Id, inputCancellationToken))
                    .Callback(cancellationTokenSource.Cancel)
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<SigningCode> modifySigningCodeTask =
                this.signingCodeService.ModifySigningCodeAsync(
                    someSigningCode, inputCancellationToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    modifySigningCodeTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectSigningCodeByIdAsync(someSigningCode.Id, inputCancellationToken),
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
            SigningCode someSigningCode = CreateRandomModifiedSigningCode(randomDateTimeOffset);

            // when
            ValueTask<SigningCode> modifySigningCodeTask =
                this.signingCodeService.ModifySigningCodeAsync(
                    someSigningCode, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                modifySigningCodeTask.AsTask);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
