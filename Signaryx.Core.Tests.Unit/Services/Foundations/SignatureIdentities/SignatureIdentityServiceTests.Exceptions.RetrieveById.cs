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
using Signaryx.Core.Models.Services.Foundations.SignatureIdentities;
using Signaryx.Core.Models.Services.Foundations.SignatureIdentities.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.SignatureIdentities
{
    public partial class SignatureIdentityServiceTests
    {
        [Fact]
        public async Task ShouldThrowCriticalDependencyExceptionOnRetrieveByIdIfDatabaseErrorOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someSignatureIdentityId = Guid.NewGuid();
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

            this.storageBrokerMock.Setup(broker =>
                broker.SelectSignatureIdentityByIdAsync(someSignatureIdentityId, randomCancellationToken))
                    .ThrowsAsync(dbException);

            // when
            ValueTask<SignatureIdentity> retrieveSignatureIdentityByIdTask =
                this.signatureIdentityService.RetrieveSignatureIdentityByIdAsync(
                    someSignatureIdentityId, randomCancellationToken);

            SignatureIdentityDependencyException actualSignatureIdentityDependencyException =
                await Assert.ThrowsAsync<SignatureIdentityDependencyException>(
                    retrieveSignatureIdentityByIdTask.AsTask);

            // then
            actualSignatureIdentityDependencyException.Should()
                .BeEquivalentTo(expectedSignatureIdentityDependencyException);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectSignatureIdentityByIdAsync(someSignatureIdentityId, randomCancellationToken),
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
        public async Task ShouldThrowDependencyExceptionOnRetrieveByIdIfTimeoutOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someSignatureIdentityId = Guid.NewGuid();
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

            this.storageBrokerMock.Setup(broker =>
                broker.SelectSignatureIdentityByIdAsync(someSignatureIdentityId, randomCancellationToken))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<SignatureIdentity> retrieveSignatureIdentityByIdTask =
                this.signatureIdentityService.RetrieveSignatureIdentityByIdAsync(
                    someSignatureIdentityId, randomCancellationToken);

            SignatureIdentityDependencyException actualSignatureIdentityDependencyException =
                await Assert.ThrowsAsync<SignatureIdentityDependencyException>(
                    retrieveSignatureIdentityByIdTask.AsTask);

            // then
            actualSignatureIdentityDependencyException.Should()
                .BeEquivalentTo(expectedSignatureIdentityDependencyException);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectSignatureIdentityByIdAsync(someSignatureIdentityId, randomCancellationToken),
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
        public async Task ShouldThrowServiceExceptionOnRetrieveByIdIfExceptionOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someSignatureIdentityId = Guid.NewGuid();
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

            this.storageBrokerMock.Setup(broker =>
                broker.SelectSignatureIdentityByIdAsync(someSignatureIdentityId, randomCancellationToken))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<SignatureIdentity> retrieveSignatureIdentityByIdTask =
                this.signatureIdentityService.RetrieveSignatureIdentityByIdAsync(
                    someSignatureIdentityId, randomCancellationToken);

            SignatureIdentityServiceException actualSignatureIdentityServiceException =
                await Assert.ThrowsAsync<SignatureIdentityServiceException>(
                    retrieveSignatureIdentityByIdTask.AsTask);

            // then
            actualSignatureIdentityServiceException.Should()
                .BeEquivalentTo(expectedSignatureIdentityServiceException);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectSignatureIdentityByIdAsync(someSignatureIdentityId, randomCancellationToken),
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
        public async Task ShouldRethrowOperationCanceledExceptionOnRetrieveByIdIfCanceledWhileRetrievingAsync()
        {
            // given
            using var cancellationTokenSource = new CancellationTokenSource();
            CancellationToken inputCancellationToken = cancellationTokenSource.Token;
            Guid someSignatureIdentityId = Guid.NewGuid();
            var operationCanceledException = new OperationCanceledException();
            OperationCanceledException expectedException = operationCanceledException;

            this.storageBrokerMock.Setup(broker =>
                broker.SelectSignatureIdentityByIdAsync(someSignatureIdentityId, inputCancellationToken))
                    .Callback(cancellationTokenSource.Cancel)
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<SignatureIdentity> retrieveSignatureIdentityByIdTask =
                this.signatureIdentityService.RetrieveSignatureIdentityByIdAsync(
                    someSignatureIdentityId, inputCancellationToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    retrieveSignatureIdentityByIdTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectSignatureIdentityByIdAsync(someSignatureIdentityId, inputCancellationToken),
                    Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnRetrieveByIdIfAlreadyCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);
            Guid someSignatureIdentityId = Guid.NewGuid();

            // when
            ValueTask<SignatureIdentity> retrieveSignatureIdentityByIdTask =
                this.signatureIdentityService.RetrieveSignatureIdentityByIdAsync(
                    someSignatureIdentityId, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                retrieveSignatureIdentityByIdTask.AsTask);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
