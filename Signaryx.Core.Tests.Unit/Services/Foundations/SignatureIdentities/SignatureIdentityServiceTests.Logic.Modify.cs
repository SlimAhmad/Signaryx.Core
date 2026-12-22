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
using Signaryx.Core.Models.Services.Foundations.SignatureIdentities;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.SignatureIdentities
{
    public partial class SignatureIdentityServiceTests
    {
        [Fact]
        public async Task ShouldModifySignatureIdentityAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();

            SignatureIdentity randomSignatureIdentity =
                CreateRandomRevokedSignatureIdentity(randomDateTimeOffset);

            SignatureIdentity inputSignatureIdentity = randomSignatureIdentity;
            SignatureIdentity storageSignatureIdentity = inputSignatureIdentity.DeepClone();
            storageSignatureIdentity.RevokedDate = null;
            SignatureIdentity updatedSignatureIdentity = inputSignatureIdentity.DeepClone();
            SignatureIdentity expectedSignatureIdentity = updatedSignatureIdentity.DeepClone();

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectSignatureIdentityByIdAsync(inputSignatureIdentity.Id, randomCancellationToken))
                    .ReturnsAsync(storageSignatureIdentity);

            this.storageBrokerMock.Setup(broker =>
                broker.UpdateSignatureIdentityAsync(inputSignatureIdentity, randomCancellationToken))
                    .ReturnsAsync(updatedSignatureIdentity);

            // when
            SignatureIdentity actualSignatureIdentity =
                await this.signatureIdentityService.ModifySignatureIdentityAsync(
                    inputSignatureIdentity, randomCancellationToken);

            // then
            actualSignatureIdentity.Should().BeEquivalentTo(expectedSignatureIdentity);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateSignatureIdentityAsync(inputSignatureIdentity, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
