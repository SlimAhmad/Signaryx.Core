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
        public async Task ShouldSignSignatureFieldsAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            List<SignatureField> inputSignatureFields = CreateRandomSignatureFields();
            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            List<SignatureField> expectedSignatureFields = inputSignatureFields.DeepClone();
            expectedSignatureFields.ForEach(field => field.SignedDate = randomDateTimeOffset);

            var sequence = new MockSequence();

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.signatureFieldServiceMock.InSequence(sequence).Setup(service =>
                service.ModifySignatureFieldAsync(
                    It.Is(SameSignatureFieldAs(expectedSignatureFields[0])), randomCancellationToken))
                    .ReturnsAsync(expectedSignatureFields[0]);

            this.signatureFieldServiceMock.InSequence(sequence).Setup(service =>
                service.ModifySignatureFieldAsync(
                    It.Is(SameSignatureFieldAs(expectedSignatureFields[1])), randomCancellationToken))
                    .ReturnsAsync(expectedSignatureFields[1]);

            // when
            List<SignatureField> actualSignatureFields =
                await this.signatureFieldOrchestrationService.SignSignatureFieldsAsync(
                    inputSignatureFields, randomCancellationToken);

            // then
            actualSignatureFields.Should().BeEquivalentTo(expectedSignatureFields);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.signatureFieldServiceMock.Verify(service =>
                service.ModifySignatureFieldAsync(
                    It.Is(SameSignatureFieldAs(expectedSignatureFields[0])), randomCancellationToken),
                    Times.Once);

            this.signatureFieldServiceMock.Verify(service =>
                service.ModifySignatureFieldAsync(
                    It.Is(SameSignatureFieldAs(expectedSignatureFields[1])), randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
