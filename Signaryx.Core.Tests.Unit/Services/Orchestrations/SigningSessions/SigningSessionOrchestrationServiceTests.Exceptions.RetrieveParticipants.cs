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
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions.Exceptions;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Services.Orchestrations.SigningSessions
{
    public partial class SigningSessionOrchestrationServiceTests
    {
        [Theory]
        [MemberData(nameof(DependencyValidationExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyValidationExceptionOnRetrieveParticipantsIfDependencyIsInvalidAndLogItAsync(
            Xeption dependencyValidationException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someTenantId = Guid.NewGuid();
            Guid someSigningSessionId = Guid.NewGuid();

            var expectedException =
                new SigningSessionOrchestrationDependencyValidationException(
                    message: "Signing session orchestration dependency validation error occurred, "
                        + "fix the errors and try again.",
                    innerException: dependencyValidationException.InnerException as Xeption);

            this.signingSessionProcessingServiceMock.Setup(service =>
                service.RetrieveSigningSessionByIdAsync(someSigningSessionId, randomCancellationToken))
                    .ThrowsAsync(dependencyValidationException);

            // when
            ValueTask<List<Participant>> retrieveParticipantsTask =
                this.signingSessionOrchestrationService.RetrieveParticipantsAsync(
                    someTenantId, someSigningSessionId, randomCancellationToken);

            SigningSessionOrchestrationDependencyValidationException actualException =
                await Assert.ThrowsAsync<SigningSessionOrchestrationDependencyValidationException>(
                    retrieveParticipantsTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingSessionProcessingServiceMock.Verify(service =>
                service.RetrieveSigningSessionByIdAsync(someSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyExceptionOnRetrieveParticipantsIfDependencyErrorOccursAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someTenantId = Guid.NewGuid();
            Guid someSigningSessionId = Guid.NewGuid();

            var expectedException =
                new SigningSessionOrchestrationDependencyException(
                    message: "Signing session orchestration dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.signingSessionProcessingServiceMock.Setup(service =>
                service.RetrieveSigningSessionByIdAsync(someSigningSessionId, randomCancellationToken))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<List<Participant>> retrieveParticipantsTask =
                this.signingSessionOrchestrationService.RetrieveParticipantsAsync(
                    someTenantId, someSigningSessionId, randomCancellationToken);

            SigningSessionOrchestrationDependencyException actualException =
                await Assert.ThrowsAsync<SigningSessionOrchestrationDependencyException>(
                    retrieveParticipantsTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingSessionProcessingServiceMock.Verify(service =>
                service.RetrieveSigningSessionByIdAsync(someSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRetrieveParticipantsIfExceptionOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someTenantId = Guid.NewGuid();
            Guid someSigningSessionId = Guid.NewGuid();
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
                service.RetrieveSigningSessionByIdAsync(someSigningSessionId, randomCancellationToken))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<List<Participant>> retrieveParticipantsTask =
                this.signingSessionOrchestrationService.RetrieveParticipantsAsync(
                    someTenantId, someSigningSessionId, randomCancellationToken);

            SigningSessionOrchestrationServiceException actualException =
                await Assert.ThrowsAsync<SigningSessionOrchestrationServiceException>(
                    retrieveParticipantsTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingSessionProcessingServiceMock.Verify(service =>
                service.RetrieveSigningSessionByIdAsync(someSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRethrowOperationCanceledExceptionOnRetrieveParticipantsIfCanceledAsync()
        {
            // given
            using var cancellationTokenSource = new CancellationTokenSource();
            CancellationToken inputCancellationToken = cancellationTokenSource.Token;
            Guid someTenantId = Guid.NewGuid();
            Guid someSigningSessionId = Guid.NewGuid();
            var operationCanceledException = new OperationCanceledException();
            OperationCanceledException expectedException = operationCanceledException;

            this.signingSessionProcessingServiceMock.Setup(service =>
                service.RetrieveSigningSessionByIdAsync(someSigningSessionId, inputCancellationToken))
                    .Callback(cancellationTokenSource.Cancel)
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<List<Participant>> retrieveParticipantsTask =
                this.signingSessionOrchestrationService.RetrieveParticipantsAsync(
                    someTenantId, someSigningSessionId, inputCancellationToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    retrieveParticipantsTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);

            this.signingSessionProcessingServiceMock.Verify(service =>
                service.RetrieveSigningSessionByIdAsync(someSigningSessionId, inputCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnRetrieveParticipantsIfAlreadyCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);
            Guid someTenantId = Guid.NewGuid();
            Guid someSigningSessionId = Guid.NewGuid();

            // when
            ValueTask<List<Participant>> retrieveParticipantsTask =
                this.signingSessionOrchestrationService.RetrieveParticipantsAsync(
                    someTenantId, someSigningSessionId, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                retrieveParticipantsTask.AsTask);

            VerifyNoOtherCalls();
        }
    }
}
