// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Core.Models.Services.Foundations.SignatureFields;
using Signaryx.Core.Models.Services.Foundations.SignatureFields.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.SignatureFields
{
    public partial class SignatureFieldServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveBySessionIdIfSigningSessionIdIsInvalidAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid invalidSigningSessionId = Guid.Empty;

            var invalidSignatureFieldException =
                new InvalidSignatureFieldException(
                    message: "Signature field is invalid, fix the errors and try again.");

            invalidSignatureFieldException.AddData(
                key: nameof(SignatureField.SigningSessionId),
                values: "Required");

            var expectedSignatureFieldValidationException =
                new SignatureFieldValidationException(
                    message: "Signature field validation error occurred, fix the errors and try again.",
                    innerException: invalidSignatureFieldException);

            // when
            ValueTask<List<SignatureField>> retrieveSignatureFieldsBySigningSessionIdTask =
                this.signatureFieldService.RetrieveSignatureFieldsBySigningSessionIdAsync(
                    invalidSigningSessionId, randomCancellationToken);

            SignatureFieldValidationException actualSignatureFieldValidationException =
                await Assert.ThrowsAsync<SignatureFieldValidationException>(
                    retrieveSignatureFieldsBySigningSessionIdTask.AsTask);

            // then
            actualSignatureFieldValidationException.Should()
                .BeEquivalentTo(expectedSignatureFieldValidationException);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectSignatureFieldsBySigningSessionIdAsync(
                    It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
                        Times.Never);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSignatureFieldValidationException))),
                        Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
