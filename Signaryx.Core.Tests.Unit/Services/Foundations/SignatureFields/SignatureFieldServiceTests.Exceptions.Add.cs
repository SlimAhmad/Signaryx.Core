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
using Signaryx.Core.Models.Services.Foundations.SignatureFields;
using Signaryx.Core.Models.Services.Foundations.SignatureFields.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.SignatureFields
{
    public partial class SignatureFieldServiceTests
    {
        [Fact]
        public async Task ShouldThrowCriticalDependencyExceptionOnAddIfDatabaseErrorOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            SignatureField someSignatureField = CreateRandomSignatureField(randomDateTimeOffset);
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
                broker.InsertSignatureFieldAsync(someSignatureField, randomCancellationToken))
                    .ThrowsAsync(dbException);

            // when
            ValueTask<SignatureField> addSignatureFieldTask =
                this.signatureFieldService.AddSignatureFieldAsync(
                    someSignatureField, randomCancellationToken);

            SignatureFieldDependencyException actualSignatureFieldDependencyException =
                await Assert.ThrowsAsync<SignatureFieldDependencyException>(
                    addSignatureFieldTask.AsTask);

            // then
            actualSignatureFieldDependencyException.Should()
                .BeEquivalentTo(expectedSignatureFieldDependencyException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertSignatureFieldAsync(someSignatureField, randomCancellationToken),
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
        public async Task ShouldThrowDependencyValidationExceptionOnAddIfSignatureFieldAlreadyExistsAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            SignatureField someSignatureField = CreateRandomSignatureField(randomDateTimeOffset);
            var duplicateKeyException = new DuplicateKeyException(GetRandomString());
            duplicateKeyException.Data.Add("ErrorCode", new List<string> { "DuplicateKeyException" });

            var alreadyExistsSignatureFieldException =
                new AlreadyExistsSignatureFieldException(
                    message: "Signature field with the same id already exists.",
                    innerException: duplicateKeyException,
                    data: duplicateKeyException.Data);

            var expectedSignatureFieldDependencyValidationException =
                new SignatureFieldDependencyValidationException(
                    message: "Signature field dependency validation error occurred, fix the errors and try again.",
                    innerException: alreadyExistsSignatureFieldException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.InsertSignatureFieldAsync(someSignatureField, randomCancellationToken))
                    .ThrowsAsync(duplicateKeyException);

            // when
            ValueTask<SignatureField> addSignatureFieldTask =
                this.signatureFieldService.AddSignatureFieldAsync(
                    someSignatureField, randomCancellationToken);

            SignatureFieldDependencyValidationException actualSignatureFieldDependencyValidationException =
                await Assert.ThrowsAsync<SignatureFieldDependencyValidationException>(
                    addSignatureFieldTask.AsTask);

            // then
            actualSignatureFieldDependencyValidationException.Should()
                .BeEquivalentTo(expectedSignatureFieldDependencyValidationException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertSignatureFieldAsync(someSignatureField, randomCancellationToken),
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
        public async Task ShouldThrowDependencyExceptionOnAddIfDatabaseUpdateErrorOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            SignatureField someSignatureField = CreateRandomSignatureField(randomDateTimeOffset);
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
                broker.InsertSignatureFieldAsync(someSignatureField, randomCancellationToken))
                    .ThrowsAsync(dbUpdateException);

            // when
            ValueTask<SignatureField> addSignatureFieldTask =
                this.signatureFieldService.AddSignatureFieldAsync(
                    someSignatureField, randomCancellationToken);

            SignatureFieldDependencyException actualSignatureFieldDependencyException =
                await Assert.ThrowsAsync<SignatureFieldDependencyException>(
                    addSignatureFieldTask.AsTask);

            // then
            actualSignatureFieldDependencyException.Should()
                .BeEquivalentTo(expectedSignatureFieldDependencyException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertSignatureFieldAsync(someSignatureField, randomCancellationToken),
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
        public async Task ShouldThrowDependencyExceptionOnAddIfTimeoutOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            SignatureField someSignatureField = CreateRandomSignatureField(randomDateTimeOffset);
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
                broker.InsertSignatureFieldAsync(someSignatureField, randomCancellationToken))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<SignatureField> addSignatureFieldTask =
                this.signatureFieldService.AddSignatureFieldAsync(
                    someSignatureField, randomCancellationToken);

            SignatureFieldDependencyException actualSignatureFieldDependencyException =
                await Assert.ThrowsAsync<SignatureFieldDependencyException>(
                    addSignatureFieldTask.AsTask);

            // then
            actualSignatureFieldDependencyException.Should()
                .BeEquivalentTo(expectedSignatureFieldDependencyException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertSignatureFieldAsync(someSignatureField, randomCancellationToken),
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
        public async Task ShouldThrowServiceExceptionOnAddIfExceptionOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            SignatureField someSignatureField = CreateRandomSignatureField(randomDateTimeOffset);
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
                broker.InsertSignatureFieldAsync(someSignatureField, randomCancellationToken))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<SignatureField> addSignatureFieldTask =
                this.signatureFieldService.AddSignatureFieldAsync(
                    someSignatureField, randomCancellationToken);

            SignatureFieldServiceException actualSignatureFieldServiceException =
                await Assert.ThrowsAsync<SignatureFieldServiceException>(
                    addSignatureFieldTask.AsTask);

            // then
            actualSignatureFieldServiceException.Should()
                .BeEquivalentTo(expectedSignatureFieldServiceException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertSignatureFieldAsync(someSignatureField, randomCancellationToken),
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
        public async Task ShouldRethrowOperationCanceledExceptionOnAddIfCanceledWhileAddingAsync()
        {
            // given
            using var cancellationTokenSource = new CancellationTokenSource();
            CancellationToken inputCancellationToken = cancellationTokenSource.Token;
            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            SignatureField someSignatureField = CreateRandomSignatureField(randomDateTimeOffset);
            var operationCanceledException = new OperationCanceledException();
            OperationCanceledException expectedException = operationCanceledException;

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.InsertSignatureFieldAsync(someSignatureField, inputCancellationToken))
                    .Callback(cancellationTokenSource.Cancel)
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<SignatureField> addSignatureFieldTask =
                this.signatureFieldService.AddSignatureFieldAsync(
                    someSignatureField, inputCancellationToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    addSignatureFieldTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertSignatureFieldAsync(someSignatureField, inputCancellationToken),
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
            SignatureField someSignatureField = CreateRandomSignatureField(randomDateTimeOffset);

            // when
            ValueTask<SignatureField> addSignatureFieldTask =
                this.signatureFieldService.AddSignatureFieldAsync(
                    someSignatureField, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                addSignatureFieldTask.AsTask);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
