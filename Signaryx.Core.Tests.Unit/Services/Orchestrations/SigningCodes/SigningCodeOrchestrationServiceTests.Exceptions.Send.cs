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
using Signaryx.Core.Models.Services.Orchestrations.SigningCodes.Exceptions;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Services.Orchestrations.SigningCodes
{
    public partial class SigningCodeOrchestrationServiceTests
    {
        [Theory]
        [MemberData(nameof(DependencyValidationExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyValidationExceptionOnSendIfDependencyIsInvalidAndLogItAsync(
            Xeption dependencyValidationException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Participant someParticipant = CreateRandomParticipant();

            var expectedException =
                new SigningCodeOrchestrationDependencyValidationException(
                    message: "Signing code orchestration dependency validation error occurred, "
                        + "fix the errors and try again.",
                    innerException: dependencyValidationException.InnerException as Xeption);

            this.signingCodeServiceMock.Setup(service =>
                service.RetrieveSigningCodesByParticipantIdAsync(someParticipant.Id, randomCancellationToken))
                    .ThrowsAsync(dependencyValidationException);

            // when
            ValueTask<DateTimeOffset> sendSigningCodeTask =
                this.signingCodeOrchestrationService.SendSigningCodeAsync(
                    someParticipant, randomCancellationToken);

            SigningCodeOrchestrationDependencyValidationException actualException =
                await Assert.ThrowsAsync<SigningCodeOrchestrationDependencyValidationException>(
                    sendSigningCodeTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingCodeServiceMock.Verify(service =>
                service.RetrieveSigningCodesByParticipantIdAsync(someParticipant.Id, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyExceptionOnSendIfDependencyErrorOccursAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Participant someParticipant = CreateRandomParticipant();

            var expectedException =
                new SigningCodeOrchestrationDependencyException(
                    message: "Signing code orchestration dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.signingCodeServiceMock.Setup(service =>
                service.RetrieveSigningCodesByParticipantIdAsync(someParticipant.Id, randomCancellationToken))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<DateTimeOffset> sendSigningCodeTask =
                this.signingCodeOrchestrationService.SendSigningCodeAsync(
                    someParticipant, randomCancellationToken);

            SigningCodeOrchestrationDependencyException actualException =
                await Assert.ThrowsAsync<SigningCodeOrchestrationDependencyException>(
                    sendSigningCodeTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingCodeServiceMock.Verify(service =>
                service.RetrieveSigningCodesByParticipantIdAsync(someParticipant.Id, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnSendIfExceptionOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Participant someParticipant = CreateRandomParticipant();
            var serviceException = new Exception(message: GetRandomString());
            serviceException.Data.Add("ErrorCode", new List<string> { "ServiceException" });

            var failedSigningCodeOrchestrationServiceException =
                new FailedSigningCodeOrchestrationServiceException(
                    message: "Failed signing code orchestration service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedException =
                new SigningCodeOrchestrationServiceException(
                    message: "Signing code orchestration service error occurred, contact support.",
                    innerException: failedSigningCodeOrchestrationServiceException);

            this.signingCodeServiceMock.Setup(service =>
                service.RetrieveSigningCodesByParticipantIdAsync(someParticipant.Id, randomCancellationToken))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<DateTimeOffset> sendSigningCodeTask =
                this.signingCodeOrchestrationService.SendSigningCodeAsync(
                    someParticipant, randomCancellationToken);

            SigningCodeOrchestrationServiceException actualException =
                await Assert.ThrowsAsync<SigningCodeOrchestrationServiceException>(
                    sendSigningCodeTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingCodeServiceMock.Verify(service =>
                service.RetrieveSigningCodesByParticipantIdAsync(someParticipant.Id, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRethrowOperationCanceledExceptionOnSendIfCanceledAsync()
        {
            // given
            using var cancellationTokenSource = new CancellationTokenSource();
            CancellationToken inputCancellationToken = cancellationTokenSource.Token;
            Participant someParticipant = CreateRandomParticipant();
            var operationCanceledException = new OperationCanceledException();
            OperationCanceledException expectedException = operationCanceledException;

            this.signingCodeServiceMock.Setup(service =>
                service.RetrieveSigningCodesByParticipantIdAsync(someParticipant.Id, inputCancellationToken))
                    .Callback(cancellationTokenSource.Cancel)
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<DateTimeOffset> sendSigningCodeTask =
                this.signingCodeOrchestrationService.SendSigningCodeAsync(
                    someParticipant, inputCancellationToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    sendSigningCodeTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);

            this.signingCodeServiceMock.Verify(service =>
                service.RetrieveSigningCodesByParticipantIdAsync(someParticipant.Id, inputCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnSendIfAlreadyCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);
            Participant someParticipant = CreateRandomParticipant();

            // when
            ValueTask<DateTimeOffset> sendSigningCodeTask =
                this.signingCodeOrchestrationService.SendSigningCodeAsync(
                    someParticipant, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                sendSigningCodeTask.AsTask);

            VerifyNoOtherCalls();
        }
    }
}
