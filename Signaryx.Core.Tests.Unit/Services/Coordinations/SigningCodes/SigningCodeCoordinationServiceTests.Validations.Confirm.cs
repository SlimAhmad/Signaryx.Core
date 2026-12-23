// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Core.Models.Services.Coordinations.SigningCodes.Exceptions;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;

namespace Signaryx.Core.Tests.Unit.Services.Coordinations.SigningCodes
{
    public partial class SigningCodeCoordinationServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnConfirmIfSigningActionIsNullAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            string someCode = GetRandomString();
            SigningAction nullSigningAction = null;

            var nullSigningCodeCoordinationException =
                new NullSigningCodeCoordinationException(
                    message: "Signing action is null.");

            var expectedException =
                new SigningCodeCoordinationValidationException(
                    message: "Signing code coordination validation error occurred, fix the errors and try again.",
                    innerException: nullSigningCodeCoordinationException);

            // when
            ValueTask<Participant> confirmSigningCodeTask =
                this.signingCodeCoordinationService.ConfirmSigningCodeAsync(
                    nullSigningAction, someCode, randomCancellationToken);

            SigningCodeCoordinationValidationException actualException =
                await Assert.ThrowsAsync<SigningCodeCoordinationValidationException>(
                    confirmSigningCodeTask.AsTask);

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
