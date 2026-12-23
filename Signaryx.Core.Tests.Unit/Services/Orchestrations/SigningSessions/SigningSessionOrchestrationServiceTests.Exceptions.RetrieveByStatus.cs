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
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions.Exceptions;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Services.Orchestrations.SigningSessions
{
    public partial class SigningSessionOrchestrationServiceTests
    {
        [Theory]
        [MemberData(nameof(DependencyValidationExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyValidationExceptionOnRetrieveByStatusIfDependencyIsInvalidAndLogItAsync(
            Xeption dependencyValidationException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someTenantId = Guid.NewGuid();
            SigningSessionStatus someStatus = SigningSessionStatus.InProgress;

            var expectedException =
                new SigningSessionOrchestrationDependencyValidationException(
                    message: "Signing session orchestration dependency validation error occurred, "
                        + "fix the errors and try again.",
                    innerException: dependencyValidationException.InnerException as Xeption);

            this.signingSessionProcessingServiceMock.Setup(service =>
                service.RetrieveSigningSessionsByStatusAsync(someTenantId, someStatus, randomCancellationToken))
                    .ThrowsAsync(dependencyValidationException);

            // when
            ValueTask<List<SigningSession>> retrieveSigningSessionsTask =
                this.signingSessionOrchestrationService.RetrieveSigningSessionsByStatusAsync(
                    someTenantId, someStatus, randomCancellationToken);

            SigningSessionOrchestrationDependencyValidationException actualException =
                await Assert.ThrowsAsync<SigningSessionOrchestrationDependencyValidationException>(
                    retrieveSigningSessionsTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingSessionProcessingServiceMock.Verify(service =>
                service.RetrieveSigningSessionsByStatusAsync(someTenantId, someStatus, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyExceptionOnRetrieveByStatusIfDependencyErrorOccursAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someTenantId = Guid.NewGuid();
            SigningSessionStatus someStatus = SigningSessionStatus.InProgress;

            var expectedException =
                new SigningSessionOrchestrationDependencyException(
                    message: "Signing session orchestration dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.signingSessionProcessingServiceMock.Setup(service =>
                service.RetrieveSigningSessionsByStatusAsync(someTenantId, someStatus, randomCancellationToken))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<List<SigningSession>> retrieveSigningSessionsTask =
                this.signingSessionOrchestrationService.RetrieveSigningSessionsByStatusAsync(
                    someTenantId, someStatus, randomCancellationToken);

            SigningSessionOrchestrationDependencyException actualException =
                await Assert.ThrowsAsync<SigningSessionOrchestrationDependencyException>(
                    retrieveSigningSessionsTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingSessionProcessingServiceMock.Verify(service =>
                service.RetrieveSigningSessionsByStatusAsync(someTenantId, someStatus, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRetrieveByStatusIfExceptionOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someTenantId = Guid.NewGuid();
            SigningSessionStatus someStatus = SigningSessionStatus.InProgress;
            var serviceException = new Exception(message: GetRandomString());
            serviceException.Data.Add("ErrorCode", new List<string> { "ServiceException" });

            var failedSigningSessionOrchestrationServiceException =
                new FailedSigningSessionOrchestrationServiceException(
                    message: "Failed signing session orchestration service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedException =
                new SigningSessionOrchestrationServiceException(
                    message: "Signing session orchestration service error occurred, contact support.",
                    innerException: failedSigningSessionOrchestrationServiceException);

            this.signingSessionProcessingServiceMock.Setup(service =>
                service.RetrieveSigningSessionsByStatusAsync(someTenantId, someStatus, randomCancellationToken))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<List<SigningSession>> retrieveSigningSessionsTask =
                this.signingSessionOrchestrationService.RetrieveSigningSessionsByStatusAsync(
                    someTenantId, someStatus, randomCancellationToken);

            SigningSessionOrchestrationServiceException actualException =
                await Assert.ThrowsAsync<SigningSessionOrchestrationServiceException>(
                    retrieveSigningSessionsTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingSessionProcessingServiceMock.Verify(service =>
                service.RetrieveSigningSessionsByStatusAsync(someTenantId, someStatus, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRethrowOperationCanceledExceptionOnRetrieveByStatusIfCanceledAsync()
        {
            // given
            using var cancellationTokenSource = new CancellationTokenSource();
            CancellationToken inputCancellationToken = cancellationTokenSource.Token;
            Guid someTenantId = Guid.NewGuid();
            SigningSessionStatus someStatus = SigningSessionStatus.InProgress;
            var operationCanceledException = new OperationCanceledException();
            OperationCanceledException expectedException = operationCanceledException;

            this.signingSessionProcessingServiceMock.Setup(service =>
                service.RetrieveSigningSessionsByStatusAsync(someTenantId, someStatus, inputCancellationToken))
                    .Callback(cancellationTokenSource.Cancel)
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<List<SigningSession>> retrieveSigningSessionsTask =
                this.signingSessionOrchestrationService.RetrieveSigningSessionsByStatusAsync(
                    someTenantId, someStatus, inputCancellationToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    retrieveSigningSessionsTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);

            this.signingSessionProcessingServiceMock.Verify(service =>
                service.RetrieveSigningSessionsByStatusAsync(someTenantId, someStatus, inputCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnRetrieveByStatusIfAlreadyCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);
            Guid someTenantId = Guid.NewGuid();
            SigningSessionStatus someStatus = SigningSessionStatus.InProgress;

            // when
            ValueTask<List<SigningSession>> retrieveSigningSessionsTask =
                this.signingSessionOrchestrationService.RetrieveSigningSessionsByStatusAsync(
                    someTenantId, someStatus, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                retrieveSigningSessionsTask.AsTask);

            VerifyNoOtherCalls();
        }
    }
}
