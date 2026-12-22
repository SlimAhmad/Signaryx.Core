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
        public async Task ShouldThrowDependencyValidationExceptionOnRetrieveByIdIfDependencyIsInvalidAndLogItAsync(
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
            ValueTask<SigningSession> retrieveSigningSessionTask =
                this.signingSessionProcessingService.RetrieveSigningSessionByIdAsync(
                    someSigningSessionId, randomCancellationToken);

            SigningSessionProcessingDependencyValidationException actualException =
                await Assert.ThrowsAsync<SigningSessionProcessingDependencyValidationException>(
                    retrieveSigningSessionTask.AsTask);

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
        public async Task ShouldThrowDependencyExceptionOnRetrieveByIdIfDependencyErrorOccursAndLogItAsync(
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
            ValueTask<SigningSession> retrieveSigningSessionTask =
                this.signingSessionProcessingService.RetrieveSigningSessionByIdAsync(
                    someSigningSessionId, randomCancellationToken);

            SigningSessionProcessingDependencyException actualException =
                await Assert.ThrowsAsync<SigningSessionProcessingDependencyException>(
                    retrieveSigningSessionTask.AsTask);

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
        public async Task ShouldThrowServiceExceptionOnRetrieveByIdIfExceptionOccursAndLogItAsync()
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
            ValueTask<SigningSession> retrieveSigningSessionTask =
                this.signingSessionProcessingService.RetrieveSigningSessionByIdAsync(
                    someSigningSessionId, randomCancellationToken);

            SigningSessionProcessingServiceException actualException =
                await Assert.ThrowsAsync<SigningSessionProcessingServiceException>(
                    retrieveSigningSessionTask.AsTask);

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
        public async Task ShouldRethrowOperationCanceledExceptionOnRetrieveByIdIfCanceledAsync()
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
            ValueTask<SigningSession> retrieveSigningSessionTask =
                this.signingSessionProcessingService.RetrieveSigningSessionByIdAsync(
                    someSigningSessionId, inputCancellationToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    retrieveSigningSessionTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);

            this.signingSessionServiceMock.Verify(service =>
                service.RetrieveSigningSessionByIdAsync(someSigningSessionId, inputCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnRetrieveByIdIfAlreadyCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);
            Guid someSigningSessionId = Guid.NewGuid();

            // when
            ValueTask<SigningSession> retrieveSigningSessionTask =
                this.signingSessionProcessingService.RetrieveSigningSessionByIdAsync(
                    someSigningSessionId, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                retrieveSigningSessionTask.AsTask);

            VerifyNoOtherCalls();
        }
    }
}
