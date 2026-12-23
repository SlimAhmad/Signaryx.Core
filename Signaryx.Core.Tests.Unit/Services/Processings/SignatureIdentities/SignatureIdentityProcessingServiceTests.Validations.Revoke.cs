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
using Signaryx.Core.Models.Services.Processings.SignatureIdentities.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Processings.SignatureIdentities
{
    public partial class SignatureIdentityProcessingServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnRevokeIfIdIsInvalidAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid invalidTenantId = Guid.Empty;
            Guid invalidSignatureIdentityId = Guid.Empty;

            var invalidSignatureIdentityProcessingException =
                new InvalidSignatureIdentityProcessingException(
                    message: "Signature identity is invalid, fix the errors and try again.");

            invalidSignatureIdentityProcessingException.AddData(
                key: nameof(SignatureIdentity.Id),
                values: "Required");

            invalidSignatureIdentityProcessingException.AddData(
                key: nameof(SignatureIdentity.TenantId),
                values: "Required");

            var expectedSignatureIdentityProcessingValidationException =
                new SignatureIdentityProcessingValidationException(
                    message: "Signature identity processing validation error occurred, fix the errors and try again.",
                    innerException: invalidSignatureIdentityProcessingException);

            // when
            ValueTask<SignatureIdentity> revokeSignatureIdentityTask =
                this.signatureIdentityProcessingService.RevokeSignatureIdentityAsync(
                    invalidTenantId, invalidSignatureIdentityId, randomCancellationToken);

            SignatureIdentityProcessingValidationException actualException =
                await Assert.ThrowsAsync<SignatureIdentityProcessingValidationException>(
                    revokeSignatureIdentityTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedSignatureIdentityProcessingValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSignatureIdentityProcessingValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnRevokeIfTenantDoesNotMatchAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SignatureIdentity retrievedSignatureIdentity =
                CreateRandomSignatureIdentity(revokedDate: null);

            Guid otherTenantId = Guid.NewGuid();
            Guid inputSignatureIdentityId = retrievedSignatureIdentity.Id;

            var invalidSignatureIdentityProcessingException =
                new InvalidSignatureIdentityProcessingException(
                    message: "Signature identity is invalid, fix the errors and try again.");

            invalidSignatureIdentityProcessingException.AddData(
                key: nameof(SignatureIdentity.TenantId),
                values: "Signature identity belongs to another tenant");

            var expectedException =
                new SignatureIdentityProcessingValidationException(
                    message: "Signature identity processing validation error occurred, fix the errors and try again.",
                    innerException: invalidSignatureIdentityProcessingException);

            this.signatureIdentityServiceMock.Setup(service =>
                service.RetrieveSignatureIdentityByIdAsync(
                    inputSignatureIdentityId, randomCancellationToken))
                        .ReturnsAsync(retrievedSignatureIdentity);

            // when
            ValueTask<SignatureIdentity> revokeTask =
                this.signatureIdentityProcessingService.RevokeSignatureIdentityAsync(
                    otherTenantId, inputSignatureIdentityId, randomCancellationToken);

            SignatureIdentityProcessingValidationException actualException =
                await Assert.ThrowsAsync<SignatureIdentityProcessingValidationException>(
                    revokeTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedException);

            this.signatureIdentityServiceMock.Verify(service =>
                service.RetrieveSignatureIdentityByIdAsync(
                    inputSignatureIdentityId, randomCancellationToken),
                        Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(expectedException))),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
