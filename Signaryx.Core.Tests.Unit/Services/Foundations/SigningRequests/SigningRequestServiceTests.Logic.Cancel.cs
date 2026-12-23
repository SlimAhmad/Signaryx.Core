// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.SigningRequests
{
    public partial class SigningRequestServiceTests
    {
        [Fact]
        public async Task ShouldCancelSigningRequestAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid inputTenantId = Guid.NewGuid();
            string inputReference = GetRandomString();
            string expectedReference = inputReference;

            // when
            string actualReference =
                await this.signingRequestService.CancelSigningRequestAsync(
                    inputTenantId, inputReference, randomCancellationToken);

            // then
            actualReference.Should().Be(expectedReference);

            this.signingProviderBrokerMock.Verify(broker =>
                broker.CancelSigningRequestAsync(
                    inputTenantId, inputReference, randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
