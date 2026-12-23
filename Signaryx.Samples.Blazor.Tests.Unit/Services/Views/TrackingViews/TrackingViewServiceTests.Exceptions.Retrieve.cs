// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Samples.Blazor.Models.Views.AgreementViews;
using Signaryx.Samples.Blazor.Models.Views.TrackingViews;
using Signaryx.Samples.Blazor.Models.Views.TrackingViews.Exceptions;
using Xeptions;

namespace Signaryx.Samples.Blazor.Tests.Unit.Services.Views.TrackingViews
{
    public partial class TrackingViewServiceTests
    {
        [Theory]
        [MemberData(nameof(ValidationExceptions))]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfClientRefusesAndLogItAsync(
            Xeption validationException)
        {
            // given
            AgreementView someAgreementView = CreateAgreementView();

            var expectedTrackingViewValidationException =
                new TrackingViewValidationException(
                    message: "Tracking view validation error occurred, fix the errors and try again.",
                    innerException: validationException.InnerException as Xeption);

            this.signaryxBrokerMock.Setup(broker =>
                broker.RetrieveSigningSessionByIdAsync(
                    It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
                        .ThrowsAsync(validationException);

            // when
            ValueTask<TrackingView> retrieveTrackingViewTask =
                this.trackingViewService.RetrieveTrackingViewAsync(
                    someAgreementView, TestContext.Current.CancellationToken);

            TrackingViewValidationException actualTrackingViewValidationException =
                await Assert.ThrowsAsync<TrackingViewValidationException>(
                    retrieveTrackingViewTask.AsTask);

            // then
            actualTrackingViewValidationException.SameExceptionAs(
                expectedTrackingViewValidationException)
                    .Should().BeTrue();

            this.signaryxBrokerMock.Verify(broker =>
                broker.RetrieveSigningSessionByIdAsync(
                    It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
                        Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(expectedTrackingViewValidationException))),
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
            AgreementView someAgreementView = CreateAgreementView();

            var expectedTrackingViewDependencyException =
                new TrackingViewDependencyException(
                    message: "Tracking view dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.signaryxBrokerMock.Setup(broker =>
                broker.RetrieveSigningSessionByIdAsync(
                    It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
                        .ThrowsAsync(dependencyException);

            // when
            ValueTask<TrackingView> retrieveTrackingViewTask =
                this.trackingViewService.RetrieveTrackingViewAsync(
                    someAgreementView, TestContext.Current.CancellationToken);

            TrackingViewDependencyException actualTrackingViewDependencyException =
                await Assert.ThrowsAsync<TrackingViewDependencyException>(
                    retrieveTrackingViewTask.AsTask);

            // then
            actualTrackingViewDependencyException.SameExceptionAs(
                expectedTrackingViewDependencyException)
                    .Should().BeTrue();

            this.signaryxBrokerMock.Verify(broker =>
                broker.RetrieveSigningSessionByIdAsync(
                    It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
                        Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(expectedTrackingViewDependencyException))),
                    Times.Once);

            this.signaryxBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRetrieveIfServiceErrorOccursAndLogItAsync()
        {
            // given
            AgreementView someAgreementView = CreateAgreementView();
            var serviceException = new Exception(GetRandomString());

            var failedTrackingViewServiceException =
                new FailedTrackingViewServiceException(
                    message: "Failed tracking view service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedTrackingViewServiceException =
                new TrackingViewServiceException(
                    message: "Tracking view service error occurred, contact support.",
                    innerException: failedTrackingViewServiceException);

            this.signaryxBrokerMock.Setup(broker =>
                broker.RetrieveSigningSessionByIdAsync(
                    It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
                        .ThrowsAsync(serviceException);

            // when
            ValueTask<TrackingView> retrieveTrackingViewTask =
                this.trackingViewService.RetrieveTrackingViewAsync(
                    someAgreementView, TestContext.Current.CancellationToken);

            TrackingViewServiceException actualTrackingViewServiceException =
                await Assert.ThrowsAsync<TrackingViewServiceException>(
                    retrieveTrackingViewTask.AsTask);

            // then
            actualTrackingViewServiceException.SameExceptionAs(
                expectedTrackingViewServiceException)
                    .Should().BeTrue();

            this.signaryxBrokerMock.Verify(broker =>
                broker.RetrieveSigningSessionByIdAsync(
                    It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
                        Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(expectedTrackingViewServiceException))),
                    Times.Once);

            this.signaryxBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
