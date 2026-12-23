// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.IO;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Abstractions.SigningProviders;
using Signaryx.Core.Models.Services.Foundations.SigningRequests.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.SigningRequests
{
    public partial class SigningRequestServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnSendIfSigningRequestIsNullAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningRequest nullSigningRequest = null;

            var nullSigningRequestException =
                new NullSigningRequestException(
                    message: "Signing request is null.");
            var someContent = new MemoryStream();

            var expectedException =
                new SigningRequestValidationException(
                    message: "Signing request validation error occurred, fix the errors and try again.",
                    innerException: nullSigningRequestException);

            // when
            ValueTask<string> sendSigningRequestTask =
                this.signingRequestService.SendSigningRequestAsync(
                    nullSigningRequest, someContent, randomCancellationToken);

            SigningRequestValidationException actualException =
                await Assert.ThrowsAsync<SigningRequestValidationException>(
                    sendSigningRequestTask.AsTask);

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
