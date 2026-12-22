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
using Signaryx.Core.Models.Services.Processings.SigningSessions.Exceptions;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Services.Processings.SigningSessions
{
    public partial class SigningSessionProcessingServiceTests
    {
        [Theory]
        [MemberData(nameof(DependencyValidationExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyValidationExceptionOnChangeStatusIfDependencyIsInvalidAndLogItAsync(
            Xeption dependencyValidationException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someSigningSessionId = Guid.NewGuid();

            var expectedException =
                new SigningSessionProcessingDependencyValidationException(
                    message: "Signing session processing dependency validation error occurred, "
                        + "fix the errors and try again.",
                    innerException: dependencyValidationException.InnerException as Xeption);

            this.signingSessionServiceMock.Setup(service =>
                service.RetrieveSigningSessionByIdAsync(someSigningSessionId, randomCancellationToken))
                    .ThrowsAsync(dependencyValidationException);

            // when
            ValueTask<SigningSession> changeStatusTask =
                this.signingSessionProcessingService.ChangeSigningSessionStatusAsync(
                    someSigningSessionId, SigningSessionStatus.InProgress, randomCancellationToken);

            SigningSessionProcessingDependencyValidationException actualException =
                await Assert.ThrowsAsync<SigningSessionProcessingDependencyValidationException>(
                    changeStatusTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingSessionServiceMock.Verify(service =>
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
        public async Task ShouldThrowDependencyExceptionOnChangeStatusIfDependencyErrorOccursAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someSigningSessionId = Guid.NewGuid();

            var expectedException =
                new SigningSessionProcessingDependencyException(
                    message: "Signing session processing dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.signingSessionServiceMock.Setup(service =>
                service.RetrieveSigningSessionByIdAsync(someSigningSessionId, randomCancellationToken))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<SigningSession> changeStatusTask =
                this.signingSessionProcessingService.ChangeSigningSessionStatusAsync(
                    someSigningSessionId, SigningSessionStatus.InProgress, randomCancellationToken);

            SigningSessionProcessingDependencyException actualException =
                await Assert.ThrowsAsync<SigningSessionProcessingDependencyException>(
                    changeStatusTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingSessionServiceMock.Verify(service =>
                service.RetrieveSigningSessionByIdAsync(someSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnChangeStatusIfExceptionOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someSigningSessionId = Guid.NewGuid();
            var serviceException = new Exception(message: GetRandomString());
            serviceException.Data.Add("ErrorCode", new List<string> { "ServiceException" });

            var failedSigningSessionProcessingServiceException =
                new FailedSigningSessionProcessingServiceException(
                    message: "Failed signing session processing service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedException =
                new SigningSessionProcessingServiceException(
                    message: "Signing session processing service error occurred, contact support.",
                    innerException: failedSigningSessionProcessingServiceException);

            this.signingSessionServiceMock.Setup(service =>
                service.RetrieveSigningSessionByIdAsync(someSigningSessionId, randomCancellationToken))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<SigningSession> changeStatusTask =
                this.signingSessionProcessingService.ChangeSigningSessionStatusAsync(
                    someSigningSessionId, SigningSessionStatus.InProgress, randomCancellationToken);

            SigningSessionProcessingServiceException actualException =
                await Assert.ThrowsAsync<SigningSessionProcessingServiceException>(
                    changeStatusTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingSessionServiceMock.Verify(service =>
                service.RetrieveSigningSessionByIdAsync(someSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRethrowOperationCanceledExceptionOnChangeStatusIfCanceledAsync()
        {
            // given
            using var cancellationTokenSource = new CancellationTokenSource();
            CancellationToken inputCancellationToken = cancellationTokenSource.Token;
            Guid someSigningSessionId = Guid.NewGuid();
            var operationCanceledException = new OperationCanceledException();
            OperationCanceledException expectedException = operationCanceledException;

            this.signingSessionServiceMock.Setup(service =>
                service.RetrieveSigningSessionByIdAsync(someSigningSessionId, inputCancellationToken))
                    .Callback(cancellationTokenSource.Cancel)
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<SigningSession> changeStatusTask =
                this.signingSessionProcessingService.ChangeSigningSessionStatusAsync(
                    someSigningSessionId, SigningSessionStatus.InProgress, inputCancellationToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    changeStatusTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);

            this.signingSessionServiceMock.Verify(service =>
                service.RetrieveSigningSessionByIdAsync(someSigningSessionId, inputCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnChangeStatusIfAlreadyCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);
            Guid someSigningSessionId = Guid.NewGuid();

            // when
            ValueTask<SigningSession> changeStatusTask =
                this.signingSessionProcessingService.ChangeSigningSessionStatusAsync(
                    someSigningSessionId, SigningSessionStatus.InProgress, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                changeStatusTask.AsTask);

            VerifyNoOtherCalls();
        }
    }
}
