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
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Orchestrations.SigningSessions
{
    public partial class SigningSessionOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnSignIfSigningActionIsNullAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningAction nullSigningAction = null;

            var nullSigningSessionOrchestrationException =
                new NullSigningSessionOrchestrationException(
                    message: "Signing action is null.");

            var expectedException =
                new SigningSessionOrchestrationValidationException(
                    message: "Signing session orchestration validation error occurred, fix the errors and try again.",
                    innerException: nullSigningSessionOrchestrationException);

            // when
            ValueTask<SigningSession> signDocumentTask =
                this.signingSessionOrchestrationService.SignDocumentAsync(
                    nullSigningAction, randomCancellationToken);

            SigningSessionOrchestrationValidationException actualException =
                await Assert.ThrowsAsync<SigningSessionOrchestrationValidationException>(
                    signDocumentTask.AsTask);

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
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public async Task ShouldThrowValidationExceptionOnSignIfSigningActionIsInvalidAndLogItAsync(string invalidText)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            var invalidSigningAction = new SigningAction { ActorId = invalidText };

            var invalidSigningSessionOrchestrationException =
                new InvalidSigningSessionOrchestrationException(
                    message: "Signing session is invalid, fix the errors and try again.");

            invalidSigningSessionOrchestrationException.AddData(
                key: nameof(SigningAction.TenantId),
                values: "Required");

            invalidSigningSessionOrchestrationException.AddData(
                key: nameof(SigningAction.SigningSessionId),
                values: "Required");

            invalidSigningSessionOrchestrationException.AddData(
                key: nameof(SigningAction.ParticipantId),
                values: "Required");

            invalidSigningSessionOrchestrationException.AddData(
                key: nameof(SigningAction.ActorId),
                values: "Required");

            var expectedException =
                new SigningSessionOrchestrationValidationException(
                    message: "Signing session orchestration validation error occurred, fix the errors and try again.",
                    innerException: invalidSigningSessionOrchestrationException);

            // when
            ValueTask<SigningSession> signDocumentTask =
                this.signingSessionOrchestrationService.SignDocumentAsync(
                    invalidSigningAction, randomCancellationToken);

            SigningSessionOrchestrationValidationException actualException =
                await Assert.ThrowsAsync<SigningSessionOrchestrationValidationException>(
                    signDocumentTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnSignIfTenantIsDifferentAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningSession retrievedSigningSession = CreateRandomSigningSession(SigningSessionStatus.InProgress);
            SigningAction someAction = CreateRandomSigningAction(retrievedSigningSession);
            someAction.TenantId = Guid.NewGuid();

            var invalidSigningSessionOrchestrationException =
                new InvalidSigningSessionOrchestrationException(
                    message: "Signing session is invalid, fix the errors and try again.");

            invalidSigningSessionOrchestrationException.AddData(
                key: nameof(SigningAction.TenantId),
                values: "Does not match the signing session");

            var sequence = new MockSequence();

            var expectedException =
                new SigningSessionOrchestrationValidationException(
                    message: "Signing session orchestration validation error occurred, fix the errors and try again.",
                    innerException: invalidSigningSessionOrchestrationException);

            this.signingSessionProcessingServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSigningSessionByIdAsync(someAction.SigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedSigningSession);

            // when
            ValueTask<SigningSession> signDocumentTask =
                this.signingSessionOrchestrationService.SignDocumentAsync(
                    someAction, randomCancellationToken);

            SigningSessionOrchestrationValidationException actualException =
                await Assert.ThrowsAsync<SigningSessionOrchestrationValidationException>(
                    signDocumentTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingSessionProcessingServiceMock.Verify(service =>
                service.RetrieveSigningSessionByIdAsync(someAction.SigningSessionId, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(SigningSessionStatus.Created)]
        [InlineData(SigningSessionStatus.Declined)]
        [InlineData(SigningSessionStatus.Expired)]
        [InlineData(SigningSessionStatus.Cancelled)]
        public async Task ShouldThrowValidationExceptionOnSignIfSigningSessionIsNotInProgressAndLogItAsync(
            SigningSessionStatus invalidStatus)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningSession retrievedSigningSession =
                CreateRandomSigningSession(invalidStatus);

            SigningAction someAction = CreateRandomSigningAction(retrievedSigningSession);

            var invalidSigningSessionOrchestrationException =
                new InvalidSigningSessionOrchestrationException(
                    message: "Signing session is invalid, fix the errors and try again.");

            invalidSigningSessionOrchestrationException.AddData(
                key: nameof(SigningSession.Status),
                values: $"Signing session is {invalidStatus}");

            var sequence = new MockSequence();

            var expectedException =
                new SigningSessionOrchestrationValidationException(
                    message: "Signing session orchestration validation error occurred, fix the errors and try again.",
                    innerException: invalidSigningSessionOrchestrationException);

            this.signingSessionProcessingServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSigningSessionByIdAsync(someAction.SigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedSigningSession);

            // when
            ValueTask<SigningSession> signDocumentTask =
                this.signingSessionOrchestrationService.SignDocumentAsync(
                    someAction, randomCancellationToken);

            SigningSessionOrchestrationValidationException actualException =
                await Assert.ThrowsAsync<SigningSessionOrchestrationValidationException>(
                    signDocumentTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingSessionProcessingServiceMock.Verify(service =>
                service.RetrieveSigningSessionByIdAsync(someAction.SigningSessionId, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnSignIfSigningSessionIsExpiredAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();

            SigningSession retrievedSigningSession =
                CreateRandomSigningSession(SigningSessionStatus.InProgress);

            retrievedSigningSession.ExpirationDate = randomDateTimeOffset;
            SigningAction someAction = CreateRandomSigningAction(retrievedSigningSession);

            var invalidSigningSessionOrchestrationException =
                new InvalidSigningSessionOrchestrationException(
                    message: "Signing session is invalid, fix the errors and try again.");

            invalidSigningSessionOrchestrationException.AddData(
                key: nameof(SigningSession.ExpirationDate),
                values: "Signing session is expired");

            var sequence = new MockSequence();

            var expectedException =
                new SigningSessionOrchestrationValidationException(
                    message: "Signing session orchestration validation error occurred, fix the errors and try again.",
                    innerException: invalidSigningSessionOrchestrationException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.signingSessionProcessingServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSigningSessionByIdAsync(someAction.SigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedSigningSession);

            // when
            ValueTask<SigningSession> signDocumentTask =
                this.signingSessionOrchestrationService.SignDocumentAsync(
                    someAction, randomCancellationToken);

            SigningSessionOrchestrationValidationException actualException =
                await Assert.ThrowsAsync<SigningSessionOrchestrationValidationException>(
                    signDocumentTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.signingSessionProcessingServiceMock.Verify(service =>
                service.RetrieveSigningSessionByIdAsync(someAction.SigningSessionId, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnSignIfProviderHandlesSigningSessionAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningSession retrievedSigningSession = CreateRandomSigningSession(SigningSessionStatus.InProgress);
            SigningAction someAction = CreateRandomSigningAction(retrievedSigningSession);
            retrievedSigningSession.ProviderName = GetRandomString();

            var invalidSigningSessionOrchestrationException =
                new InvalidSigningSessionOrchestrationException(
                    message: "Signing session is invalid, fix the errors and try again.");

            invalidSigningSessionOrchestrationException.AddData(
                key: nameof(SigningAction.ProviderName),
                values: $"Signing session is handled by {retrievedSigningSession.ProviderName}");

            var sequence = new MockSequence();

            var expectedException =
                new SigningSessionOrchestrationValidationException(
                    message: "Signing session orchestration validation error occurred, fix the errors and try again.",
                    innerException: invalidSigningSessionOrchestrationException);

            this.signingSessionProcessingServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSigningSessionByIdAsync(someAction.SigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedSigningSession);

            // when
            ValueTask<SigningSession> signDocumentTask =
                this.signingSessionOrchestrationService.SignDocumentAsync(
                    someAction, randomCancellationToken);

            SigningSessionOrchestrationValidationException actualException =
                await Assert.ThrowsAsync<SigningSessionOrchestrationValidationException>(
                    signDocumentTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingSessionProcessingServiceMock.Verify(service =>
                service.RetrieveSigningSessionByIdAsync(someAction.SigningSessionId, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
