// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Microsoft.EntityFrameworkCore;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Foundations.SigningSessions.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.SigningSessions
{
    public partial class SigningSessionServiceTests
    {
        [Fact]
        public async Task ShouldThrowDependencyValidationExceptionOnModifyIfConcurrencyErrorOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            SigningSession someSigningSession = CreateRandomModifiedSigningSession(randomDateTimeOffset);
            SigningSession storageSigningSession = CreateStorageSigningSession(someSigningSession);
            var dbUpdateConcurrencyException = new DbUpdateConcurrencyException();
            dbUpdateConcurrencyException.Data.Add("ErrorCode", new List<string> { "DbUpdateConcurrencyException" });

            var lockedSigningSessionException =
                new LockedSigningSessionException(
                    message: "Signing session was changed by another request, try again.",
                    innerException: dbUpdateConcurrencyException,
                    data: dbUpdateConcurrencyException.Data);

            var expectedSigningSessionDependencyValidationException =
                new SigningSessionDependencyValidationException(
                    message: "Signing session dependency validation error occurred, fix the errors and try again.",
                    innerException: lockedSigningSessionException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectSigningSessionByIdAsync(someSigningSession.Id, randomCancellationToken))
                    .ReturnsAsync(storageSigningSession);

            this.storageBrokerMock.Setup(broker =>
                broker.UpdateSigningSessionAsync(someSigningSession, storageSigningSession, randomCancellationToken))
                    .ThrowsAsync(dbUpdateConcurrencyException);

            // when
            ValueTask<SigningSession> modifySigningSessionTask =
                this.signingSessionService.ModifySigningSessionAsync(
                    someSigningSession, randomCancellationToken);

            SigningSessionDependencyValidationException actualSigningSessionDependencyValidationException =
                await Assert.ThrowsAsync<SigningSessionDependencyValidationException>(
                    modifySigningSessionTask.AsTask);

            // then
            actualSigningSessionDependencyValidationException.Should()
                .BeEquivalentTo(expectedSigningSessionDependencyValidationException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectSigningSessionByIdAsync(someSigningSession.Id, randomCancellationToken),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateSigningSessionAsync(someSigningSession, storageSigningSession, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSigningSessionDependencyValidationException))),
                        Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
