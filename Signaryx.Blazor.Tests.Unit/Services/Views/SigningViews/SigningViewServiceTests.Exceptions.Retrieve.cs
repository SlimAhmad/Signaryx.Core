// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Blazor.Models.Views.SigningViews;
using Signaryx.Blazor.Models.Views.SigningViews.Exceptions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;
using Xeptions;

namespace Signaryx.Blazor.Tests.Unit.Services.Views.SigningViews
{
    public partial class SigningViewServiceTests
    {
        [Theory]
        [MemberData(nameof(ValidationExceptions))]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfClientRefusesAndLogItAsync(
            Xeption validationException)
        {
            // given
            SigningAction someSigningAction = CreateSigningAction();

            var expectedSigningViewValidationException =
                new SigningViewValidationException(
                    message: "Signing view validation error occurred, fix the errors and try again.",
                    innerException: validationException.InnerException as Xeption);

            this.signaryxBrokerMock.Setup(broker =>
                broker.RetrieveSigningSessionByIdAsync(
                    It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
                    .ThrowsAsync(validationException);

            // when
            ValueTask<SigningView> retrieveSigningViewTask =
                this.signingViewService.RetrieveSigningViewAsync(
                    someSigningAction, TestContext.Current.CancellationToken);

            SigningViewValidationException actualSigningViewValidationException =
                await Assert.ThrowsAsync<SigningViewValidationException>(retrieveSigningViewTask.AsTask);

            // then
            actualSigningViewValidationException.SameExceptionAs(expectedSigningViewValidationException)
                .Should().BeTrue();

            this.signaryxBrokerMock.Verify(broker =>
                broker.RetrieveSigningSessionByIdAsync(
                    It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(expectedSigningViewValidationException))),
                    Times.Once);

            this.signaryxBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfClientFailsAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            SigningAction someSigningAction = CreateSigningAction();

            var expectedSigningViewDependencyException =
                new SigningViewDependencyException(
                    message: "Signing view dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.signaryxBrokerMock.Setup(broker =>
                broker.RetrieveSigningSessionByIdAsync(
                    It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<SigningView> retrieveSigningViewTask =
                this.signingViewService.RetrieveSigningViewAsync(
                    someSigningAction, TestContext.Current.CancellationToken);

            SigningViewDependencyException actualSigningViewDependencyException =
                await Assert.ThrowsAsync<SigningViewDependencyException>(retrieveSigningViewTask.AsTask);

            // then
            actualSigningViewDependencyException.SameExceptionAs(expectedSigningViewDependencyException)
                .Should().BeTrue();

            this.signaryxBrokerMock.Verify(broker =>
                broker.RetrieveSigningSessionByIdAsync(
                    It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(expectedSigningViewDependencyException))),
                    Times.Once);

            this.signaryxBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRetrieveIfServiceErrorOccursAndLogItAsync()
        {
            // given
            SigningAction someSigningAction = CreateSigningAction();
            var serviceException = new Exception(GetRandomString());

            var failedSigningViewServiceException =
                new FailedSigningViewServiceException(
                    message: "Failed signing view service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedSigningViewServiceException =
                new SigningViewServiceException(
                    message: "Signing view service error occurred, contact support.",
                    innerException: failedSigningViewServiceException);

            this.signaryxBrokerMock.Setup(broker =>
                broker.RetrieveSigningSessionByIdAsync(
                    It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<SigningView> retrieveSigningViewTask =
                this.signingViewService.RetrieveSigningViewAsync(
                    someSigningAction, TestContext.Current.CancellationToken);

            SigningViewServiceException actualSigningViewServiceException =
                await Assert.ThrowsAsync<SigningViewServiceException>(retrieveSigningViewTask.AsTask);

            // then
            actualSigningViewServiceException.SameExceptionAs(expectedSigningViewServiceException)
                .Should().BeTrue();

            this.signaryxBrokerMock.Verify(broker =>
                broker.RetrieveSigningSessionByIdAsync(
                    It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(expectedSigningViewServiceException))),
                    Times.Once);

            this.signaryxBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnRetrieveIfCancellationIsRequestedAsync()
        {
            // given
            SigningAction someSigningAction = CreateSigningAction();
            using var cancellationTokenSource = new CancellationTokenSource();
            await cancellationTokenSource.CancelAsync();

            this.signaryxBrokerMock.Setup(broker =>
                broker.RetrieveSigningSessionByIdAsync(
                    It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
                    .ThrowsAsync(new OperationCanceledException());

            // when
            ValueTask<SigningView> retrieveSigningViewTask =
                this.signingViewService.RetrieveSigningViewAsync(someSigningAction, cancellationTokenSource.Token);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(retrieveSigningViewTask.AsTask);
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
