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
using Signaryx.Core.Models.Services.Foundations.SignatureFields;
using Signaryx.Core.Models.Services.Foundations.SignatureFields.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.SignatureFields
{
    public partial class SignatureFieldServiceTests
    {
        [Fact]
        public async Task ShouldThrowCriticalDependencyExceptionOnRetrieveBySessionIdIfDatabaseErrorOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someSigningSessionId = Guid.NewGuid();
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

            this.storageBrokerMock.Setup(broker =>
                broker.SelectSignatureFieldsBySigningSessionIdAsync(someSigningSessionId, randomCancellationToken))
                    .ThrowsAsync(dbException);

            // when
            ValueTask<List<SignatureField>> retrieveSignatureFieldsBySigningSessionIdTask =
                this.signatureFieldService.RetrieveSignatureFieldsBySigningSessionIdAsync(
                    someSigningSessionId, randomCancellationToken);

            SignatureFieldDependencyException actualSignatureFieldDependencyException =
                await Assert.ThrowsAsync<SignatureFieldDependencyException>(
                    retrieveSignatureFieldsBySigningSessionIdTask.AsTask);

            // then
            actualSignatureFieldDependencyException.Should()
                .BeEquivalentTo(expectedSignatureFieldDependencyException);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectSignatureFieldsBySigningSessionIdAsync(someSigningSessionId, randomCancellationToken),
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
        public async Task ShouldThrowDependencyExceptionOnRetrieveBySessionIdIfTimeoutOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someSigningSessionId = Guid.NewGuid();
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

            this.storageBrokerMock.Setup(broker =>
                broker.SelectSignatureFieldsBySigningSessionIdAsync(someSigningSessionId, randomCancellationToken))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<List<SignatureField>> retrieveSignatureFieldsBySigningSessionIdTask =
                this.signatureFieldService.RetrieveSignatureFieldsBySigningSessionIdAsync(
                    someSigningSessionId, randomCancellationToken);

            SignatureFieldDependencyException actualSignatureFieldDependencyException =
                await Assert.ThrowsAsync<SignatureFieldDependencyException>(
                    retrieveSignatureFieldsBySigningSessionIdTask.AsTask);

            // then
            actualSignatureFieldDependencyException.Should()
                .BeEquivalentTo(expectedSignatureFieldDependencyException);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectSignatureFieldsBySigningSessionIdAsync(someSigningSessionId, randomCancellationToken),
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
        public async Task ShouldThrowServiceExceptionOnRetrieveBySessionIdIfExceptionOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someSigningSessionId = Guid.NewGuid();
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

            this.storageBrokerMock.Setup(broker =>
                broker.SelectSignatureFieldsBySigningSessionIdAsync(someSigningSessionId, randomCancellationToken))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<List<SignatureField>> retrieveSignatureFieldsBySigningSessionIdTask =
                this.signatureFieldService.RetrieveSignatureFieldsBySigningSessionIdAsync(
                    someSigningSessionId, randomCancellationToken);

            SignatureFieldServiceException actualSignatureFieldServiceException =
                await Assert.ThrowsAsync<SignatureFieldServiceException>(
                    retrieveSignatureFieldsBySigningSessionIdTask.AsTask);

            // then
            actualSignatureFieldServiceException.Should()
                .BeEquivalentTo(expectedSignatureFieldServiceException);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectSignatureFieldsBySigningSessionIdAsync(someSigningSessionId, randomCancellationToken),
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
        public async Task ShouldRethrowOperationCanceledExceptionOnRetrieveBySessionIdIfCanceledWhileRetrievingAsync()
        {
            // given
            using var cancellationTokenSource = new CancellationTokenSource();
            CancellationToken inputCancellationToken = cancellationTokenSource.Token;
            Guid someSigningSessionId = Guid.NewGuid();
            var operationCanceledException = new OperationCanceledException();
            OperationCanceledException expectedException = operationCanceledException;

            this.storageBrokerMock.Setup(broker =>
                broker.SelectSignatureFieldsBySigningSessionIdAsync(someSigningSessionId, inputCancellationToken))
                    .Callback(cancellationTokenSource.Cancel)
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<List<SignatureField>> retrieveSignatureFieldsBySigningSessionIdTask =
                this.signatureFieldService.RetrieveSignatureFieldsBySigningSessionIdAsync(
                    someSigningSessionId, inputCancellationToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    retrieveSignatureFieldsBySigningSessionIdTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectSignatureFieldsBySigningSessionIdAsync(someSigningSessionId, inputCancellationToken),
                    Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnRetrieveBySessionIdIfAlreadyCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);
            Guid someSigningSessionId = Guid.NewGuid();

            // when
            ValueTask<List<SignatureField>> retrieveSignatureFieldsBySigningSessionIdTask =
                this.signatureFieldService.RetrieveSignatureFieldsBySigningSessionIdAsync(
                    someSigningSessionId, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                retrieveSignatureFieldsBySigningSessionIdTask.AsTask);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
