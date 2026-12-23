// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using Signaryx.Core.Models.Services.Foundations.SignatureFields;

namespace Signaryx.Core.Tests.Unit.Services.Coordinations.SigningRequests
{
    public partial class SigningRequestCoordinationServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveSignatureFieldsAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid inputTenantId = Guid.NewGuid();
            Guid inputSigningSessionId = Guid.NewGuid();

            List<SignatureField> retrievedSignatureFields =
                [new SignatureField { Id = Guid.NewGuid() }];

            List<SignatureField> expectedSignatureFields = retrievedSignatureFields.DeepClone();

            var sequence = new MockSequence();

            this.signatureFieldOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSignatureFieldsAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedSignatureFields);

            // when
            List<SignatureField> actualSignatureFields =
                await this.signingRequestCoordinationService.RetrieveSignatureFieldsAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken);

            // then
            actualSignatureFields.Should().BeEquivalentTo(expectedSignatureFields);

            this.signatureFieldOrchestrationServiceMock.Verify(service =>
                service.RetrieveSignatureFieldsAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
