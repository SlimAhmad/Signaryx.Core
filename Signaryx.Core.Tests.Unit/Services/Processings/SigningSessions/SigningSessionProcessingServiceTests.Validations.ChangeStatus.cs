// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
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
        public async Task ShouldThrowValidationExceptionOnChangeStatusIfIdIsInvalidAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid invalidSigningSessionId = Guid.Empty;

            var invalidSigningSessionProcessingException =
                new InvalidSigningSessionProcessingException(
                    message: "Signing session is invalid, fix the errors and try again.");

            invalidSigningSessionProcessingException.AddData(
                key: nameof(SigningSession.Id),
                values: "Required");

            var expectedException =
                new SigningSessionProcessingValidationException(
                    message: "Signing session processing validation error occurred, fix the errors and try again.",
                    innerException: invalidSigningSessionProcessingException);

            // when
            ValueTask<SigningSession> changeStatusTask =
                this.signingSessionProcessingService.ChangeSigningSessionStatusAsync(
                    invalidSigningSessionId, SigningSessionStatus.InProgress, randomCancellationToken);

            SigningSessionProcessingValidationException actualException =
                await Assert.ThrowsAsync<SigningSessionProcessingValidationException>(
                    changeStatusTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(SigningSessionStatus.Created, SigningSessionStatus.Completed)]
        [InlineData(SigningSessionStatus.Created, SigningSessionStatus.Declined)]
        [InlineData(SigningSessionStatus.InProgress, SigningSessionStatus.Created)]
        [InlineData(SigningSessionStatus.Completed, SigningSessionStatus.Created)]
        [InlineData(SigningSessionStatus.Completed, SigningSessionStatus.InProgress)]
        [InlineData(SigningSessionStatus.Completed, SigningSessionStatus.Declined)]
        [InlineData(SigningSessionStatus.Completed, SigningSessionStatus.Expired)]
        [InlineData(SigningSessionStatus.Completed, SigningSessionStatus.Cancelled)]
        [InlineData(SigningSessionStatus.Declined, SigningSessionStatus.Created)]
        [InlineData(SigningSessionStatus.Declined, SigningSessionStatus.InProgress)]
        [InlineData(SigningSessionStatus.Declined, SigningSessionStatus.Completed)]
        [InlineData(SigningSessionStatus.Declined, SigningSessionStatus.Expired)]
        [InlineData(SigningSessionStatus.Declined, SigningSessionStatus.Cancelled)]
        [InlineData(SigningSessionStatus.Expired, SigningSessionStatus.Created)]
        [InlineData(SigningSessionStatus.Expired, SigningSessionStatus.InProgress)]
        [InlineData(SigningSessionStatus.Expired, SigningSessionStatus.Completed)]
        [InlineData(SigningSessionStatus.Expired, SigningSessionStatus.Declined)]
        [InlineData(SigningSessionStatus.Expired, SigningSessionStatus.Cancelled)]
        [InlineData(SigningSessionStatus.Cancelled, SigningSessionStatus.Created)]
        [InlineData(SigningSessionStatus.Cancelled, SigningSessionStatus.InProgress)]
        [InlineData(SigningSessionStatus.Cancelled, SigningSessionStatus.Completed)]
        [InlineData(SigningSessionStatus.Cancelled, SigningSessionStatus.Declined)]
        [InlineData(SigningSessionStatus.Cancelled, SigningSessionStatus.Expired)]
        public async Task ShouldThrowValidationExceptionOnChangeStatusIfChangeIsNotAllowedAndLogItAsync(
            SigningSessionStatus currentStatus,
            SigningSessionStatus invalidStatus)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningSession retrievedSigningSession = CreateRandomSigningSession(currentStatus);
            Guid someSigningSessionId = retrievedSigningSession.Id;

            var invalidSigningSessionProcessingException =
                new InvalidSigningSessionProcessingException(
                    message: "Signing session is invalid, fix the errors and try again.");

            invalidSigningSessionProcessingException.AddData(
                key: nameof(SigningSession.Status),
                values: $"Cannot change from {currentStatus} to {invalidStatus}");

            var expectedException =
                new SigningSessionProcessingValidationException(
                    message: "Signing session processing validation error occurred, fix the errors and try again.",
                    innerException: invalidSigningSessionProcessingException);

            this.signingSessionServiceMock.Setup(service =>
                service.RetrieveSigningSessionByIdAsync(someSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedSigningSession);

            // when
            ValueTask<SigningSession> changeStatusTask =
                this.signingSessionProcessingService.ChangeSigningSessionStatusAsync(
                    someSigningSessionId, invalidStatus, randomCancellationToken);

            SigningSessionProcessingValidationException actualException =
                await Assert.ThrowsAsync<SigningSessionProcessingValidationException>(
                    changeStatusTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingSessionServiceMock.Verify(service =>
                service.RetrieveSigningSessionByIdAsync(someSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
