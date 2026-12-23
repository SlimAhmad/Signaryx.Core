// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Abstractions.SigningProviders;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.SigningRequests
{
    public partial class SigningRequestServiceTests
    {
        [Fact]
        public async Task ShouldReadSigningWebhookAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid inputTenantId = Guid.NewGuid();
            var inputSigningWebhook = new SigningWebhook { Body = GetRandomString(), Headers = [] };
            Guid? returnedSigningSessionId = Guid.NewGuid();
            Guid? expectedSigningSessionId = returnedSigningSessionId;

            this.signingProviderBrokerMock.Setup(broker =>
                broker.ReadSigningWebhookAsync(
                    inputTenantId, inputSigningWebhook, randomCancellationToken))
                    .ReturnsAsync(returnedSigningSessionId);

            // when
            Guid? actualSigningSessionId =
                await this.signingRequestService.ReadSigningWebhookAsync(
                    inputTenantId, inputSigningWebhook, randomCancellationToken);

            // then
            actualSigningSessionId.Should().Be(expectedSigningSessionId);

            this.signingProviderBrokerMock.Verify(broker =>
                broker.ReadSigningWebhookAsync(
                    inputTenantId, inputSigningWebhook, randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
