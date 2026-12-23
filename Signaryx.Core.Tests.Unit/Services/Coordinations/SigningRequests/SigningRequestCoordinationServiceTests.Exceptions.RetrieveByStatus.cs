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
using Signaryx.Core.Models.Services.Coordinations.SigningRequests.Exceptions;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Services.Coordinations.SigningRequests
{
    public partial class SigningRequestCoordinationServiceTests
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
            var sequence = new MockSequence();

            var expectedException =
                new SigningRequestCoordinationDependencyValidationException(
                    message: "Signing request coordination dependency validation error occurred, "
                        + "fix the errors and try again.",
                    innerException: dependencyValidationException.InnerException as Xeption);

            this.signingSessionOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSigningSessionsByStatusAsync(
                    someTenantId, someStatus, randomCancellationToken))
                    .ThrowsAsync(dependencyValidationException);

            // when
            ValueTask<List<SigningSession>> retrieveSigningSessionsTask =
                this.signingRequestCoordinationService.RetrieveSigningSessionsByStatusAsync(
                    someTenantId, someStatus, randomCancellationToken);

            SigningRequestCoordinationDependencyValidationException actualException =
                await Assert.ThrowsAsync<SigningRequestCoordinationDependencyValidationException>(
                    retrieveSigningSessionsTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingSessionOrchestrationServiceMock.Verify(service =>
                service.RetrieveSigningSessionsByStatusAsync(
                    someTenantId, someStatus, randomCancellationToken),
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
            var sequence = new MockSequence();

            var expectedException =
                new SigningRequestCoordinationDependencyException(
                    message: "Signing request coordination dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.signingSessionOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSigningSessionsByStatusAsync(
                    someTenantId, someStatus, randomCancellationToken))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<List<SigningSession>> retrieveSigningSessionsTask =
                this.signingRequestCoordinationService.RetrieveSigningSessionsByStatusAsync(
                    someTenantId, someStatus, randomCancellationToken);

            SigningRequestCoordinationDependencyException actualException =
                await Assert.ThrowsAsync<SigningRequestCoordinationDependencyException>(
                    retrieveSigningSessionsTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingSessionOrchestrationServiceMock.Verify(service =>
                service.RetrieveSigningSessionsByStatusAsync(
                    someTenantId, someStatus, randomCancellationToken),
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
            var sequence = new MockSequence();
            var serviceException = new Exception(message: GetRandomString());
            serviceException.Data.Add("ErrorCode", new List<string> { "ServiceException" });

            var failedSigningRequestCoordinationServiceException =
                new FailedSigningRequestCoordinationServiceException(
                    message: "Failed signing request coordination service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedException =
                new SigningRequestCoordinationServiceException(
                    message: "Signing request coordination service error occurred, contact support.",
                    innerException: failedSigningRequestCoordinationServiceException);

            this.signingSessionOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSigningSessionsByStatusAsync(
                    someTenantId, someStatus, randomCancellationToken))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<List<SigningSession>> retrieveSigningSessionsTask =
                this.signingRequestCoordinationService.RetrieveSigningSessionsByStatusAsync(
                    someTenantId, someStatus, randomCancellationToken);

            SigningRequestCoordinationServiceException actualException =
                await Assert.ThrowsAsync<SigningRequestCoordinationServiceException>(
                    retrieveSigningSessionsTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingSessionOrchestrationServiceMock.Verify(service =>
                service.RetrieveSigningSessionsByStatusAsync(
                    someTenantId, someStatus, randomCancellationToken),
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
            var sequence = new MockSequence();
            var operationCanceledException = new OperationCanceledException();
            OperationCanceledException expectedException = operationCanceledException;

            this.signingSessionOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSigningSessionsByStatusAsync(
                    someTenantId, someStatus, inputCancellationToken))
                    .Callback(cancellationTokenSource.Cancel)
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<List<SigningSession>> retrieveSigningSessionsTask =
                this.signingRequestCoordinationService.RetrieveSigningSessionsByStatusAsync(
                    someTenantId, someStatus, inputCancellationToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    retrieveSigningSessionsTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);

            this.signingSessionOrchestrationServiceMock.Verify(service =>
                service.RetrieveSigningSessionsByStatusAsync(
                    someTenantId, someStatus, inputCancellationToken),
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
            var sequence = new MockSequence();

            // when
            ValueTask<List<SigningSession>> retrieveSigningSessionsTask =
                this.signingRequestCoordinationService.RetrieveSigningSessionsByStatusAsync(
                    someTenantId, someStatus, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                retrieveSigningSessionsTask.AsTask);

            VerifyNoOtherCalls();
        }
    }
}
