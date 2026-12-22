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
        public async Task ShouldRetrieveSignatureIdentityByIdAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            SignatureIdentity randomSignatureIdentity = CreateRandomSignatureIdentity(randomDateTimeOffset);
            Guid inputSignatureIdentityId = randomSignatureIdentity.Id;
            SignatureIdentity selectedSignatureIdentity = randomSignatureIdentity;
            SignatureIdentity expectedSignatureIdentity = selectedSignatureIdentity.DeepClone();

            this.storageBrokerMock.Setup(broker =>
                broker.SelectSignatureIdentityByIdAsync(inputSignatureIdentityId, randomCancellationToken))
                    .ReturnsAsync(selectedSignatureIdentity);

            // when
            SignatureIdentity actualSignatureIdentity =
                await this.signatureIdentityService.RetrieveSignatureIdentityByIdAsync(
                    inputSignatureIdentityId, randomCancellationToken);

            // then
            actualSignatureIdentity.Should().BeEquivalentTo(expectedSignatureIdentity);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectSignatureIdentityByIdAsync(inputSignatureIdentityId, randomCancellationToken),
                    Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
