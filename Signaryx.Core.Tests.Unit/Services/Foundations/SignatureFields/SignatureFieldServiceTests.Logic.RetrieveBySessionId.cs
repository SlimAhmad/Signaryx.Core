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

namespace Signaryx.Core.Tests.Unit.Services.Foundations.SignatureFields
{
    public partial class SignatureFieldServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveSignatureFieldsBySigningSessionIdAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid inputSigningSessionId = Guid.NewGuid();

            List<SignatureField> randomSignatureFields =
            [
                CreateRandomSignatureField(GetRandomDateTimeOffset()),
                CreateRandomSignatureField(GetRandomDateTimeOffset())
            ];

            List<SignatureField> selectedSignatureFields = randomSignatureFields;
            List<SignatureField> expectedSignatureFields = selectedSignatureFields.DeepClone();

            this.storageBrokerMock.Setup(broker =>
                broker.SelectSignatureFieldsBySigningSessionIdAsync(inputSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(selectedSignatureFields);

            // when
            List<SignatureField> actualSignatureFields =
                await this.signatureFieldService.RetrieveSignatureFieldsBySigningSessionIdAsync(
                    inputSigningSessionId, randomCancellationToken);

            // then
            actualSignatureFields.Should().BeEquivalentTo(expectedSignatureFields);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectSignatureFieldsBySigningSessionIdAsync(inputSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
