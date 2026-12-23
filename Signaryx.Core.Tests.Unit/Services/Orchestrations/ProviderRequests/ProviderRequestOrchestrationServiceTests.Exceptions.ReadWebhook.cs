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
using Signaryx.Core.Models.Services.Orchestrations.ProviderRequests.Exceptions;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Services.Orchestrations.ProviderRequests
{
    public partial class ProviderRequestOrchestrationServiceTests
    {
        [Theory]
        [MemberData(nameof(DependencyValidationExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyValidationExceptionOnReadWebhookIfDependencyIsInvalidAndLogItAsync(
            Xeption dependencyValidationException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someTenantId = Guid.NewGuid();
            var someSigningWebhook = new SigningWebhook();

            var expectedException =
                new ProviderRequestOrchestrationDependencyValidationException(
                    message: "Provider request orchestration dependency validation error occurred, "
                        + "fix the errors and try again.",
                    innerException: dependencyValidationException.InnerException as Xeption);

            this.signingRequestServiceMock.Setup(service =>
                service.ReadSigningWebhookAsync(someTenantId, someSigningWebhook, randomCancellationToken))
                    .ThrowsAsync(dependencyValidationException);

            // when
            ValueTask<Guid?> readSigningWebhookTask =
                this.providerRequestOrchestrationService.ReadSigningWebhookAsync(
                    someTenantId, someSigningWebhook, randomCancellationToken);

            ProviderRequestOrchestrationDependencyValidationException actualException =
                await Assert.ThrowsAsync<ProviderRequestOrchestrationDependencyValidationException>(
                    readSigningWebhookTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingRequestServiceMock.Verify(service =>
                service.ReadSigningWebhookAsync(someTenantId, someSigningWebhook, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyExceptionOnReadWebhookIfDependencyErrorOccursAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someTenantId = Guid.NewGuid();
            var someSigningWebhook = new SigningWebhook();

            var expectedException =
                new ProviderRequestOrchestrationDependencyException(
                    message: "Provider request orchestration dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.signingRequestServiceMock.Setup(service =>
                service.ReadSigningWebhookAsync(someTenantId, someSigningWebhook, randomCancellationToken))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<Guid?> readSigningWebhookTask =
                this.providerRequestOrchestrationService.ReadSigningWebhookAsync(
                    someTenantId, someSigningWebhook, randomCancellationToken);

            ProviderRequestOrchestrationDependencyException actualException =
                await Assert.ThrowsAsync<ProviderRequestOrchestrationDependencyException>(
                    readSigningWebhookTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingRequestServiceMock.Verify(service =>
                service.ReadSigningWebhookAsync(someTenantId, someSigningWebhook, randomCancellationToken),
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
            var someSigningWebhook = new SigningWebhook();
            var serviceException = new Exception(message: GetRandomString());
            serviceException.Data.Add("ErrorCode", new List<string> { "ServiceException" });

            var failedProviderRequestOrchestrationServiceException =
                new FailedProviderRequestOrchestrationServiceException(
                    message: "Failed provider request orchestration service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedException =
                new ProviderRequestOrchestrationServiceException(
                    message: "Provider request orchestration service error occurred, contact support.",
                    innerException: failedProviderRequestOrchestrationServiceException);

            this.signingRequestServiceMock.Setup(service =>
                service.ReadSigningWebhookAsync(someTenantId, someSigningWebhook, randomCancellationToken))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<Guid?> readSigningWebhookTask =
                this.providerRequestOrchestrationService.ReadSigningWebhookAsync(
                    someTenantId, someSigningWebhook, randomCancellationToken);

            ProviderRequestOrchestrationServiceException actualException =
                await Assert.ThrowsAsync<ProviderRequestOrchestrationServiceException>(
                    readSigningWebhookTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingRequestServiceMock.Verify(service =>
                service.ReadSigningWebhookAsync(someTenantId, someSigningWebhook, randomCancellationToken),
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
            var someSigningWebhook = new SigningWebhook();
            var operationCanceledException = new OperationCanceledException();
            OperationCanceledException expectedException = operationCanceledException;

            this.signingRequestServiceMock.Setup(service =>
                service.ReadSigningWebhookAsync(someTenantId, someSigningWebhook, inputCancellationToken))
                    .Callback(cancellationTokenSource.Cancel)
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<Guid?> readSigningWebhookTask =
                this.providerRequestOrchestrationService.ReadSigningWebhookAsync(
                    someTenantId, someSigningWebhook, inputCancellationToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    readSigningWebhookTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);

            this.signingRequestServiceMock.Verify(service =>
                service.ReadSigningWebhookAsync(someTenantId, someSigningWebhook, inputCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnReadWebhookIfAlreadyCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);
            Guid someTenantId = Guid.NewGuid();
            var someSigningWebhook = new SigningWebhook();

            // when
            ValueTask<Guid?> readSigningWebhookTask =
                this.providerRequestOrchestrationService.ReadSigningWebhookAsync(
                    someTenantId, someSigningWebhook, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                readSigningWebhookTask.AsTask);

            VerifyNoOtherCalls();
        }
    }
}
