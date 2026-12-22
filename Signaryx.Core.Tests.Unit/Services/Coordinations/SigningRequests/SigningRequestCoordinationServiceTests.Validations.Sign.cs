// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Core.Models.Services.Coordinations.SigningRequests.Exceptions;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;

namespace Signaryx.Core.Tests.Unit.Services.Coordinations.SigningRequests
{
    public partial class SigningRequestCoordinationServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnSignIfSigningActionIsNullAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            byte[] someImage = GetRandomImage();
            SigningAction nullSigningAction = null;

            var nullSigningRequestCoordinationException =
                new NullSigningRequestCoordinationException(
                    message: "Signing action is null.");

            var expectedException =
                new SigningRequestCoordinationValidationException(
                    message: "Signing request coordination validation error occurred, fix the errors and try again.",
                    innerException: nullSigningRequestCoordinationException);

            // when
            ValueTask<SigningSession> signDocumentTask =
                this.signingRequestCoordinationService.SignDocumentAsync(
                    nullSigningAction, someImage, randomCancellationToken);

            SigningRequestCoordinationValidationException actualException =
                await Assert.ThrowsAsync<SigningRequestCoordinationValidationException>(
                    signDocumentTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
