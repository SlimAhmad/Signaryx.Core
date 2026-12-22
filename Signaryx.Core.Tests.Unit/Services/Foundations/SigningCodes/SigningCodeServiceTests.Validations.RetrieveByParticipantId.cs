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
using Signaryx.Core.Models.Services.Foundations.SigningCodes;
using Signaryx.Core.Models.Services.Foundations.SigningCodes.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.SigningCodes
{
    public partial class SigningCodeServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveByParticipantIdIfParticipantIdIsInvalidAndLogItAsync()

        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid invalidParticipantId = Guid.Empty;

            var invalidSigningCodeException =
                new InvalidSigningCodeException(
                    message: "Signing code is invalid, fix the errors and try again.");

            invalidSigningCodeException.AddData(
                key: nameof(SigningCode.ParticipantId),
                values: "Required");

            var expectedSigningCodeValidationException =
                new SigningCodeValidationException(
                    message: "Signing code validation error occurred, fix the errors and try again.",
                    innerException: invalidSigningCodeException);

            // when
            ValueTask<List<SigningCode>> retrieveSigningCodesByParticipantIdTask =
                this.signingCodeService.RetrieveSigningCodesByParticipantIdAsync(
                    invalidParticipantId, randomCancellationToken);

            SigningCodeValidationException actualSigningCodeValidationException =
                await Assert.ThrowsAsync<SigningCodeValidationException>(
                    retrieveSigningCodesByParticipantIdTask.AsTask);

            // then
            actualSigningCodeValidationException.Should()
                .BeEquivalentTo(expectedSigningCodeValidationException);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectSigningCodesByParticipantIdAsync(
                    It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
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
