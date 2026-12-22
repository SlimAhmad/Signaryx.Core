// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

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
        public async Task ShouldThrowValidationExceptionOnAddIfSignatureFieldIsNullAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SignatureField nullSignatureField = null;

            var nullSignatureFieldException =
                new NullSignatureFieldException(
                    message: "Signature field is null.");

            var expectedSignatureFieldValidationException =
                new SignatureFieldValidationException(
                    message: "Signature field validation error occurred, fix the errors and try again.",
                    innerException: nullSignatureFieldException);

            // when
            ValueTask<SignatureField> addSignatureFieldTask =
                this.signatureFieldService.AddSignatureFieldAsync(
                    nullSignatureField, randomCancellationToken);

            SignatureFieldValidationException actualSignatureFieldValidationException =
                await Assert.ThrowsAsync<SignatureFieldValidationException>(
                    addSignatureFieldTask.AsTask);

            // then
            actualSignatureFieldValidationException.Should()
                .BeEquivalentTo(expectedSignatureFieldValidationException);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertSignatureFieldAsync(
                    It.IsAny<SignatureField>(), It.IsAny<CancellationToken>()),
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
