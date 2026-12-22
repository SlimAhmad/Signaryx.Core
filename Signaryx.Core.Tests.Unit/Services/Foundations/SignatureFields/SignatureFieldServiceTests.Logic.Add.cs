// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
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
        public async Task ShouldAddSignatureFieldAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            SignatureField randomSignatureField = CreateRandomSignatureField(randomDateTimeOffset);
            SignatureField inputSignatureField = randomSignatureField;
            SignatureField insertedSignatureField = inputSignatureField.DeepClone();
            SignatureField expectedSignatureField = insertedSignatureField.DeepClone();

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.InsertSignatureFieldAsync(inputSignatureField, randomCancellationToken))
                    .ReturnsAsync(insertedSignatureField);

            // when
            SignatureField actualSignatureField =
                await this.signatureFieldService.AddSignatureFieldAsync(
                    inputSignatureField, randomCancellationToken);

            // then
            actualSignatureField.Should().BeEquivalentTo(expectedSignatureField);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertSignatureFieldAsync(inputSignatureField, randomCancellationToken),
                    Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
