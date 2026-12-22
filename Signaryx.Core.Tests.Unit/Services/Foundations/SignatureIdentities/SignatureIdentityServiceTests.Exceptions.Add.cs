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
using Signaryx.Core.Models.Services.Foundations.SignatureIdentities;
using Signaryx.Core.Models.Services.Foundations.SignatureIdentities.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.SignatureIdentities
{
    public partial class SignatureIdentityServiceTests
    {
        [Fact]
        public async Task ShouldThrowCriticalDependencyExceptionOnAddIfDatabaseErrorOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            SignatureIdentity someSignatureIdentity = CreateRandomSignatureIdentity(randomDateTimeOffset);
            DbException dbException = CreateDbException();
            dbException.Data.Add("ErrorCode", new List<string> { "DbException" });

            var failedStorageSignatureIdentityException =
                new FailedStorageSignatureIdentityException(
                    message: "Failed signature identity storage error occurred, contact support.",
                    innerException: dbException,
                    data: dbException.Data);

            var expectedSignatureIdentityDependencyException =
                new SignatureIdentityDependencyException(
                    message: "Signature identity dependency error occurred, contact support.",
                    innerException: failedStorageSignatureIdentityException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.InsertSignatureIdentityAsync(someSignatureIdentity, randomCancellationToken))
                    .ThrowsAsync(dbException);

            // when
            ValueTask<SignatureIdentity> addSignatureIdentityTask =
                this.signatureIdentityService.AddSignatureIdentityAsync(
                    someSignatureIdentity, randomCancellationToken);

            SignatureIdentityDependencyException actualSignatureIdentityDependencyException =
                await Assert.ThrowsAsync<SignatureIdentityDependencyException>(
                    addSignatureIdentityTask.AsTask);

            // then
            actualSignatureIdentityDependencyException.Should()
                .BeEquivalentTo(expectedSignatureIdentityDependencyException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertSignatureIdentityAsync(someSignatureIdentity, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogCriticalAsync(It.Is(SameExceptionAs(
                    expectedSignatureIdentityDependencyException))),
                        Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyValidationExceptionOnAddIfSignatureIdentityAlreadyExistsAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            SignatureIdentity someSignatureIdentity = CreateRandomSignatureIdentity(randomDateTimeOffset);
            var duplicateKeyException = new DuplicateKeyException(GetRandomString());
            duplicateKeyException.Data.Add("ErrorCode", new List<string> { "DuplicateKeyException" });

            var alreadyExistsSignatureIdentityException =
                new AlreadyExistsSignatureIdentityException(
                    message: "Signature identity with the same id already exists.",
                    innerException: duplicateKeyException,
                    data: duplicateKeyException.Data);

            var expectedSignatureIdentityDependencyValidationException =
                new SignatureIdentityDependencyValidationException(
                    message: "Signature identity dependency validation error occurred, fix the errors and try again.",
                    innerException: alreadyExistsSignatureIdentityException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.InsertSignatureIdentityAsync(someSignatureIdentity, randomCancellationToken))
                    .ThrowsAsync(duplicateKeyException);

            // when
            ValueTask<SignatureIdentity> addSignatureIdentityTask =
                this.signatureIdentityService.AddSignatureIdentityAsync(
                    someSignatureIdentity, randomCancellationToken);

            SignatureIdentityDependencyValidationException actualSignatureIdentityDependencyValidationException =
                await Assert.ThrowsAsync<SignatureIdentityDependencyValidationException>(
                    addSignatureIdentityTask.AsTask);

            // then
            actualSignatureIdentityDependencyValidationException.Should()
                .BeEquivalentTo(expectedSignatureIdentityDependencyValidationException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertSignatureIdentityAsync(someSignatureIdentity, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSignatureIdentityDependencyValidationException))),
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
            SignatureIdentity someSignatureIdentity = CreateRandomSignatureIdentity(randomDateTimeOffset);
            var dbUpdateException = new DbUpdateException();
            dbUpdateException.Data.Add("ErrorCode", new List<string> { "DbUpdateException" });

            var failedStorageSignatureIdentityException =
                new FailedStorageSignatureIdentityException(
                    message: "Failed signature identity storage error occurred, contact support.",
                    innerException: dbUpdateException,
                    data: dbUpdateException.Data);

            var expectedSignatureIdentityDependencyException =
                new SignatureIdentityDependencyException(
                    message: "Signature identity dependency error occurred, contact support.",
                    innerException: failedStorageSignatureIdentityException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.InsertSignatureIdentityAsync(someSignatureIdentity, randomCancellationToken))
                    .ThrowsAsync(dbUpdateException);

            // when
            ValueTask<SignatureIdentity> addSignatureIdentityTask =
                this.signatureIdentityService.AddSignatureIdentityAsync(
                    someSignatureIdentity, randomCancellationToken);

            SignatureIdentityDependencyException actualSignatureIdentityDependencyException =
                await Assert.ThrowsAsync<SignatureIdentityDependencyException>(
                    addSignatureIdentityTask.AsTask);

            // then
            actualSignatureIdentityDependencyException.Should()
                .BeEquivalentTo(expectedSignatureIdentityDependencyException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertSignatureIdentityAsync(someSignatureIdentity, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSignatureIdentityDependencyException))),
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
            SignatureIdentity someSignatureIdentity = CreateRandomSignatureIdentity(randomDateTimeOffset);
            var operationCanceledException = new OperationCanceledException();

            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            var timeoutSignatureIdentityException =
                new TimeoutSignatureIdentityException(
                    message: "Failed signature identity timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedSignatureIdentityDependencyException =
                new SignatureIdentityDependencyException(
                    message: "Signature identity dependency error occurred, contact support.",
                    innerException: timeoutSignatureIdentityException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.InsertSignatureIdentityAsync(someSignatureIdentity, randomCancellationToken))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<SignatureIdentity> addSignatureIdentityTask =
                this.signatureIdentityService.AddSignatureIdentityAsync(
                    someSignatureIdentity, randomCancellationToken);

            SignatureIdentityDependencyException actualSignatureIdentityDependencyException =
                await Assert.ThrowsAsync<SignatureIdentityDependencyException>(
                    addSignatureIdentityTask.AsTask);

            // then
            actualSignatureIdentityDependencyException.Should()
                .BeEquivalentTo(expectedSignatureIdentityDependencyException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertSignatureIdentityAsync(someSignatureIdentity, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSignatureIdentityDependencyException))),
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
            SignatureIdentity someSignatureIdentity = CreateRandomSignatureIdentity(randomDateTimeOffset);
            var serviceException = new Exception(message: GetRandomString());
            serviceException.Data.Add("ErrorCode", new List<string> { "ServiceException" });

            var failedSignatureIdentityServiceException =
                new FailedSignatureIdentityServiceException(
                    message: "Failed signature identity service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedSignatureIdentityServiceException =
                new SignatureIdentityServiceException(
                    message: "Signature identity service error occurred, contact support.",
                    innerException: failedSignatureIdentityServiceException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.InsertSignatureIdentityAsync(someSignatureIdentity, randomCancellationToken))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<SignatureIdentity> addSignatureIdentityTask =
                this.signatureIdentityService.AddSignatureIdentityAsync(
                    someSignatureIdentity, randomCancellationToken);

            SignatureIdentityServiceException actualSignatureIdentityServiceException =
                await Assert.ThrowsAsync<SignatureIdentityServiceException>(
                    addSignatureIdentityTask.AsTask);

            // then
            actualSignatureIdentityServiceException.Should()
                .BeEquivalentTo(expectedSignatureIdentityServiceException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertSignatureIdentityAsync(someSignatureIdentity, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSignatureIdentityServiceException))),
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
            SignatureIdentity someSignatureIdentity = CreateRandomSignatureIdentity(randomDateTimeOffset);
            var operationCanceledException = new OperationCanceledException();
            OperationCanceledException expectedException = operationCanceledException;

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.InsertSignatureIdentityAsync(someSignatureIdentity, inputCancellationToken))
                    .Callback(cancellationTokenSource.Cancel)
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<SignatureIdentity> addSignatureIdentityTask =
                this.signatureIdentityService.AddSignatureIdentityAsync(
                    someSignatureIdentity, inputCancellationToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    addSignatureIdentityTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertSignatureIdentityAsync(someSignatureIdentity, inputCancellationToken),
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
            SignatureIdentity someSignatureIdentity = CreateRandomSignatureIdentity(randomDateTimeOffset);

            // when
            ValueTask<SignatureIdentity> addSignatureIdentityTask =
                this.signatureIdentityService.AddSignatureIdentityAsync(
                    someSignatureIdentity, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                addSignatureIdentityTask.AsTask);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
