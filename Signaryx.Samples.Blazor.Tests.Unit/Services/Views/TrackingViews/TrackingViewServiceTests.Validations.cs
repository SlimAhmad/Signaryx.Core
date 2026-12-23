// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Samples.Blazor.Models.Views.TrackingViews.Exceptions;
using Xeptions;

namespace Signaryx.Samples.Blazor.Tests.Unit.Services.Views.TrackingViews
{
    public partial class TrackingViewServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionIfAgreementViewIsNullAndLogItAsync()
        {
            // given
            var expectedTrackingViewValidationException =
                new TrackingViewValidationException(
                    message: "Tracking view validation error occurred, fix the errors and try again.",
                    innerException: new InvalidTrackingViewException(message: "Agreement is null."));

            Func<Task>[] actions =
            [
                async () => await this.trackingViewService.RetrieveTrackingViewAsync(agreementView: null),
                async () => await this.trackingViewService.RemindSignersAsync(agreementView: null),
                async () => await this.trackingViewService.CancelAgreementAsync(agreementView: null)
            ];

            foreach (Func<Task> action in actions)
            {
                // when
                TrackingViewValidationException actualTrackingViewValidationException =
                    await Assert.ThrowsAsync<TrackingViewValidationException>(action);

                // then
                actualTrackingViewValidationException.SameExceptionAs(expectedTrackingViewValidationException)
                    .Should().BeTrue();
            }

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(expectedTrackingViewValidationException))),
                    Times.Exactly(actions.Length));

            this.loggingBrokerMock.VerifyNoOtherCalls();
            this.signaryxBrokerMock.VerifyNoOtherCalls();
        }
    }
}
