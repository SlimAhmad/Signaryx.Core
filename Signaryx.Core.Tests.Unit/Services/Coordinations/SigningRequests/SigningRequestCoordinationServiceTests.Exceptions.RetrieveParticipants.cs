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
using Signaryx.Core.Models.Services.Foundations.Participants;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Services.Coordinations.SigningRequests
{
    public partial class SigningRequestCoordinationServiceTests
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
            var sequence = new MockSequence();

            var expectedException =
                new SigningRequestCoordinationDependencyValidationException(
                    message: "Signing request coordination dependency validation error occurred, "
                        + "fix the errors and try again.",
                    innerException: dependencyValidationException.InnerException as Xeption);

            this.signingSessionOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveParticipantsAsync(
                    someTenantId, someSigningSessionId, randomCancellationToken))
                    .ThrowsAsync(dependencyValidationException);

            // when
            ValueTask<List<Participant>> retrieveParticipantsTask =
                this.signingRequestCoordinationService.RetrieveParticipantsAsync(
                    someTenantId, someSigningSessionId, randomCancellationToken);

            SigningRequestCoordinationDependencyValidationException actualException =
                await Assert.ThrowsAsync<SigningRequestCoordinationDependencyValidationException>(
                    retrieveParticipantsTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingSessionOrchestrationServiceMock.Verify(service =>
                service.RetrieveParticipantsAsync(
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
        public async Task ShouldThrowDependencyExceptionOnRetrieveParticipantsIfDependencyErrorOccursAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someTenantId = Guid.NewGuid();
            Guid someSigningSessionId = Guid.NewGuid();
            var sequence = new MockSequence();

            var expectedException =
                new SigningRequestCoordinationDependencyException(
                    message: "Signing request coordination dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.signingSessionOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveParticipantsAsync(
                    someTenantId, someSigningSessionId, randomCancellationToken))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<List<Participant>> retrieveParticipantsTask =
                this.signingRequestCoordinationService.RetrieveParticipantsAsync(
                    someTenantId, someSigningSessionId, randomCancellationToken);

            SigningRequestCoordinationDependencyException actualException =
                await Assert.ThrowsAsync<SigningRequestCoordinationDependencyException>(
                    retrieveParticipantsTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingSessionOrchestrationServiceMock.Verify(service =>
                service.RetrieveParticipantsAsync(
                    someTenantId, someSigningSessionId, randomCancellationToken),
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
                service.RetrieveParticipantsAsync(
                    someTenantId, someSigningSessionId, randomCancellationToken))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<List<Participant>> retrieveParticipantsTask =
                this.signingRequestCoordinationService.RetrieveParticipantsAsync(
                    someTenantId, someSigningSessionId, randomCancellationToken);

            SigningRequestCoordinationServiceException actualException =
                await Assert.ThrowsAsync<SigningRequestCoordinationServiceException>(
                    retrieveParticipantsTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingSessionOrchestrationServiceMock.Verify(service =>
                service.RetrieveParticipantsAsync(
                    someTenantId, someSigningSessionId, randomCancellationToken),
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
            var sequence = new MockSequence();
            var operationCanceledException = new OperationCanceledException();
            OperationCanceledException expectedException = operationCanceledException;

            this.signingSessionOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveParticipantsAsync(
                    someTenantId, someSigningSessionId, inputCancellationToken))
                    .Callback(cancellationTokenSource.Cancel)
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<List<Participant>> retrieveParticipantsTask =
                this.signingRequestCoordinationService.RetrieveParticipantsAsync(
                    someTenantId, someSigningSessionId, inputCancellationToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    retrieveParticipantsTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);

            this.signingSessionOrchestrationServiceMock.Verify(service =>
                service.RetrieveParticipantsAsync(
                    someTenantId, someSigningSessionId, inputCancellationToken),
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
            var sequence = new MockSequence();

            // when
            ValueTask<List<Participant>> retrieveParticipantsTask =
                this.signingRequestCoordinationService.RetrieveParticipantsAsync(
                    someTenantId, someSigningSessionId, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                retrieveParticipantsTask.AsTask);

            VerifyNoOtherCalls();
        }
    }
}
