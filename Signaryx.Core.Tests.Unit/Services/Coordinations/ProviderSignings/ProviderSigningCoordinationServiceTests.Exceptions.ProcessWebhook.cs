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
using Signaryx.Core.Models.Services.Coordinations.ProviderSignings.Exceptions;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Services.Coordinations.ProviderSignings
{
    public partial class ProviderSigningCoordinationServiceTests
    {
        [Theory]
        [MemberData(nameof(DependencyValidationExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyValidationExceptionOnProcessWebhookIfDependencyIsInvalidAndLogItAsync(
            Xeption dependencyValidationException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someTenantId = Guid.NewGuid();
            var someSigningWebhook = new SigningWebhook();

            var expectedException =
                new ProviderSigningCoordinationDependencyValidationException(
                    message: "Provider signing coordination dependency validation error occurred, "
                        + "fix the errors and try again.",
                    innerException: dependencyValidationException.InnerException as Xeption);

            this.providerRequestOrchestrationServiceMock.Setup(service =>
                service.ReadSigningWebhookAsync(
                    someTenantId, someSigningWebhook, randomCancellationToken))
                    .ThrowsAsync(dependencyValidationException);

            // when
            ValueTask<SigningSession> processSigningWebhookTask =
                this.providerSigningCoordinationService.ProcessSigningWebhookAsync(
                    someTenantId, someSigningWebhook, randomCancellationToken);

            ProviderSigningCoordinationDependencyValidationException actualException =
                await Assert.ThrowsAsync<ProviderSigningCoordinationDependencyValidationException>(
                    processSigningWebhookTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.providerRequestOrchestrationServiceMock.Verify(service =>
                service.ReadSigningWebhookAsync(
                    someTenantId, someSigningWebhook, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyExceptionOnProcessWebhookIfDependencyErrorOccursAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someTenantId = Guid.NewGuid();
            var someSigningWebhook = new SigningWebhook();

            var expectedException =
                new ProviderSigningCoordinationDependencyException(
                    message: "Provider signing coordination dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.providerRequestOrchestrationServiceMock.Setup(service =>
                service.ReadSigningWebhookAsync(
                    someTenantId, someSigningWebhook, randomCancellationToken))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<SigningSession> processSigningWebhookTask =
                this.providerSigningCoordinationService.ProcessSigningWebhookAsync(
                    someTenantId, someSigningWebhook, randomCancellationToken);

            ProviderSigningCoordinationDependencyException actualException =
                await Assert.ThrowsAsync<ProviderSigningCoordinationDependencyException>(
                    processSigningWebhookTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.providerRequestOrchestrationServiceMock.Verify(service =>
                service.ReadSigningWebhookAsync(
                    someTenantId, someSigningWebhook, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnProcessWebhookIfExceptionOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someTenantId = Guid.NewGuid();
            var someSigningWebhook = new SigningWebhook();
            var serviceException = new Exception(message: GetRandomString());
            serviceException.Data.Add("ErrorCode", new List<string> { "ServiceException" });

            var failedProviderSigningCoordinationServiceException =
                new FailedProviderSigningCoordinationServiceException(
                    message: "Failed provider signing coordination service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedException =
                new ProviderSigningCoordinationServiceException(
                    message: "Provider signing coordination service error occurred, contact support.",
                    innerException: failedProviderSigningCoordinationServiceException);

            this.providerRequestOrchestrationServiceMock.Setup(service =>
                service.ReadSigningWebhookAsync(
                    someTenantId, someSigningWebhook, randomCancellationToken))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<SigningSession> processSigningWebhookTask =
                this.providerSigningCoordinationService.ProcessSigningWebhookAsync(
                    someTenantId, someSigningWebhook, randomCancellationToken);

            ProviderSigningCoordinationServiceException actualException =
                await Assert.ThrowsAsync<ProviderSigningCoordinationServiceException>(
                    processSigningWebhookTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.providerRequestOrchestrationServiceMock.Verify(service =>
                service.ReadSigningWebhookAsync(
                    someTenantId, someSigningWebhook, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRethrowOperationCanceledExceptionOnProcessWebhookIfCanceledAsync()
        {
            // given
            using var cancellationTokenSource = new CancellationTokenSource();
            CancellationToken inputCancellationToken = cancellationTokenSource.Token;
            Guid someTenantId = Guid.NewGuid();
            var someSigningWebhook = new SigningWebhook();
            var operationCanceledException = new OperationCanceledException();
            OperationCanceledException expectedException = operationCanceledException;

            this.providerRequestOrchestrationServiceMock.Setup(service =>
                service.ReadSigningWebhookAsync(
                    someTenantId, someSigningWebhook, inputCancellationToken))
                    .Callback(cancellationTokenSource.Cancel)
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<SigningSession> processSigningWebhookTask =
                this.providerSigningCoordinationService.ProcessSigningWebhookAsync(
                    someTenantId, someSigningWebhook, inputCancellationToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    processSigningWebhookTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);

            this.providerRequestOrchestrationServiceMock.Verify(service =>
                service.ReadSigningWebhookAsync(
                    someTenantId, someSigningWebhook, inputCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnProcessWebhookIfAlreadyCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);
            Guid someTenantId = Guid.NewGuid();
            var someSigningWebhook = new SigningWebhook();

            // when
            ValueTask<SigningSession> processSigningWebhookTask =
                this.providerSigningCoordinationService.ProcessSigningWebhookAsync(
                    someTenantId, someSigningWebhook, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                processSigningWebhookTask.AsTask);

            VerifyNoOtherCalls();
        }
    }
}
