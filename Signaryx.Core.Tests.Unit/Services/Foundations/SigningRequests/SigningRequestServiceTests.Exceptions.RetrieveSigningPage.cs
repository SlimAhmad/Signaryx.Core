// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Abstractions.SigningProviders.Exceptions;
using Signaryx.Core.Models.Services.Foundations.SigningRequests.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.SigningRequests
{
    public partial class SigningRequestServiceTests
    {
        [Fact]
        public async Task
            ShouldThrowDependencyValidationExceptionOnRetrieveSigningPageIfProviderValidationErrorOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someTenantId = Guid.NewGuid();
            string someReference = GetRandomString();
            Guid someParticipantId = Guid.NewGuid();
            var signingProviderValidationException =
                new SigningProviderValidationException(message: GetRandomString());

            signingProviderValidationException.Data.Add(
                key: "ErrorCode",
                value: new List<string> { "SigningProviderValidationException" });

            var refusedSigningRequestException =
                new RefusedSigningRequestException(
                    message: "Signing request was refused, fix the errors and try again.",
                    innerException: signingProviderValidationException,
                    data: signingProviderValidationException.Data);

            var expectedException =
                new SigningRequestDependencyValidationException(
                    message: "Signing request dependency validation error occurred, fix the errors and try again.",
                    innerException: refusedSigningRequestException);

            this.signingProviderBrokerMock.Setup(broker =>
                broker.RetrieveSigningPageAsync(
                    someTenantId, someReference, someParticipantId, randomCancellationToken))
                    .ThrowsAsync(signingProviderValidationException);

            // when
            ValueTask<Uri> retrieveSigningPageTask =
                this.signingRequestService.RetrieveSigningPageAsync(
                    someTenantId, someReference, someParticipantId, randomCancellationToken);

            SigningRequestDependencyValidationException actualException =
                await Assert.ThrowsAsync<SigningRequestDependencyValidationException>(
                    retrieveSigningPageTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingProviderBrokerMock.Verify(broker =>
                broker.RetrieveSigningPageAsync(
                    someTenantId, someReference, someParticipantId, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task
            ShouldThrowDependencyExceptionOnRetrieveSigningPageIfProviderDependencyErrorOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someTenantId = Guid.NewGuid();
            string someReference = GetRandomString();
            Guid someParticipantId = Guid.NewGuid();
            var signingProviderDependencyException =
                new SigningProviderDependencyException(message: GetRandomString());

            signingProviderDependencyException.Data.Add(
                key: "ErrorCode",
                value: new List<string> { "SigningProviderDependencyException" });

            var failedSigningProviderException =
                new FailedSigningProviderException(
                    message: "Failed signing provider error occurred, contact support.",
                    innerException: signingProviderDependencyException,
                    data: signingProviderDependencyException.Data);

            var expectedException =
                new SigningRequestDependencyException(
                    message: "Signing request dependency error occurred, contact support.",
                    innerException: failedSigningProviderException);

            this.signingProviderBrokerMock.Setup(broker =>
                broker.RetrieveSigningPageAsync(
                    someTenantId, someReference, someParticipantId, randomCancellationToken))
                    .ThrowsAsync(signingProviderDependencyException);

            // when
            ValueTask<Uri> retrieveSigningPageTask =
                this.signingRequestService.RetrieveSigningPageAsync(
                    someTenantId, someReference, someParticipantId, randomCancellationToken);

            SigningRequestDependencyException actualException =
                await Assert.ThrowsAsync<SigningRequestDependencyException>(
                    retrieveSigningPageTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingProviderBrokerMock.Verify(broker =>
                broker.RetrieveSigningPageAsync(
                    someTenantId, someReference, someParticipantId, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnRetrieveSigningPageIfTimeoutOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someTenantId = Guid.NewGuid();
            string someReference = GetRandomString();
            Guid someParticipantId = Guid.NewGuid();
            var operationCanceledException = new OperationCanceledException();

            var timeoutException =
                new TimeoutException("The dependency operation timed out.");

            var timeoutSigningRequestException =
                new TimeoutSigningRequestException(
                    message: "Failed signing request timeout error occurred, contact support.",
                    innerException: timeoutException,
                    data: timeoutException.Data);

            var expectedException =
                new SigningRequestDependencyException(
                    message: "Signing request dependency error occurred, contact support.",
                    innerException: timeoutSigningRequestException);

            this.signingProviderBrokerMock.Setup(broker =>
                broker.RetrieveSigningPageAsync(
                    someTenantId, someReference, someParticipantId, randomCancellationToken))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<Uri> retrieveSigningPageTask =
                this.signingRequestService.RetrieveSigningPageAsync(
                    someTenantId, someReference, someParticipantId, randomCancellationToken);

            SigningRequestDependencyException actualException =
                await Assert.ThrowsAsync<SigningRequestDependencyException>(
                    retrieveSigningPageTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingProviderBrokerMock.Verify(broker =>
                broker.RetrieveSigningPageAsync(
                    someTenantId, someReference, someParticipantId, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRetrieveSigningPageIfExceptionOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someTenantId = Guid.NewGuid();
            string someReference = GetRandomString();
            Guid someParticipantId = Guid.NewGuid();
            var serviceException = new Exception(message: GetRandomString());
            serviceException.Data.Add("ErrorCode", new List<string> { "ServiceException" });

            var failedSigningRequestServiceException =
                new FailedSigningRequestServiceException(
                    message: "Failed signing request service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedException =
                new SigningRequestServiceException(
                    message: "Signing request service error occurred, contact support.",
                    innerException: failedSigningRequestServiceException);

            this.signingProviderBrokerMock.Setup(broker =>
                broker.RetrieveSigningPageAsync(
                    someTenantId, someReference, someParticipantId, randomCancellationToken))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<Uri> retrieveSigningPageTask =
                this.signingRequestService.RetrieveSigningPageAsync(
                    someTenantId, someReference, someParticipantId, randomCancellationToken);

            SigningRequestServiceException actualException =
                await Assert.ThrowsAsync<SigningRequestServiceException>(
                    retrieveSigningPageTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingProviderBrokerMock.Verify(broker =>
                broker.RetrieveSigningPageAsync(
                    someTenantId, someReference, someParticipantId, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRethrowOperationCanceledExceptionOnRetrieveSigningPageIfCanceledAsync()
        {
            // given
            using var cancellationTokenSource = new CancellationTokenSource();
            CancellationToken inputCancellationToken = cancellationTokenSource.Token;
            Guid someTenantId = Guid.NewGuid();
            string someReference = GetRandomString();
            Guid someParticipantId = Guid.NewGuid();
            var operationCanceledException = new OperationCanceledException();
            OperationCanceledException expectedException = operationCanceledException;

            this.signingProviderBrokerMock.Setup(broker =>
                broker.RetrieveSigningPageAsync(
                    someTenantId, someReference, someParticipantId, inputCancellationToken))
                    .Callback(cancellationTokenSource.Cancel)
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<Uri> retrieveSigningPageTask =
                this.signingRequestService.RetrieveSigningPageAsync(
                    someTenantId, someReference, someParticipantId, inputCancellationToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    retrieveSigningPageTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);

            this.signingProviderBrokerMock.Verify(broker =>
                broker.RetrieveSigningPageAsync(
                    someTenantId, someReference, someParticipantId, inputCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnRetrieveSigningPageIfAlreadyCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);
            Guid someTenantId = Guid.NewGuid();
            string someReference = GetRandomString();
            Guid someParticipantId = Guid.NewGuid();

            // when
            ValueTask<Uri> retrieveSigningPageTask =
                this.signingRequestService.RetrieveSigningPageAsync(
                    someTenantId, someReference, someParticipantId, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                retrieveSigningPageTask.AsTask);

            VerifyNoOtherCalls();
        }
    }
}
