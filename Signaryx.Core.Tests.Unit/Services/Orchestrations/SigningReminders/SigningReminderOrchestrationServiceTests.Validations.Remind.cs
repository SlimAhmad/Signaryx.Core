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
using Signaryx.Abstractions.SigningReminders;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningReminders.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Orchestrations.SigningReminders
{
    public partial class SigningReminderOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnRemindIfIdsAreInvalidAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid invalidTenantId = Guid.Empty;
            Guid invalidSigningSessionId = Guid.Empty;

            var invalidSigningReminderOrchestrationException =
                new InvalidSigningReminderOrchestrationException(
                    message: "Signing reminder is invalid, fix the errors and try again.");

            invalidSigningReminderOrchestrationException.AddData(
                key: nameof(SigningReminder.TenantId),
                values: "Required");

            invalidSigningReminderOrchestrationException.AddData(
                key: nameof(SigningReminder.SigningSessionId),
                values: "Required");

            var expectedException =
                new SigningReminderOrchestrationValidationException(
                    message: "Signing reminder orchestration validation error occurred, fix the errors and try again.",
                    innerException: invalidSigningReminderOrchestrationException);

            // when
            ValueTask<List<Participant>> remindSignersTask =
                this.signingReminderOrchestrationService.RemindSignersAsync(
                    invalidTenantId, invalidSigningSessionId, randomCancellationToken);

            SigningReminderOrchestrationValidationException actualException =
                await Assert.ThrowsAsync<SigningReminderOrchestrationValidationException>(
                    remindSignersTask.AsTask);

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
        public async Task ShouldThrowValidationExceptionOnRemindIfTenantIsDifferentAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            SigningSession retrievedSigningSession = CreateSigningSession(randomDateTimeOffset.AddDays(-2));
            Guid someTenantId = Guid.NewGuid();
            Guid someSigningSessionId = retrievedSigningSession.Id;

            var invalidSigningReminderOrchestrationException =
                new InvalidSigningReminderOrchestrationException(
                    message: "Signing reminder is invalid, fix the errors and try again.");

            invalidSigningReminderOrchestrationException.AddData(
                key: nameof(SigningSession.TenantId),
                values: "Does not match the signing session");

            var expectedException =
                new SigningReminderOrchestrationValidationException(
                    message: "Signing reminder orchestration validation error occurred, fix the errors and try again.",
                    innerException: invalidSigningReminderOrchestrationException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.signingSessionServiceMock.Setup(service =>
                service.RetrieveSigningSessionByIdAsync(someSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedSigningSession);

            // when
            ValueTask<List<Participant>> remindSignersTask =
                this.signingReminderOrchestrationService.RemindSignersAsync(
                    someTenantId, someSigningSessionId, randomCancellationToken);

            SigningReminderOrchestrationValidationException actualException =
                await Assert.ThrowsAsync<SigningReminderOrchestrationValidationException>(
                    remindSignersTask.AsTask);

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

        [Theory]
        [InlineData(SigningSessionStatus.Created)]
        [InlineData(SigningSessionStatus.Completed)]
        [InlineData(SigningSessionStatus.Declined)]
        [InlineData(SigningSessionStatus.Expired)]
        [InlineData(SigningSessionStatus.Cancelled)]
        public async Task ShouldThrowValidationExceptionOnRemindIfSigningSessionIsNotInProgressAndLogItAsync(
            SigningSessionStatus invalidStatus)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            SigningSession retrievedSigningSession = CreateSigningSession(randomDateTimeOffset.AddDays(-2));
            retrievedSigningSession.Status = invalidStatus;
            Guid someTenantId = retrievedSigningSession.TenantId;
            Guid someSigningSessionId = retrievedSigningSession.Id;

            var invalidSigningReminderOrchestrationException =
                new InvalidSigningReminderOrchestrationException(
                    message: "Signing reminder is invalid, fix the errors and try again.");

            invalidSigningReminderOrchestrationException.AddData(
                key: nameof(SigningSession.Status),
                values: $"Signing session is {invalidStatus}");

            var expectedException =
                new SigningReminderOrchestrationValidationException(
                    message: "Signing reminder orchestration validation error occurred, fix the errors and try again.",
                    innerException: invalidSigningReminderOrchestrationException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.signingSessionServiceMock.Setup(service =>
                service.RetrieveSigningSessionByIdAsync(someSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedSigningSession);

            // when
            ValueTask<List<Participant>> remindSignersTask =
                this.signingReminderOrchestrationService.RemindSignersAsync(
                    someTenantId, someSigningSessionId, randomCancellationToken);

            SigningReminderOrchestrationValidationException actualException =
                await Assert.ThrowsAsync<SigningReminderOrchestrationValidationException>(
                    remindSignersTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingSessionServiceMock.Verify(service =>
                service.RetrieveSigningSessionByIdAsync(someSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnRemindIfSigningSessionIsExpiredAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            SigningSession retrievedSigningSession = CreateSigningSession(randomDateTimeOffset.AddDays(-2));
            retrievedSigningSession.ExpirationDate = randomDateTimeOffset;
            Guid someTenantId = retrievedSigningSession.TenantId;
            Guid someSigningSessionId = retrievedSigningSession.Id;

            var invalidSigningReminderOrchestrationException =
                new InvalidSigningReminderOrchestrationException(
                    message: "Signing reminder is invalid, fix the errors and try again.");

            invalidSigningReminderOrchestrationException.AddData(
                key: nameof(SigningSession.ExpirationDate),
                values: "Signing session is expired");

            var expectedException =
                new SigningReminderOrchestrationValidationException(
                    message: "Signing reminder orchestration validation error occurred, fix the errors and try again.",
                    innerException: invalidSigningReminderOrchestrationException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.signingSessionServiceMock.Setup(service =>
                service.RetrieveSigningSessionByIdAsync(someSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedSigningSession);

            // when
            ValueTask<List<Participant>> remindSignersTask =
                this.signingReminderOrchestrationService.RemindSignersAsync(
                    someTenantId, someSigningSessionId, randomCancellationToken);

            SigningReminderOrchestrationValidationException actualException =
                await Assert.ThrowsAsync<SigningReminderOrchestrationValidationException>(
                    remindSignersTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingSessionServiceMock.Verify(service =>
                service.RetrieveSigningSessionByIdAsync(someSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnRemindIfProviderHandlesSigningSessionAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            SigningSession retrievedSigningSession = CreateSigningSession(randomDateTimeOffset.AddDays(-2));
            retrievedSigningSession.ProviderName = GetRandomString();
            Guid someTenantId = retrievedSigningSession.TenantId;
            Guid someSigningSessionId = retrievedSigningSession.Id;

            var invalidSigningReminderOrchestrationException =
                new InvalidSigningReminderOrchestrationException(
                    message: "Signing reminder is invalid, fix the errors and try again.");

            invalidSigningReminderOrchestrationException.AddData(
                key: nameof(SigningSession.ProviderName),
                values: $"Signing session is handled by {retrievedSigningSession.ProviderName}");

            var expectedException =
                new SigningReminderOrchestrationValidationException(
                    message: "Signing reminder orchestration validation error occurred, fix the errors and try again.",
                    innerException: invalidSigningReminderOrchestrationException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.signingSessionServiceMock.Setup(service =>
                service.RetrieveSigningSessionByIdAsync(someSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedSigningSession);

            // when
            ValueTask<List<Participant>> remindSignersTask =
                this.signingReminderOrchestrationService.RemindSignersAsync(
                    someTenantId, someSigningSessionId, randomCancellationToken);

            SigningReminderOrchestrationValidationException actualException =
                await Assert.ThrowsAsync<SigningReminderOrchestrationValidationException>(
                    remindSignersTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingSessionServiceMock.Verify(service =>
                service.RetrieveSigningSessionByIdAsync(someSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
