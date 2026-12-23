// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Abstractions.SigningProviders;
using Signaryx.Abstractions.SigningProviders.Exceptions;
using Signaryx.Core.Models.Services.Foundations.SigningRequests.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.SigningRequests
{
    public partial class SigningRequestServiceTests
    {
        [Fact]
        public async Task ShouldThrowDependencyValidationExceptionOnSendIfProviderValidationErrorOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningRequest someSigningRequest = CreateRandomSigningRequest();
            var someContent = new MemoryStream();
            var signingProviderValidationException =
                new SigningProviderValidationException(message: GetRandomString());

            signingProviderValidationException.Data.Add("ErrorCode", new List<string> { "SigningProviderValidationException" });

            var refusedSigningRequestException =
                new RefusedSigningRequestException(
                    message: "Signing request was refused, fix the errors and try again.",
                    innerException: signingProviderValidationException,
                    data: signingProviderValidationException.Data);

            var expectedException =
                new SigningRequestDependencyValidationException(
                    message: "Signing request dependency validation error occurred, fix the errors and try again.",
                    innerException: refusedSigningRequestException);

            this.signingProviderBrokerMock.Setup(broker =>
                broker.SendSigningRequestAsync(
                    someSigningRequest, someContent, randomCancellationToken))
                    .ThrowsAsync(signingProviderValidationException);

            // when
            ValueTask<string> sendSigningRequestTask =
                this.signingRequestService.SendSigningRequestAsync(
                    someSigningRequest, someContent, randomCancellationToken);

            SigningRequestDependencyValidationException actualException =
                await Assert.ThrowsAsync<SigningRequestDependencyValidationException>(
                    sendSigningRequestTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingProviderBrokerMock.Verify(broker =>
                broker.SendSigningRequestAsync(
                    someSigningRequest, someContent, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
