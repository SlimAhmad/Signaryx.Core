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
using Signaryx.Core.Models.Services.Foundations.SigningSessions.Exceptions;
using Signaryx.Core.Models.Services.Processings.SigningSessions.Exceptions;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Services.Processings.SigningSessions
{
    public partial class SigningSessionProcessingServiceTests
    {
        [Theory]
        [MemberData(nameof(DependencyValidationExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyValidationExceptionOnEnsureIfDependencyIsInvalidAndLogItAsync(
            Xeption dependencyValidationException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningSession someSigningSession = CreateRandomSigningSession();

            var expectedException =
                new SigningSessionProcessingDependencyValidationException(
                    message: "Signing session processing dependency validation error occurred, "
                        + "fix the errors and try again.",
                    innerException: dependencyValidationException.InnerException as Xeption);

            this.signingSessionServiceMock.Setup(service =>
                service.AddSigningSessionAsync(someSigningSession, randomCancellationToken))
                    .ThrowsAsync(dependencyValidationException);

            // when
            ValueTask<SigningSession> ensureSigningSessionTask =
                this.signingSessionProcessingService.EnsureSigningSessionAsync(
                    someSigningSession, randomCancellationToken);

            SigningSessionProcessingDependencyValidationException actualException =
                await Assert.ThrowsAsync<SigningSessionProcessingDependencyValidationException>(
                    ensureSigningSessionTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingSessionServiceMock.Verify(service =>
                service.AddSigningSessionAsync(someSigningSession, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyExceptionOnEnsureIfDependencyErrorOccursAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningSession someSigningSession = CreateRandomSigningSession();

            var expectedException =
                new SigningSessionProcessingDependencyException(
                    message: "Signing session processing dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.signingSessionServiceMock.Setup(service =>
                service.AddSigningSessionAsync(someSigningSession, randomCancellationToken))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<SigningSession> ensureSigningSessionTask =
                this.signingSessionProcessingService.EnsureSigningSessionAsync(
                    someSigningSession, randomCancellationToken);

            SigningSessionProcessingDependencyException actualException =
                await Assert.ThrowsAsync<SigningSessionProcessingDependencyException>(
                    ensureSigningSessionTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingSessionServiceMock.Verify(service =>
                service.AddSigningSessionAsync(someSigningSession, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnEnsureIfExceptionOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningSession someSigningSession = CreateRandomSigningSession();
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
                service.AddSigningSessionAsync(someSigningSession, randomCancellationToken))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<SigningSession> ensureSigningSessionTask =
                this.signingSessionProcessingService.EnsureSigningSessionAsync(
                    someSigningSession, randomCancellationToken);

            SigningSessionProcessingServiceException actualException =
                await Assert.ThrowsAsync<SigningSessionProcessingServiceException>(
                    ensureSigningSessionTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingSessionServiceMock.Verify(service =>
                service.AddSigningSessionAsync(someSigningSession, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRethrowOperationCanceledExceptionOnEnsureIfCanceledAsync()
        {
            // given
            using var cancellationTokenSource = new CancellationTokenSource();
            CancellationToken inputCancellationToken = cancellationTokenSource.Token;
            SigningSession someSigningSession = CreateRandomSigningSession();
            var operationCanceledException = new OperationCanceledException();
            OperationCanceledException expectedException = operationCanceledException;

            this.signingSessionServiceMock.Setup(service =>
                service.AddSigningSessionAsync(someSigningSession, inputCancellationToken))
                    .Callback(cancellationTokenSource.Cancel)
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<SigningSession> ensureSigningSessionTask =
                this.signingSessionProcessingService.EnsureSigningSessionAsync(
                    someSigningSession, inputCancellationToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    ensureSigningSessionTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);

            this.signingSessionServiceMock.Verify(service =>
                service.AddSigningSessionAsync(someSigningSession, inputCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnEnsureIfAlreadyCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);
            SigningSession someSigningSession = CreateRandomSigningSession();

            // when
            ValueTask<SigningSession> ensureSigningSessionTask =
                this.signingSessionProcessingService.EnsureSigningSessionAsync(
                    someSigningSession, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                ensureSigningSessionTask.AsTask);

            VerifyNoOtherCalls();
        }
    }
}
