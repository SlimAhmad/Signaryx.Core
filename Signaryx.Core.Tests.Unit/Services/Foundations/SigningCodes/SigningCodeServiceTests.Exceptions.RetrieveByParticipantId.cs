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
using Signaryx.Core.Models.Services.Foundations.SigningCodes;
using Signaryx.Core.Models.Services.Foundations.SigningCodes.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.SigningCodes
{
    public partial class SigningCodeServiceTests
    {
        [Fact]
        public async Task
            ShouldThrowCriticalDependencyExceptionOnRetrieveByParticipantIdIfDatabaseErrorOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someParticipantId = Guid.NewGuid();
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

            this.storageBrokerMock.Setup(broker =>
                broker.SelectSigningCodesByParticipantIdAsync(someParticipantId, randomCancellationToken))
                    .ThrowsAsync(dbException);

            // when
            ValueTask<List<SigningCode>> retrieveSigningCodesByParticipantIdTask =
                this.signingCodeService.RetrieveSigningCodesByParticipantIdAsync(
                    someParticipantId, randomCancellationToken);

            SigningCodeDependencyException actualSigningCodeDependencyException =
                await Assert.ThrowsAsync<SigningCodeDependencyException>(
                    retrieveSigningCodesByParticipantIdTask.AsTask);

            // then
            actualSigningCodeDependencyException.Should()
                .BeEquivalentTo(expectedSigningCodeDependencyException);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectSigningCodesByParticipantIdAsync(someParticipantId, randomCancellationToken),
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
        public async Task ShouldThrowDependencyExceptionOnRetrieveByParticipantIdIfTimeoutOccursAndLogItAsync()

        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someParticipantId = Guid.NewGuid();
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

            this.storageBrokerMock.Setup(broker =>
                broker.SelectSigningCodesByParticipantIdAsync(someParticipantId, randomCancellationToken))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<List<SigningCode>> retrieveSigningCodesByParticipantIdTask =
                this.signingCodeService.RetrieveSigningCodesByParticipantIdAsync(
                    someParticipantId, randomCancellationToken);

            SigningCodeDependencyException actualSigningCodeDependencyException =
                await Assert.ThrowsAsync<SigningCodeDependencyException>(
                    retrieveSigningCodesByParticipantIdTask.AsTask);

            // then
            actualSigningCodeDependencyException.Should()
                .BeEquivalentTo(expectedSigningCodeDependencyException);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectSigningCodesByParticipantIdAsync(someParticipantId, randomCancellationToken),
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
        public async Task ShouldThrowServiceExceptionOnRetrieveByParticipantIdIfExceptionOccursAndLogItAsync()

        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someParticipantId = Guid.NewGuid();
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

            this.storageBrokerMock.Setup(broker =>
                broker.SelectSigningCodesByParticipantIdAsync(someParticipantId, randomCancellationToken))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<List<SigningCode>> retrieveSigningCodesByParticipantIdTask =
                this.signingCodeService.RetrieveSigningCodesByParticipantIdAsync(
                    someParticipantId, randomCancellationToken);

            SigningCodeServiceException actualSigningCodeServiceException =
                await Assert.ThrowsAsync<SigningCodeServiceException>(
                    retrieveSigningCodesByParticipantIdTask.AsTask);

            // then
            actualSigningCodeServiceException.Should()
                .BeEquivalentTo(expectedSigningCodeServiceException);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectSigningCodesByParticipantIdAsync(someParticipantId, randomCancellationToken),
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
        public async Task
            ShouldRethrowOperationCanceledExceptionOnRetrieveByParticipantIdIfCanceledWhileRetrievingAsync()
        {
            // given
            using var cancellationTokenSource = new CancellationTokenSource();
            CancellationToken inputCancellationToken = cancellationTokenSource.Token;
            Guid someParticipantId = Guid.NewGuid();
            var operationCanceledException = new OperationCanceledException();
            OperationCanceledException expectedException = operationCanceledException;

            this.storageBrokerMock.Setup(broker =>
                broker.SelectSigningCodesByParticipantIdAsync(someParticipantId, inputCancellationToken))
                    .Callback(cancellationTokenSource.Cancel)
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<List<SigningCode>> retrieveSigningCodesByParticipantIdTask =
                this.signingCodeService.RetrieveSigningCodesByParticipantIdAsync(
                    someParticipantId, inputCancellationToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    retrieveSigningCodesByParticipantIdTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectSigningCodesByParticipantIdAsync(someParticipantId, inputCancellationToken),
                    Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnRetrieveByParticipantIdIfAlreadyCanceledAsync()

        {
            // given
            var canceledToken = new CancellationToken(canceled: true);
            Guid someParticipantId = Guid.NewGuid();

            // when
            ValueTask<List<SigningCode>> retrieveSigningCodesByParticipantIdTask =
                this.signingCodeService.RetrieveSigningCodesByParticipantIdAsync(
                    someParticipantId, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                retrieveSigningCodesByParticipantIdTask.AsTask);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
