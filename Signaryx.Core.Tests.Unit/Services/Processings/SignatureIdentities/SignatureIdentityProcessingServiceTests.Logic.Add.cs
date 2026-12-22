// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using Signaryx.Core.Models.Services.Foundations.SignatureIdentities;

namespace Signaryx.Core.Tests.Unit.Services.Processings.SignatureIdentities
{
    public partial class SignatureIdentityProcessingServiceTests
    {
        [Fact]
        public async Task ShouldAddSignatureIdentityAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SignatureIdentity inputSignatureIdentity = CreateRandomSignatureIdentity(revokedDate: null);
            SignatureIdentity addedSignatureIdentity = inputSignatureIdentity.DeepClone();
            SignatureIdentity expectedSignatureIdentity = addedSignatureIdentity.DeepClone();

            this.signatureIdentityServiceMock.Setup(service =>
                service.AddSignatureIdentityAsync(inputSignatureIdentity, randomCancellationToken))
                    .ReturnsAsync(addedSignatureIdentity);

            // when
            SignatureIdentity actualSignatureIdentity =
                await this.signatureIdentityProcessingService.AddSignatureIdentityAsync(
                    inputSignatureIdentity, randomCancellationToken);

            // then
            actualSignatureIdentity.Should().BeEquivalentTo(expectedSignatureIdentity);

            this.signatureIdentityServiceMock.Verify(service =>
                service.AddSignatureIdentityAsync(inputSignatureIdentity, randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
