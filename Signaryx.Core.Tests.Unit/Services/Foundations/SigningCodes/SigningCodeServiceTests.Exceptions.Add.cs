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
using Signaryx.Core.Models.Services.Foundations.SigningCodes;
using Signaryx.Core.Models.Services.Foundations.SigningCodes.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.SigningCodes
{
    public partial class SigningCodeServiceTests
    {
        [Fact]
        public async Task ShouldThrowCriticalDependencyExceptionOnAddIfDatabaseErrorOccursAndLogItAsync()

        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            SigningCode someSigningCode = CreateRandomSigningCode(randomDateTimeOffset);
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
                broker.InsertSigningCodeAsync(someSigningCode, randomCancellationToken))
                    .ThrowsAsync(dbException);

            // when
            ValueTask<SigningCode> addSigningCodeTask =
                this.signingCodeService.AddSigningCodeAsync(
                    someSigningCode, randomCancellationToken);

            SigningCodeDependencyException actualSigningCodeDependencyException =
                await Assert.ThrowsAsync<SigningCodeDependencyException>(
                    addSigningCodeTask.AsTask);

            // then
            actualSigningCodeDependencyException.Should()
                .BeEquivalentTo(expectedSigningCodeDependencyException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertSigningCodeAsync(someSigningCode, randomCancellationToken),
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
        public async Task ShouldThrowDependencyValidationExceptionOnAddIfSigningCodeAlreadyExistsAndLogItAsync()

        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            SigningCode someSigningCode = CreateRandomSigningCode(randomDateTimeOffset);
            var duplicateKeyException = new DuplicateKeyException(GetRandomString());
            duplicateKeyException.Data.Add("ErrorCode", new List<string> { "DuplicateKeyException" });

            var alreadyExistsSigningCodeException =
                new AlreadyExistsSigningCodeException(
                    message: "Signing code with the same id already exists.",
                    innerException: duplicateKeyException,
                    data: duplicateKeyException.Data);

            var expectedSigningCodeDependencyValidationException =
                new SigningCodeDependencyValidationException(
                    message: "Signing code dependency validation error occurred, fix the errors and try again.",
                    innerException: alreadyExistsSigningCodeException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.InsertSigningCodeAsync(someSigningCode, randomCancellationToken))
                    .ThrowsAsync(duplicateKeyException);

            // when
            ValueTask<SigningCode> addSigningCodeTask =
                this.signingCodeService.AddSigningCodeAsync(
                    someSigningCode, randomCancellationToken);

            SigningCodeDependencyValidationException actualSigningCodeDependencyValidationException =
                await Assert.ThrowsAsync<SigningCodeDependencyValidationException>(
                    addSigningCodeTask.AsTask);

            // then
            actualSigningCodeDependencyValidationException.Should()
                .BeEquivalentTo(expectedSigningCodeDependencyValidationException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertSigningCodeAsync(someSigningCode, randomCancellationToken),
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
        public async Task ShouldThrowDependencyValidationExceptionOnAddIfSendNumberAlreadyExistsAndLogItAsync()

        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            SigningCode someSigningCode = CreateRandomSigningCode(randomDateTimeOffset);

            var duplicateKeyWithUniqueIndexException =
                new DuplicateKeyWithUniqueIndexException(GetRandomString());

            duplicateKeyWithUniqueIndexException.Data.Add(
                "ErrorCode", new List<string> { "DuplicateKeyWithUniqueIndexException" });

            var alreadyExistsSigningCodeException =
                new AlreadyExistsSigningCodeException(
                    message: "Another signing code was sent at the same moment.",
                    innerException: duplicateKeyWithUniqueIndexException,
                    data: duplicateKeyWithUniqueIndexException.Data);

            var expectedSigningCodeDependencyValidationException =
                new SigningCodeDependencyValidationException(
                    message: "Signing code dependency validation error occurred, fix the errors and try again.",
                    innerException: alreadyExistsSigningCodeException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.InsertSigningCodeAsync(someSigningCode, randomCancellationToken))
                    .ThrowsAsync(duplicateKeyWithUniqueIndexException);

            // when
            ValueTask<SigningCode> addSigningCodeTask =
                this.signingCodeService.AddSigningCodeAsync(
                    someSigningCode, randomCancellationToken);

            SigningCodeDependencyValidationException actualSigningCodeDependencyValidationException =
                await Assert.ThrowsAsync<SigningCodeDependencyValidationException>(
                    addSigningCodeTask.AsTask);

            // then
            actualSigningCodeDependencyValidationException.Should()
                .BeEquivalentTo(expectedSigningCodeDependencyValidationException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertSigningCodeAsync(someSigningCode, randomCancellationToken),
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
        public async Task ShouldThrowDependencyExceptionOnAddIfDatabaseUpdateErrorOccursAndLogItAsync()

        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            SigningCode someSigningCode = CreateRandomSigningCode(randomDateTimeOffset);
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
                broker.InsertSigningCodeAsync(someSigningCode, randomCancellationToken))
                    .ThrowsAsync(dbUpdateException);

            // when
            ValueTask<SigningCode> addSigningCodeTask =
                this.signingCodeService.AddSigningCodeAsync(
                    someSigningCode, randomCancellationToken);

            SigningCodeDependencyException actualSigningCodeDependencyException =
                await Assert.ThrowsAsync<SigningCodeDependencyException>(
                    addSigningCodeTask.AsTask);

            // then
            actualSigningCodeDependencyException.Should()
                .BeEquivalentTo(expectedSigningCodeDependencyException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertSigningCodeAsync(someSigningCode, randomCancellationToken),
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
        public async Task ShouldThrowDependencyExceptionOnAddIfTimeoutOccursAndLogItAsync()

        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            SigningCode someSigningCode = CreateRandomSigningCode(randomDateTimeOffset);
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
                broker.InsertSigningCodeAsync(someSigningCode, randomCancellationToken))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<SigningCode> addSigningCodeTask =
                this.signingCodeService.AddSigningCodeAsync(
                    someSigningCode, randomCancellationToken);

            SigningCodeDependencyException actualSigningCodeDependencyException =
                await Assert.ThrowsAsync<SigningCodeDependencyException>(
                    addSigningCodeTask.AsTask);

            // then
            actualSigningCodeDependencyException.Should()
                .BeEquivalentTo(expectedSigningCodeDependencyException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertSigningCodeAsync(someSigningCode, randomCancellationToken),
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
        public async Task ShouldThrowServiceExceptionOnAddIfExceptionOccursAndLogItAsync()

        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            SigningCode someSigningCode = CreateRandomSigningCode(randomDateTimeOffset);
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
                broker.InsertSigningCodeAsync(someSigningCode, randomCancellationToken))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<SigningCode> addSigningCodeTask =
                this.signingCodeService.AddSigningCodeAsync(
                    someSigningCode, randomCancellationToken);

            SigningCodeServiceException actualSigningCodeServiceException =
                await Assert.ThrowsAsync<SigningCodeServiceException>(
                    addSigningCodeTask.AsTask);

            // then
            actualSigningCodeServiceException.Should()
                .BeEquivalentTo(expectedSigningCodeServiceException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertSigningCodeAsync(someSigningCode, randomCancellationToken),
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
        public async Task ShouldRethrowOperationCanceledExceptionOnAddIfCanceledWhileAddingAsync()

        {
            // given
            using var cancellationTokenSource = new CancellationTokenSource();
            CancellationToken inputCancellationToken = cancellationTokenSource.Token;
            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            SigningCode someSigningCode = CreateRandomSigningCode(randomDateTimeOffset);
            var operationCanceledException = new OperationCanceledException();
            OperationCanceledException expectedException = operationCanceledException;

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.InsertSigningCodeAsync(someSigningCode, inputCancellationToken))
                    .Callback(cancellationTokenSource.Cancel)
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<SigningCode> addSigningCodeTask =
                this.signingCodeService.AddSigningCodeAsync(
                    someSigningCode, inputCancellationToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    addSigningCodeTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertSigningCodeAsync(someSigningCode, inputCancellationToken),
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
            SigningCode someSigningCode = CreateRandomSigningCode(randomDateTimeOffset);

            // when
            ValueTask<SigningCode> addSigningCodeTask =
                this.signingCodeService.AddSigningCodeAsync(
                    someSigningCode, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                addSigningCodeTask.AsTask);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
