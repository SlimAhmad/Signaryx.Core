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

namespace Signaryx.Core.Tests.Unit.Services.Processings.SignatureIdentities
{
    public partial class SignatureIdentityProcessingServiceTests
    {
        [Fact]
        public async Task ShouldRevokeSignatureIdentityAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();

            SignatureIdentity retrievedSignatureIdentity =
                CreateRandomSignatureIdentity(revokedDate: null);

            Guid inputTenantId = retrievedSignatureIdentity.TenantId;
            Guid inputSignatureIdentityId = retrievedSignatureIdentity.Id;
            SignatureIdentity revokedSignatureIdentity = retrievedSignatureIdentity.DeepClone();
            revokedSignatureIdentity.RevokedDate = randomDateTimeOffset;
            SignatureIdentity modifiedSignatureIdentity = revokedSignatureIdentity.DeepClone();
            SignatureIdentity expectedSignatureIdentity = modifiedSignatureIdentity.DeepClone();

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.signatureIdentityServiceMock.Setup(service =>
                service.RetrieveSignatureIdentityByIdAsync(
                    inputSignatureIdentityId, randomCancellationToken))
                        .ReturnsAsync(retrievedSignatureIdentity);

            this.signatureIdentityServiceMock.Setup(service =>
                service.ModifySignatureIdentityAsync(
                    It.Is(SameSignatureIdentityAs(revokedSignatureIdentity)), randomCancellationToken))
                        .ReturnsAsync(modifiedSignatureIdentity);

            // when
            SignatureIdentity actualSignatureIdentity =
                await this.signatureIdentityProcessingService.RevokeSignatureIdentityAsync(
                    inputTenantId, inputSignatureIdentityId, randomCancellationToken);

            // then
            actualSignatureIdentity.Should().BeEquivalentTo(expectedSignatureIdentity);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.signatureIdentityServiceMock.Verify(service =>
                service.RetrieveSignatureIdentityByIdAsync(
                    inputSignatureIdentityId, randomCancellationToken),
                        Times.Once);

            this.signatureIdentityServiceMock.Verify(service =>
                service.ModifySignatureIdentityAsync(
                    It.Is(SameSignatureIdentityAs(revokedSignatureIdentity)), randomCancellationToken),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldReturnSignatureIdentityOnRevokeIfAlreadyRevokedAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SignatureIdentity retrievedSignatureIdentity =
                CreateRandomSignatureIdentity(revokedDate: GetRandomDateTimeOffset());

            Guid inputTenantId = retrievedSignatureIdentity.TenantId;
            Guid inputSignatureIdentityId = retrievedSignatureIdentity.Id;
            SignatureIdentity expectedSignatureIdentity = retrievedSignatureIdentity.DeepClone();

            this.signatureIdentityServiceMock.Setup(service =>
                service.RetrieveSignatureIdentityByIdAsync(
                    inputSignatureIdentityId, randomCancellationToken))
                        .ReturnsAsync(retrievedSignatureIdentity);

            // when
            SignatureIdentity actualSignatureIdentity =
                await this.signatureIdentityProcessingService.RevokeSignatureIdentityAsync(
                    inputTenantId, inputSignatureIdentityId, randomCancellationToken);

            // then
            actualSignatureIdentity.Should().BeEquivalentTo(expectedSignatureIdentity);

            this.signatureIdentityServiceMock.Verify(service =>
                service.RetrieveSignatureIdentityByIdAsync(
                    inputSignatureIdentityId, randomCancellationToken),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
