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
using Signaryx.Core.Models.Services.Coordinations.SigningCodes.Exceptions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Services.Coordinations.SigningCodes
{
    public partial class SigningCodeCoordinationServiceTests
    {
        [Theory]
        [MemberData(nameof(DependencyValidationExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyValidationExceptionOnSendIfDependencyIsInvalidAndLogItAsync(
            Xeption dependencyValidationException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningAction someAction = CreateRandomSigningAction();

            var expectedException =
                new SigningCodeCoordinationDependencyValidationException(
                    message: "Signing code coordination dependency validation error occurred, "
                        + "fix the errors and try again.",
                    innerException: dependencyValidationException.InnerException as Xeption);

            this.signingSessionOrchestrationServiceMock.Setup(service =>
                service.RetrieveSignerAsync(someAction, randomCancellationToken))
                    .ThrowsAsync(dependencyValidationException);

            // when
            ValueTask<DateTimeOffset> sendSigningCodeTask =
                this.signingCodeCoordinationService.SendSigningCodeAsync(
                    someAction, randomCancellationToken);

            SigningCodeCoordinationDependencyValidationException actualException =
                await Assert.ThrowsAsync<SigningCodeCoordinationDependencyValidationException>(
                    sendSigningCodeTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingSessionOrchestrationServiceMock.Verify(service =>
                service.RetrieveSignerAsync(someAction, randomCancellationToken),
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

            SigningAction someAction = CreateRandomSigningAction();

            var expectedException =
                new SigningCodeCoordinationDependencyException(
                    message: "Signing code coordination dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.signingSessionOrchestrationServiceMock.Setup(service =>
                service.RetrieveSignerAsync(someAction, randomCancellationToken))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<DateTimeOffset> sendSigningCodeTask =
                this.signingCodeCoordinationService.SendSigningCodeAsync(
                    someAction, randomCancellationToken);

            SigningCodeCoordinationDependencyException actualException =
                await Assert.ThrowsAsync<SigningCodeCoordinationDependencyException>(
                    sendSigningCodeTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingSessionOrchestrationServiceMock.Verify(service =>
                service.RetrieveSignerAsync(someAction, randomCancellationToken),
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

            SigningAction someAction = CreateRandomSigningAction();
            var serviceException = new Exception(message: GetRandomString());
            serviceException.Data.Add("ErrorCode", new List<string> { "ServiceException" });

            var failedSigningCodeCoordinationServiceException =
                new FailedSigningCodeCoordinationServiceException(
                    message: "Failed signing code coordination service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedException =
                new SigningCodeCoordinationServiceException(
                    message: "Signing code coordination service error occurred, contact support.",
                    innerException: failedSigningCodeCoordinationServiceException);

            this.signingSessionOrchestrationServiceMock.Setup(service =>
                service.RetrieveSignerAsync(someAction, randomCancellationToken))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<DateTimeOffset> sendSigningCodeTask =
                this.signingCodeCoordinationService.SendSigningCodeAsync(
                    someAction, randomCancellationToken);

            SigningCodeCoordinationServiceException actualException =
                await Assert.ThrowsAsync<SigningCodeCoordinationServiceException>(
                    sendSigningCodeTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingSessionOrchestrationServiceMock.Verify(service =>
                service.RetrieveSignerAsync(someAction, randomCancellationToken),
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
            SigningAction someAction = CreateRandomSigningAction();
            var operationCanceledException = new OperationCanceledException();
            OperationCanceledException expectedException = operationCanceledException;

            this.signingSessionOrchestrationServiceMock.Setup(service =>
                service.RetrieveSignerAsync(someAction, inputCancellationToken))
                    .Callback(cancellationTokenSource.Cancel)
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<DateTimeOffset> sendSigningCodeTask =
                this.signingCodeCoordinationService.SendSigningCodeAsync(
                    someAction, inputCancellationToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    sendSigningCodeTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);

            this.signingSessionOrchestrationServiceMock.Verify(service =>
                service.RetrieveSignerAsync(someAction, inputCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnSendIfAlreadyCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);
            SigningAction someAction = CreateRandomSigningAction();

            // when
            ValueTask<DateTimeOffset> sendSigningCodeTask =
                this.signingCodeCoordinationService.SendSigningCodeAsync(
                    someAction, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                sendSigningCodeTask.AsTask);

            VerifyNoOtherCalls();
        }
    }
}
