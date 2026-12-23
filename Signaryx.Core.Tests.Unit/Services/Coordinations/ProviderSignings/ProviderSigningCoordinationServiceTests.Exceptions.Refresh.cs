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
using Signaryx.Core.Models.Services.Coordinations.ProviderSignings.Exceptions;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Services.Coordinations.ProviderSignings
{
    public partial class ProviderSigningCoordinationServiceTests
    {
        [Theory]
        [MemberData(nameof(DependencyValidationExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyValidationExceptionOnRefreshIfDependencyIsInvalidAndLogItAsync(
            Xeption dependencyValidationException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someTenantId = Guid.NewGuid();
            Guid someSigningSessionId = Guid.NewGuid();

            var expectedException =
                new ProviderSigningCoordinationDependencyValidationException(
                    message: "Provider signing coordination dependency validation error occurred, "
                        + "fix the errors and try again.",
                    innerException: dependencyValidationException.InnerException as Xeption);

            this.signingSessionOrchestrationServiceMock.Setup(service =>
                service.RetrieveSigningSessionByIdAsync(
                    someTenantId, someSigningSessionId, randomCancellationToken))
                    .ThrowsAsync(dependencyValidationException);

            // when
            ValueTask<SigningSession> refreshSigningSessionTask =
                this.providerSigningCoordinationService.RefreshSigningSessionAsync(
                    someTenantId, someSigningSessionId, randomCancellationToken);

            ProviderSigningCoordinationDependencyValidationException actualException =
                await Assert.ThrowsAsync<ProviderSigningCoordinationDependencyValidationException>(
                    refreshSigningSessionTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingSessionOrchestrationServiceMock.Verify(service =>
                service.RetrieveSigningSessionByIdAsync(
                    someTenantId, someSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyExceptionOnRefreshIfDependencyErrorOccursAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someTenantId = Guid.NewGuid();
            Guid someSigningSessionId = Guid.NewGuid();

            var expectedException =
                new ProviderSigningCoordinationDependencyException(
                    message: "Provider signing coordination dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.signingSessionOrchestrationServiceMock.Setup(service =>
                service.RetrieveSigningSessionByIdAsync(
                    someTenantId, someSigningSessionId, randomCancellationToken))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<SigningSession> refreshSigningSessionTask =
                this.providerSigningCoordinationService.RefreshSigningSessionAsync(
                    someTenantId, someSigningSessionId, randomCancellationToken);

            ProviderSigningCoordinationDependencyException actualException =
                await Assert.ThrowsAsync<ProviderSigningCoordinationDependencyException>(
                    refreshSigningSessionTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingSessionOrchestrationServiceMock.Verify(service =>
                service.RetrieveSigningSessionByIdAsync(
                    someTenantId, someSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRefreshIfExceptionOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someTenantId = Guid.NewGuid();
            Guid someSigningSessionId = Guid.NewGuid();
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

            this.signingSessionOrchestrationServiceMock.Setup(service =>
                service.RetrieveSigningSessionByIdAsync(
                    someTenantId, someSigningSessionId, randomCancellationToken))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<SigningSession> refreshSigningSessionTask =
                this.providerSigningCoordinationService.RefreshSigningSessionAsync(
                    someTenantId, someSigningSessionId, randomCancellationToken);

            ProviderSigningCoordinationServiceException actualException =
                await Assert.ThrowsAsync<ProviderSigningCoordinationServiceException>(
                    refreshSigningSessionTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingSessionOrchestrationServiceMock.Verify(service =>
                service.RetrieveSigningSessionByIdAsync(
                    someTenantId, someSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRethrowOperationCanceledExceptionOnRefreshIfCanceledAsync()
        {
            // given
            using var cancellationTokenSource = new CancellationTokenSource();
            CancellationToken inputCancellationToken = cancellationTokenSource.Token;
            Guid someTenantId = Guid.NewGuid();
            Guid someSigningSessionId = Guid.NewGuid();
            var operationCanceledException = new OperationCanceledException();
            OperationCanceledException expectedException = operationCanceledException;

            this.signingSessionOrchestrationServiceMock.Setup(service =>
                service.RetrieveSigningSessionByIdAsync(
                    someTenantId, someSigningSessionId, inputCancellationToken))
                    .Callback(cancellationTokenSource.Cancel)
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<SigningSession> refreshSigningSessionTask =
                this.providerSigningCoordinationService.RefreshSigningSessionAsync(
                    someTenantId, someSigningSessionId, inputCancellationToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    refreshSigningSessionTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);

            this.signingSessionOrchestrationServiceMock.Verify(service =>
                service.RetrieveSigningSessionByIdAsync(
                    someTenantId, someSigningSessionId, inputCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnRefreshIfAlreadyCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);
            Guid someTenantId = Guid.NewGuid();
            Guid someSigningSessionId = Guid.NewGuid();

            // when
            ValueTask<SigningSession> refreshSigningSessionTask =
                this.providerSigningCoordinationService.RefreshSigningSessionAsync(
                    someTenantId, someSigningSessionId, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                refreshSigningSessionTask.AsTask);

            VerifyNoOtherCalls();
        }
    }
}
