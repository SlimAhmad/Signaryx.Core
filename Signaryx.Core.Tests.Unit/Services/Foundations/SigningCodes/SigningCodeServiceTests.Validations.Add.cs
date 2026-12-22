// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Core.Models.Services.Foundations.SigningCodes;
using Signaryx.Core.Models.Services.Foundations.SigningCodes.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.SigningCodes
{
    public partial class SigningCodeServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnAddIfSigningCodeIsNullAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningCode nullSigningCode = null;

            var nullSigningCodeException =
                new NullSigningCodeException(
                    message: "Signing code is null.");

            var expectedSigningCodeValidationException =
                new SigningCodeValidationException(
                    message: "Signing code validation error occurred, fix the errors and try again.",
                    innerException: nullSigningCodeException);

            // when
            ValueTask<SigningCode> addSigningCodeTask =
                this.signingCodeService.AddSigningCodeAsync(
                    nullSigningCode, randomCancellationToken);

            SigningCodeValidationException actualSigningCodeValidationException =
                await Assert.ThrowsAsync<SigningCodeValidationException>(
                    addSigningCodeTask.AsTask);

            // then
            actualSigningCodeValidationException.Should()
                .BeEquivalentTo(expectedSigningCodeValidationException);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertSigningCodeAsync(
                    It.IsAny<SigningCode>(), It.IsAny<CancellationToken>()),
                        Times.Never);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSigningCodeValidationException))),
                        Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
