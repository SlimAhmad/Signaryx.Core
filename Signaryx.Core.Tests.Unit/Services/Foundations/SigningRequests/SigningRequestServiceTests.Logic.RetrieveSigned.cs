// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.SigningRequests
{
    public partial class SigningRequestServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveSignedDocumentAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid inputTenantId = Guid.NewGuid();
            string inputReference = GetRandomString();
            var signedContent = new MemoryStream();
            Stream expectedContent = signedContent;

            this.signingProviderBrokerMock.Setup(broker =>
                broker.RetrieveSignedDocumentAsync(
                    inputTenantId, inputReference, randomCancellationToken))
                    .ReturnsAsync(signedContent);

            // when
            Stream actualContent =
                await this.signingRequestService.RetrieveSignedDocumentAsync(
                    inputTenantId, inputReference, randomCancellationToken);

            // then
            actualContent.Should().BeSameAs(expectedContent);

            this.signingProviderBrokerMock.Verify(broker =>
                broker.RetrieveSignedDocumentAsync(
                    inputTenantId, inputReference, randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
