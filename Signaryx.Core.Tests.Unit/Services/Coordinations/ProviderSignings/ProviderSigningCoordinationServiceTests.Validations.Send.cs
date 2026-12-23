// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Core.Models.Services.Coordinations.ProviderSignings.Exceptions;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;

namespace Signaryx.Core.Tests.Unit.Services.Coordinations.ProviderSignings
{
    public partial class ProviderSigningCoordinationServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnSendIfSigningActionIsNullAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningAction nullSigningAction = null;

            var nullProviderSigningCoordinationException =
                new NullProviderSigningCoordinationException(
                    message: "Signing action is null.");

            var expectedException =
                new ProviderSigningCoordinationValidationException(
                    message: "Provider signing coordination validation error occurred, fix the errors and try again.",
                    innerException: nullProviderSigningCoordinationException);

            // when
            ValueTask<SigningSession> sendSigningSessionTask =
                this.providerSigningCoordinationService.SendSigningSessionAsync(
                    nullSigningAction, randomCancellationToken);

            ProviderSigningCoordinationValidationException actualException =
                await Assert.ThrowsAsync<ProviderSigningCoordinationValidationException>(
                    sendSigningSessionTask.AsTask);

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
