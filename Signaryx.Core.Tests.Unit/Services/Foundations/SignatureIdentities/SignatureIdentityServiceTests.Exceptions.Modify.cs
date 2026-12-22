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
using Force.DeepCloner;
using Microsoft.EntityFrameworkCore;
using Signaryx.Core.Models.Services.Foundations.SignatureIdentities;
using Signaryx.Core.Models.Services.Foundations.SignatureIdentities.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.SignatureIdentities
{
    public partial class SignatureIdentityServiceTests
    {
        [Fact]
        public async Task ShouldThrowCriticalDependencyExceptionOnModifyIfDatabaseErrorOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();

            SignatureIdentity someSignatureIdentity =
                CreateRandomRevokedSignatureIdentity(randomDateTimeOffset);

            SignatureIdentity storageSignatureIdentity = someSignatureIdentity.DeepClone();
            storageSignatureIdentity.RevokedDate = null;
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
                broker.SelectSignatureIdentityByIdAsync(someSignatureIdentity.Id, randomCancellationToken))
                    .ReturnsAsync(storageSignatureIdentity);

            this.storageBrokerMock.Setup(broker =>
                broker.UpdateSignatureIdentityAsync(someSignatureIdentity, randomCancellationToken))
                    .ThrowsAsync(dbException);

            // when
            ValueTask<SignatureIdentity> modifySignatureIdentityTask =
                this.signatureIdentityService.ModifySignatureIdentityAsync(
                    someSignatureIdentity, randomCancellationToken);

            SignatureIdentityDependencyException actualSignatureIdentityDependencyException =
                await Assert.ThrowsAsync<SignatureIdentityDependencyException>(
                    modifySignatureIdentityTask.AsTask);

            // then
            actualSignatureIdentityDependencyException.Should()
                .BeEquivalentTo(expectedSignatureIdentityDependencyException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectSignatureIdentityByIdAsync(someSignatureIdentity.Id, randomCancellationToken),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateSignatureIdentityAsync(someSignatureIdentity, randomCancellationToken),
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
        public async Task ShouldThrowDependencyExceptionOnModifyIfDatabaseUpdateErrorOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();

            SignatureIdentity someSignatureIdentity =
                CreateRandomRevokedSignatureIdentity(randomDateTimeOffset);

            SignatureIdentity storageSignatureIdentity = someSignatureIdentity.DeepClone();
            storageSignatureIdentity.RevokedDate = null;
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
                broker.SelectSignatureIdentityByIdAsync(someSignatureIdentity.Id, randomCancellationToken))
                    .ReturnsAsync(storageSignatureIdentity);

            this.storageBrokerMock.Setup(broker =>
                broker.UpdateSignatureIdentityAsync(someSignatureIdentity, randomCancellationToken))
                    .ThrowsAsync(dbUpdateException);

            // when
            ValueTask<SignatureIdentity> modifySignatureIdentityTask =
                this.signatureIdentityService.ModifySignatureIdentityAsync(
                    someSignatureIdentity, randomCancellationToken);

            SignatureIdentityDependencyException actualSignatureIdentityDependencyException =
                await Assert.ThrowsAsync<SignatureIdentityDependencyException>(
                    modifySignatureIdentityTask.AsTask);

            // then
            actualSignatureIdentityDependencyException.Should()
                .BeEquivalentTo(expectedSignatureIdentityDependencyException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectSignatureIdentityByIdAsync(someSignatureIdentity.Id, randomCancellationToken),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateSignatureIdentityAsync(someSignatureIdentity, randomCancellationToken),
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
        public async Task ShouldThrowDependencyExceptionOnModifyIfTimeoutOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();

            SignatureIdentity someSignatureIdentity =
                CreateRandomRevokedSignatureIdentity(randomDateTimeOffset);

            SignatureIdentity storageSignatureIdentity = someSignatureIdentity.DeepClone();
            storageSignatureIdentity.RevokedDate = null;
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
                broker.SelectSignatureIdentityByIdAsync(someSignatureIdentity.Id, randomCancellationToken))
                    .ReturnsAsync(storageSignatureIdentity);

            this.storageBrokerMock.Setup(broker =>
                broker.UpdateSignatureIdentityAsync(someSignatureIdentity, randomCancellationToken))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<SignatureIdentity> modifySignatureIdentityTask =
                this.signatureIdentityService.ModifySignatureIdentityAsync(
                    someSignatureIdentity, randomCancellationToken);

            SignatureIdentityDependencyException actualSignatureIdentityDependencyException =
                await Assert.ThrowsAsync<SignatureIdentityDependencyException>(
                    modifySignatureIdentityTask.AsTask);

            // then
            actualSignatureIdentityDependencyException.Should()
                .BeEquivalentTo(expectedSignatureIdentityDependencyException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectSignatureIdentityByIdAsync(someSignatureIdentity.Id, randomCancellationToken),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateSignatureIdentityAsync(someSignatureIdentity, randomCancellationToken),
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
        public async Task ShouldThrowServiceExceptionOnModifyIfExceptionOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();

            SignatureIdentity someSignatureIdentity =
                CreateRandomRevokedSignatureIdentity(randomDateTimeOffset);

            SignatureIdentity storageSignatureIdentity = someSignatureIdentity.DeepClone();
            storageSignatureIdentity.RevokedDate = null;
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
                broker.SelectSignatureIdentityByIdAsync(someSignatureIdentity.Id, randomCancellationToken))
                    .ReturnsAsync(storageSignatureIdentity);

            this.storageBrokerMock.Setup(broker =>
                broker.UpdateSignatureIdentityAsync(someSignatureIdentity, randomCancellationToken))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<SignatureIdentity> modifySignatureIdentityTask =
                this.signatureIdentityService.ModifySignatureIdentityAsync(
                    someSignatureIdentity, randomCancellationToken);

            SignatureIdentityServiceException actualSignatureIdentityServiceException =
                await Assert.ThrowsAsync<SignatureIdentityServiceException>(
                    modifySignatureIdentityTask.AsTask);

            // then
            actualSignatureIdentityServiceException.Should()
                .BeEquivalentTo(expectedSignatureIdentityServiceException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectSignatureIdentityByIdAsync(someSignatureIdentity.Id, randomCancellationToken),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateSignatureIdentityAsync(someSignatureIdentity, randomCancellationToken),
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
        public async Task ShouldRethrowOperationCanceledExceptionOnModifyIfCanceledWhileModifyingAsync()
        {
            // given
            using var cancellationTokenSource = new CancellationTokenSource();
            CancellationToken inputCancellationToken = cancellationTokenSource.Token;
            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();

            SignatureIdentity someSignatureIdentity =
                CreateRandomRevokedSignatureIdentity(randomDateTimeOffset);
            var operationCanceledException = new OperationCanceledException();
            OperationCanceledException expectedException = operationCanceledException;

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectSignatureIdentityByIdAsync(someSignatureIdentity.Id, inputCancellationToken))
                    .Callback(cancellationTokenSource.Cancel)
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<SignatureIdentity> modifySignatureIdentityTask =
                this.signatureIdentityService.ModifySignatureIdentityAsync(
                    someSignatureIdentity, inputCancellationToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    modifySignatureIdentityTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectSignatureIdentityByIdAsync(someSignatureIdentity.Id, inputCancellationToken),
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

            SignatureIdentity someSignatureIdentity =
                CreateRandomRevokedSignatureIdentity(randomDateTimeOffset);

            // when
            ValueTask<SignatureIdentity> modifySignatureIdentityTask =
                this.signatureIdentityService.ModifySignatureIdentityAsync(
                    someSignatureIdentity, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                modifySignatureIdentityTask.AsTask);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
