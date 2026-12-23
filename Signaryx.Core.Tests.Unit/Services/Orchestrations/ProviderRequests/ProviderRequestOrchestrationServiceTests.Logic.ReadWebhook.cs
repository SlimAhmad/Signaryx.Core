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

namespace Signaryx.Core.Tests.Unit.Services.Orchestrations.ProviderRequests
{
    public partial class ProviderRequestOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldReadSigningWebhookAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid inputTenantId = Guid.NewGuid();
            var inputSigningWebhook = new SigningWebhook();
            Guid? returnedSigningSessionId = Guid.NewGuid();
            Guid? expectedSigningSessionId = returnedSigningSessionId;

            this.signingRequestServiceMock.Setup(service =>
                service.ReadSigningWebhookAsync(
                    inputTenantId, inputSigningWebhook, randomCancellationToken))
                    .ReturnsAsync(returnedSigningSessionId);

            // when
            Guid? actualSigningSessionId =
                await this.providerRequestOrchestrationService.ReadSigningWebhookAsync(
                    inputTenantId, inputSigningWebhook, randomCancellationToken);

            // then
            actualSigningSessionId.Should().Be(expectedSigningSessionId);

            this.signingRequestServiceMock.Verify(service =>
                service.ReadSigningWebhookAsync(
                    inputTenantId, inputSigningWebhook, randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
