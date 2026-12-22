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
        public async Task ShouldModifySignatureFieldAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            SignatureField randomSignatureField = CreateRandomModifiedSignatureField(randomDateTimeOffset);
            SignatureField inputSignatureField = randomSignatureField;
            SignatureField storageSignatureField = CreateStorageSignatureField(inputSignatureField);
            SignatureField updatedSignatureField = inputSignatureField.DeepClone();
            SignatureField expectedSignatureField = updatedSignatureField.DeepClone();

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectSignatureFieldByIdAsync(inputSignatureField.Id, randomCancellationToken))
                    .ReturnsAsync(storageSignatureField);

            this.storageBrokerMock.Setup(broker =>
                broker.UpdateSignatureFieldAsync(inputSignatureField, storageSignatureField, randomCancellationToken))
                    .ReturnsAsync(updatedSignatureField);

            // when
            SignatureField actualSignatureField =
                await this.signatureFieldService.ModifySignatureFieldAsync(
                    inputSignatureField, randomCancellationToken);

            // then
            actualSignatureField.Should().BeEquivalentTo(expectedSignatureField);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateSignatureFieldAsync(inputSignatureField, storageSignatureField, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
