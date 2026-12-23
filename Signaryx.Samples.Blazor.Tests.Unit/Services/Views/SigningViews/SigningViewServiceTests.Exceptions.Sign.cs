// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;
using Signaryx.Samples.Blazor.Models.Views.SigningViews;
using Signaryx.Samples.Blazor.Models.Views.SigningViews.Exceptions;
using Xeptions;

namespace Signaryx.Samples.Blazor.Tests.Unit.Services.Views.SigningViews
{
    public partial class SigningViewServiceTests
    {
        [Theory]
        [MemberData(nameof(ValidationExceptions))]
        public async Task ShouldThrowValidationExceptionOnSignIfClientRefusesAndLogItAsync(
            Xeption validationException)
        {
            // given
            SigningView someSigningView = CreateSigningView();

            var expectedSigningViewValidationException =
                new SigningViewValidationException(
                    message: "Signing view validation error occurred, fix the errors and try again.",
                    innerException: validationException.InnerException as Xeption);

            this.signaryxBrokerMock.Setup(broker =>
                broker.SignDocumentAsync(
                    It.IsAny<SigningAction>(), It.IsAny<byte[]>(), It.IsAny<CancellationToken>()))
                        .ThrowsAsync(validationException);

            // when
            ValueTask<SigningSessionStatus> signTask =
                this.signingViewService.SignAsync(
                    someSigningView, TestContext.Current.CancellationToken);

            SigningViewValidationException actualSigningViewValidationException =
                await Assert.ThrowsAsync<SigningViewValidationException>(
                    signTask.AsTask);

            // then
            actualSigningViewValidationException.SameExceptionAs(
                expectedSigningViewValidationException)
                    .Should().BeTrue();

            this.signaryxBrokerMock.Verify(broker =>
                broker.SignDocumentAsync(
                    It.IsAny<SigningAction>(), It.IsAny<byte[]>(), It.IsAny<CancellationToken>()),
                        Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(expectedSigningViewValidationException))),
                    Times.Once);

            this.signaryxBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionOnSignIfClientFailsAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            SigningView someSigningView = CreateSigningView();

            var expectedSigningViewDependencyException =
                new SigningViewDependencyException(
                    message: "Signing view dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.signaryxBrokerMock.Setup(broker =>
                broker.SignDocumentAsync(
                    It.IsAny<SigningAction>(), It.IsAny<byte[]>(), It.IsAny<CancellationToken>()))
                        .ThrowsAsync(dependencyException);

            // when
            ValueTask<SigningSessionStatus> signTask =
                this.signingViewService.SignAsync(
                    someSigningView, TestContext.Current.CancellationToken);

            SigningViewDependencyException actualSigningViewDependencyException =
                await Assert.ThrowsAsync<SigningViewDependencyException>(
                    signTask.AsTask);

            // then
            actualSigningViewDependencyException.SameExceptionAs(
                expectedSigningViewDependencyException)
                    .Should().BeTrue();

            this.signaryxBrokerMock.Verify(broker =>
                broker.SignDocumentAsync(
                    It.IsAny<SigningAction>(), It.IsAny<byte[]>(), It.IsAny<CancellationToken>()),
                        Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(expectedSigningViewDependencyException))),
                    Times.Once);

            this.signaryxBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnSignIfServiceErrorOccursAndLogItAsync()
        {
            // given
            SigningView someSigningView = CreateSigningView();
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
                broker.SignDocumentAsync(
                    It.IsAny<SigningAction>(), It.IsAny<byte[]>(), It.IsAny<CancellationToken>()))
                        .ThrowsAsync(serviceException);

            // when
            ValueTask<SigningSessionStatus> signTask =
                this.signingViewService.SignAsync(
                    someSigningView, TestContext.Current.CancellationToken);

            SigningViewServiceException actualSigningViewServiceException =
                await Assert.ThrowsAsync<SigningViewServiceException>(
                    signTask.AsTask);

            // then
            actualSigningViewServiceException.SameExceptionAs(
                expectedSigningViewServiceException)
                    .Should().BeTrue();

            this.signaryxBrokerMock.Verify(broker =>
                broker.SignDocumentAsync(
                    It.IsAny<SigningAction>(), It.IsAny<byte[]>(), It.IsAny<CancellationToken>()),
                        Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(expectedSigningViewServiceException))),
                    Times.Once);

            this.signaryxBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
