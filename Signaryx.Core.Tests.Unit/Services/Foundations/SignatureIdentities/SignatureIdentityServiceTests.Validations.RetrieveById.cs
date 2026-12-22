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
using Signaryx.Core.Models.Services.Foundations.SignatureIdentities.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.SignatureIdentities
{
    public partial class SignatureIdentityServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveByIdIfIdIsInvalidAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid invalidSignatureIdentityId = Guid.Empty;

            var invalidSignatureIdentityException =
                new InvalidSignatureIdentityException(
                    message: "Signature identity is invalid, fix the errors and try again.");

            invalidSignatureIdentityException.AddData(
                key: nameof(SignatureIdentity.Id),
                values: "Required");

            var expectedSignatureIdentityValidationException =
                new SignatureIdentityValidationException(
                    message: "Signature identity validation error occurred, fix the errors and try again.",
                    innerException: invalidSignatureIdentityException);

            // when
            ValueTask<SignatureIdentity> retrieveSignatureIdentityByIdTask =
                this.signatureIdentityService.RetrieveSignatureIdentityByIdAsync(
                    invalidSignatureIdentityId, randomCancellationToken);

            SignatureIdentityValidationException actualSignatureIdentityValidationException =
                await Assert.ThrowsAsync<SignatureIdentityValidationException>(
                    retrieveSignatureIdentityByIdTask.AsTask);

            // then
            actualSignatureIdentityValidationException.Should()
                .BeEquivalentTo(expectedSignatureIdentityValidationException);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectSignatureIdentityByIdAsync(
                    It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
                        Times.Never);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSignatureIdentityValidationException))),
                        Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveByIdIfSignatureIdentityIsNotFoundAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someSignatureIdentityId = Guid.NewGuid();
            SignatureIdentity noSignatureIdentity = null;

            var notFoundSignatureIdentityException =
                new NotFoundSignatureIdentityException(
                    message: $"Signature identity with id {someSignatureIdentityId} was not found.");

            var expectedSignatureIdentityValidationException =
                new SignatureIdentityValidationException(
                    message: "Signature identity validation error occurred, fix the errors and try again.",
                    innerException: notFoundSignatureIdentityException);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectSignatureIdentityByIdAsync(someSignatureIdentityId, randomCancellationToken))
                    .ReturnsAsync(noSignatureIdentity);

            // when
            ValueTask<SignatureIdentity> retrieveSignatureIdentityByIdTask =
                this.signatureIdentityService.RetrieveSignatureIdentityByIdAsync(
                    someSignatureIdentityId, randomCancellationToken);

            SignatureIdentityValidationException actualSignatureIdentityValidationException =
                await Assert.ThrowsAsync<SignatureIdentityValidationException>(
                    retrieveSignatureIdentityByIdTask.AsTask);

            // then
            actualSignatureIdentityValidationException.Should()
                .BeEquivalentTo(expectedSignatureIdentityValidationException);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectSignatureIdentityByIdAsync(someSignatureIdentityId, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSignatureIdentityValidationException))),
                        Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
