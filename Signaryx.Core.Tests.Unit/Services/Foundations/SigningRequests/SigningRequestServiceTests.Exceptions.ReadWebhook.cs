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
using Signaryx.Abstractions.SigningProviders;
using Signaryx.Abstractions.SigningProviders.Exceptions;
using Signaryx.Core.Models.Services.Foundations.SigningRequests.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.SigningRequests
{
    public partial class SigningRequestServiceTests
    {
        [Fact]
        public async Task
            ShouldThrowDependencyValidationExceptionOnReadWebhookIfProviderValidationErrorOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someTenantId = Guid.NewGuid();
            var someSigningWebhook = new SigningWebhook { Body = GetRandomString(), Headers = [] };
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
                broker.ReadSigningWebhookAsync(
                    someTenantId, someSigningWebhook, randomCancellationToken))
                    .ThrowsAsync(signingProviderValidationException);

            // when
            ValueTask<Guid?> readSigningWebhookTask =
                this.signingRequestService.ReadSigningWebhookAsync(
                    someTenantId, someSigningWebhook, randomCancellationToken);

            SigningRequestDependencyValidationException actualException =
                await Assert.ThrowsAsync<SigningRequestDependencyValidationException>(
                    readSigningWebhookTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingProviderBrokerMock.Verify(broker =>
                broker.ReadSigningWebhookAsync(
                    someTenantId, someSigningWebhook, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnReadWebhookIfProviderDependencyErrorOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someTenantId = Guid.NewGuid();
            var someSigningWebhook = new SigningWebhook { Body = GetRandomString(), Headers = [] };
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
                broker.ReadSigningWebhookAsync(
                    someTenantId, someSigningWebhook, randomCancellationToken))
                    .ThrowsAsync(signingProviderDependencyException);

            // when
            ValueTask<Guid?> readSigningWebhookTask =
                this.signingRequestService.ReadSigningWebhookAsync(
                    someTenantId, someSigningWebhook, randomCancellationToken);

            SigningRequestDependencyException actualException =
                await Assert.ThrowsAsync<SigningRequestDependencyException>(
                    readSigningWebhookTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingProviderBrokerMock.Verify(broker =>
                broker.ReadSigningWebhookAsync(
                    someTenantId, someSigningWebhook, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnReadWebhookIfTimeoutOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someTenantId = Guid.NewGuid();
            var someSigningWebhook = new SigningWebhook { Body = GetRandomString(), Headers = [] };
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
                broker.ReadSigningWebhookAsync(
                    someTenantId, someSigningWebhook, randomCancellationToken))
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<Guid?> readSigningWebhookTask =
                this.signingRequestService.ReadSigningWebhookAsync(
                    someTenantId, someSigningWebhook, randomCancellationToken);

            SigningRequestDependencyException actualException =
                await Assert.ThrowsAsync<SigningRequestDependencyException>(
                    readSigningWebhookTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingProviderBrokerMock.Verify(broker =>
                broker.ReadSigningWebhookAsync(
                    someTenantId, someSigningWebhook, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnReadWebhookIfExceptionOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someTenantId = Guid.NewGuid();
            var someSigningWebhook = new SigningWebhook { Body = GetRandomString(), Headers = [] };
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
                broker.ReadSigningWebhookAsync(
                    someTenantId, someSigningWebhook, randomCancellationToken))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<Guid?> readSigningWebhookTask =
                this.signingRequestService.ReadSigningWebhookAsync(
                    someTenantId, someSigningWebhook, randomCancellationToken);

            SigningRequestServiceException actualException =
                await Assert.ThrowsAsync<SigningRequestServiceException>(
                    readSigningWebhookTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingProviderBrokerMock.Verify(broker =>
                broker.ReadSigningWebhookAsync(
                    someTenantId, someSigningWebhook, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRethrowOperationCanceledExceptionOnReadWebhookIfCanceledAsync()
        {
            // given
            using var cancellationTokenSource = new CancellationTokenSource();
            CancellationToken inputCancellationToken = cancellationTokenSource.Token;
            Guid someTenantId = Guid.NewGuid();
            var someSigningWebhook = new SigningWebhook { Body = GetRandomString(), Headers = [] };
            var operationCanceledException = new OperationCanceledException();
            OperationCanceledException expectedException = operationCanceledException;

            this.signingProviderBrokerMock.Setup(broker =>
                broker.ReadSigningWebhookAsync(
                    someTenantId, someSigningWebhook, inputCancellationToken))
                    .Callback(cancellationTokenSource.Cancel)
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<Guid?> readSigningWebhookTask =
                this.signingRequestService.ReadSigningWebhookAsync(
                    someTenantId, someSigningWebhook, inputCancellationToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    readSigningWebhookTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);

            this.signingProviderBrokerMock.Verify(broker =>
                broker.ReadSigningWebhookAsync(
                    someTenantId, someSigningWebhook, inputCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnReadWebhookIfAlreadyCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);
            Guid someTenantId = Guid.NewGuid();
            var someSigningWebhook = new SigningWebhook { Body = GetRandomString(), Headers = [] };

            // when
            ValueTask<Guid?> readSigningWebhookTask =
                this.signingRequestService.ReadSigningWebhookAsync(
                    someTenantId, someSigningWebhook, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                readSigningWebhookTask.AsTask);

            VerifyNoOtherCalls();
        }
    }
}
