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
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Foundations.SigningSessions.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.SigningSessions
{
    public partial class SigningSessionServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveByStatusIfTenantIdIsInvalidAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid invalidTenantId = Guid.Empty;
            SigningSessionStatus someStatus = SigningSessionStatus.InProgress;

            var invalidSigningSessionException =
                new InvalidSigningSessionException(
                    message: "Signing session is invalid, fix the errors and try again.");

            invalidSigningSessionException.AddData(
                key: nameof(SigningSession.TenantId),
                values: "Required");

            var expectedSigningSessionValidationException =
                new SigningSessionValidationException(
                    message: "Signing session validation error occurred, fix the errors and try again.",
                    innerException: invalidSigningSessionException);

            // when
            ValueTask<List<SigningSession>> retrieveSigningSessionsByStatusTask =
                this.signingSessionService.RetrieveSigningSessionsByStatusAsync(
                    invalidTenantId, someStatus, randomCancellationToken);

            SigningSessionValidationException actualSigningSessionValidationException =
                await Assert.ThrowsAsync<SigningSessionValidationException>(
                    retrieveSigningSessionsByStatusTask.AsTask);

            // then
            actualSigningSessionValidationException.Should()
                .BeEquivalentTo(expectedSigningSessionValidationException);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectSigningSessionsByStatusAsync(
                    It.IsAny<Guid>(), It.IsAny<SigningSessionStatus>(), It.IsAny<CancellationToken>()),
                        Times.Never);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSigningSessionValidationException))),
                        Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
