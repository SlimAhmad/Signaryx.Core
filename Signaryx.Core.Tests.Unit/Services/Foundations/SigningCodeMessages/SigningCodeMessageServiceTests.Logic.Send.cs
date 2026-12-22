// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using Signaryx.Abstractions.SigningCodes;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.SigningCodeMessages
{
    public partial class SigningCodeMessageServiceTests
    {
        [Fact]
        public async Task ShouldSendSigningCodeMessageAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningCodeMessage inputMessage = CreateRandomSigningCodeMessage();
            SigningCodeMessage expectedMessage = inputMessage.DeepClone();

            // when
            SigningCodeMessage actualMessage =
                await this.signingCodeMessageService.SendSigningCodeMessageAsync(
                    inputMessage, randomCancellationToken);

            // then
            actualMessage.Should().BeEquivalentTo(expectedMessage);

            this.signingCodeSenderBrokerMock.Verify(broker =>
                broker.SendSigningCodeAsync(inputMessage, randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
