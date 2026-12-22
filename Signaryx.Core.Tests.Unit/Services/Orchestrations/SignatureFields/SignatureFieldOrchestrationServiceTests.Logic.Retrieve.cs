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

namespace Signaryx.Core.Tests.Unit.Services.Orchestrations.SignatureFields
{
    public partial class SignatureFieldOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveSignatureFieldsAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            List<SignatureField> retrievedSignatureFields = CreateRandomSignatureFields();
            Guid inputTenantId = retrievedSignatureFields[0].TenantId;
            Guid inputSigningSessionId = retrievedSignatureFields[0].SigningSessionId;
            List<SignatureField> expectedSignatureFields = retrievedSignatureFields.DeepClone();

            var sequence = new MockSequence();

            this.signatureFieldServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSignatureFieldsBySigningSessionIdAsync(inputSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedSignatureFields);

            // when
            List<SignatureField> actualSignatureFields =
                await this.signatureFieldOrchestrationService.RetrieveSignatureFieldsAsync(
                    inputTenantId, inputSigningSessionId, randomCancellationToken);

            // then
            actualSignatureFields.Should().BeEquivalentTo(expectedSignatureFields);

            this.signatureFieldServiceMock.Verify(service =>
                service.RetrieveSignatureFieldsBySigningSessionIdAsync(inputSigningSessionId, randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
