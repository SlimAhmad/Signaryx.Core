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
using Signaryx.Core.Models.Services.Processings.SigningSessions.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Processings.SigningSessions
{
    public partial class SigningSessionProcessingServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveByStatusIfTenantIdIsInvalidAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid invalidTenantId = Guid.Empty;
            SigningSessionStatus someStatus = SigningSessionStatus.InProgress;

            var invalidSigningSessionProcessingException =
                new InvalidSigningSessionProcessingException(
                    message: "Signing session is invalid, fix the errors and try again.");

            invalidSigningSessionProcessingException.AddData(
                key: nameof(SigningSession.TenantId),
                values: "Required");

            var expectedException =
                new SigningSessionProcessingValidationException(
                    message: "Signing session processing validation error occurred, fix the errors and try again.",
                    innerException: invalidSigningSessionProcessingException);

            // when
            ValueTask<List<SigningSession>> retrieveSigningSessionsTask =
                this.signingSessionProcessingService.RetrieveSigningSessionsByStatusAsync(
                    invalidTenantId, someStatus, randomCancellationToken);

            SigningSessionProcessingValidationException actualException =
                await Assert.ThrowsAsync<SigningSessionProcessingValidationException>(
                    retrieveSigningSessionsTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
