// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Core.Models.Services.Foundations.SignatureIdentities;

namespace Signaryx.Core.Tests.Unit.Clients.SignatureIdentities
{
    public partial class SignatureIdentitiesClientTests
    {
        [Fact]
        public async Task ShouldAddSignatureIdentityAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            var inputSignatureIdentity = new SignatureIdentity();
            var expectedSignatureIdentity = new SignatureIdentity();

            this.signatureIdentityProcessingServiceMock.Setup(service =>
                service.AddSignatureIdentityAsync(
                    inputSignatureIdentity, randomCancellationToken))
                        .ReturnsAsync(expectedSignatureIdentity);

            // when
            SignatureIdentity actualSignatureIdentity =
                await this.signatureIdentitiesClient.AddSignatureIdentityAsync(
                    inputSignatureIdentity, randomCancellationToken);

            // then
            actualSignatureIdentity.Should().BeSameAs(expectedSignatureIdentity);

            this.signatureIdentityProcessingServiceMock.Verify(service =>
                service.AddSignatureIdentityAsync(
                    inputSignatureIdentity, randomCancellationToken),
                        Times.Once);

            this.signatureIdentityProcessingServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRevokeSignatureIdentityAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid inputSignatureIdentityId = Guid.NewGuid();
            var expectedSignatureIdentity = new SignatureIdentity();

            this.signatureIdentityProcessingServiceMock.Setup(service =>
                service.RevokeSignatureIdentityAsync(
                    inputSignatureIdentityId, randomCancellationToken))
                        .ReturnsAsync(expectedSignatureIdentity);

            // when
            SignatureIdentity actualSignatureIdentity =
                await this.signatureIdentitiesClient.RevokeSignatureIdentityAsync(
                    inputSignatureIdentityId, randomCancellationToken);

            // then
            actualSignatureIdentity.Should().BeSameAs(expectedSignatureIdentity);

            this.signatureIdentityProcessingServiceMock.Verify(service =>
                service.RevokeSignatureIdentityAsync(
                    inputSignatureIdentityId, randomCancellationToken),
                        Times.Once);

            this.signatureIdentityProcessingServiceMock.VerifyNoOtherCalls();
        }
    }
}
