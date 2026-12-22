// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Abstractions.SigningCodes;
using Signaryx.Core.Models.Services.Foundations.SigningCodeMessages.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.SigningCodeMessages
{
    public partial class SigningCodeMessageServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnSendIfMessageIsNullAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningCodeMessage nullMessage = null;

            var nullSigningCodeMessageException =
                new NullSigningCodeMessageException(
                    message: "Signing code message is null.");

            var expectedException =
                new SigningCodeMessageValidationException(
                    message: "Signing code message validation error occurred, fix the errors and try again.",
                    innerException: nullSigningCodeMessageException);

            // when
            ValueTask<SigningCodeMessage> sendSigningCodeMessageTask =
                this.signingCodeMessageService.SendSigningCodeMessageAsync(
                    nullMessage, randomCancellationToken);

            SigningCodeMessageValidationException actualException =
                await Assert.ThrowsAsync<SigningCodeMessageValidationException>(
                    sendSigningCodeMessageTask.AsTask);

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
