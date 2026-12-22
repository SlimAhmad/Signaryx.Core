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
        public async Task ShouldEnsureSignatureFieldsAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            List<SignatureField> inputSignatureFields = CreateRandomSignatureFields();
            Guid inputSigningSessionId = inputSignatureFields[0].SigningSessionId;
            List<SignatureField> noSignatureFields = [];
            List<SignatureField> expectedSignatureFields = inputSignatureFields.DeepClone();

            var sequence = new MockSequence();

            this.signatureFieldServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSignatureFieldsBySigningSessionIdAsync(inputSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(noSignatureFields);

            this.signatureFieldServiceMock.InSequence(sequence).Setup(service =>
                service.AddSignatureFieldAsync(inputSignatureFields[0], randomCancellationToken))
                    .ReturnsAsync(inputSignatureFields[0]);

            this.signatureFieldServiceMock.InSequence(sequence).Setup(service =>
                service.AddSignatureFieldAsync(inputSignatureFields[1], randomCancellationToken))
                    .ReturnsAsync(inputSignatureFields[1]);

            // when
            List<SignatureField> actualSignatureFields =
                await this.signatureFieldOrchestrationService.EnsureSignatureFieldsAsync(
                    inputSigningSessionId, inputSignatureFields, randomCancellationToken);

            // then
            actualSignatureFields.Should().BeEquivalentTo(expectedSignatureFields);

            this.signatureFieldServiceMock.Verify(service =>
                service.RetrieveSignatureFieldsBySigningSessionIdAsync(inputSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.signatureFieldServiceMock.Verify(service =>
                service.AddSignatureFieldAsync(inputSignatureFields[0], randomCancellationToken),
                    Times.Once);

            this.signatureFieldServiceMock.Verify(service =>
                service.AddSignatureFieldAsync(inputSignatureFields[1], randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldOnlyAddMissingSignatureFieldsOnEnsureAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            List<SignatureField> inputSignatureFields = CreateRandomSignatureFields();
            Guid inputSigningSessionId = inputSignatureFields[0].SigningSessionId;
            SignatureField existingSignatureField = inputSignatureFields[0].DeepClone();
            existingSignatureField.SignedDate = GetRandomDateTimeOffset();
            List<SignatureField> existingSignatureFields = [existingSignatureField];
            List<SignatureField> expectedSignatureFields = inputSignatureFields.DeepClone();

            var sequence = new MockSequence();

            this.signatureFieldServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSignatureFieldsBySigningSessionIdAsync(inputSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(existingSignatureFields);

            this.signatureFieldServiceMock.InSequence(sequence).Setup(service =>
                service.AddSignatureFieldAsync(inputSignatureFields[1], randomCancellationToken))
                    .ReturnsAsync(inputSignatureFields[1]);

            // when
            List<SignatureField> actualSignatureFields =
                await this.signatureFieldOrchestrationService.EnsureSignatureFieldsAsync(
                    inputSigningSessionId, inputSignatureFields, randomCancellationToken);

            // then
            actualSignatureFields.Should().BeEquivalentTo(expectedSignatureFields);

            this.signatureFieldServiceMock.Verify(service =>
                service.RetrieveSignatureFieldsBySigningSessionIdAsync(inputSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.signatureFieldServiceMock.Verify(service =>
                service.AddSignatureFieldAsync(inputSignatureFields[1], randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
