// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.Participants.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.Participants
{
    public partial class ParticipantServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnModifyIfParticipantIsNullAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Participant nullParticipant = null;

            var nullParticipantException =
                new NullParticipantException(
                    message: "Participant is null.");

            var expectedParticipantValidationException =
                new ParticipantValidationException(
                    message: "Participant validation error occurred, fix the errors and try again.",
                    innerException: nullParticipantException);

            // when
            ValueTask<Participant> modifyParticipantTask =
                this.participantService.ModifyParticipantAsync(
                    nullParticipant, randomCancellationToken);

            ParticipantValidationException actualParticipantValidationException =
                await Assert.ThrowsAsync<ParticipantValidationException>(
                    modifyParticipantTask.AsTask);

            // then
            actualParticipantValidationException.Should()
                .BeEquivalentTo(expectedParticipantValidationException);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateParticipantAsync(
                    It.IsAny<Participant>(), It.IsAny<Participant>(), It.IsAny<CancellationToken>()),
                        Times.Never);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedParticipantValidationException))),
                        Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnModifyIfParticipantIsInvalidAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            var invalidParticipant = new Participant();
            invalidParticipant.Status = ParticipantStatus.Signed;

            var invalidParticipantException =
                new InvalidParticipantException(
                    message: "Participant is invalid, fix the errors and try again.");

            invalidParticipantException.AddData(
                key: nameof(Participant.Id),
                values: "Required");

            invalidParticipantException.AddData(
                key: nameof(Participant.CompletedDate),
                values: "Required");

            var expectedParticipantValidationException =
                new ParticipantValidationException(
                    message: "Participant validation error occurred, fix the errors and try again.",
                    innerException: invalidParticipantException);

            // when
            ValueTask<Participant> modifyParticipantTask =
                this.participantService.ModifyParticipantAsync(
                    invalidParticipant, randomCancellationToken);

            ParticipantValidationException actualParticipantValidationException =
                await Assert.ThrowsAsync<ParticipantValidationException>(
                    modifyParticipantTask.AsTask);

            // then
            actualParticipantValidationException.Should()
                .BeEquivalentTo(expectedParticipantValidationException);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateParticipantAsync(
                    It.IsAny<Participant>(), It.IsAny<Participant>(), It.IsAny<CancellationToken>()),
                        Times.Never);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedParticipantValidationException))),
                        Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(-61)]
        [InlineData(61)]
        public async Task ShouldThrowValidationExceptionOnModifyIfCompletedDateIsNotRecentAndLogItAsync(
            int secondsFromNow)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            DateTimeOffset invalidDate = randomDateTimeOffset.AddSeconds(secondsFromNow);
            Participant invalidParticipant = CreateRandomModifiedParticipant(invalidDate);

            var invalidParticipantException =
                new InvalidParticipantException(
                    message: "Participant is invalid, fix the errors and try again.");

            invalidParticipantException.AddData(
                key: nameof(Participant.CompletedDate),
                values: "Date is not recent");

            var expectedParticipantValidationException =
                new ParticipantValidationException(
                    message: "Participant validation error occurred, fix the errors and try again.",
                    innerException: invalidParticipantException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            // when
            ValueTask<Participant> modifyParticipantTask =
                this.participantService.ModifyParticipantAsync(
                    invalidParticipant, randomCancellationToken);

            ParticipantValidationException actualParticipantValidationException =
                await Assert.ThrowsAsync<ParticipantValidationException>(
                    modifyParticipantTask.AsTask);

            // then
            actualParticipantValidationException.Should()
                .BeEquivalentTo(expectedParticipantValidationException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateParticipantAsync(
                    It.IsAny<Participant>(), It.IsAny<Participant>(), It.IsAny<CancellationToken>()),
                        Times.Never);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedParticipantValidationException))),
                        Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnModifyIfParticipantIsNotFoundAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            Participant someParticipant = CreateRandomModifiedParticipant(randomDateTimeOffset);
            Participant noParticipant = null;

            var notFoundParticipantException =
                new NotFoundParticipantException(
                    message: $"Participant with id {someParticipant.Id} was not found.");

            var expectedParticipantValidationException =
                new ParticipantValidationException(
                    message: "Participant validation error occurred, fix the errors and try again.",
                    innerException: notFoundParticipantException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectParticipantByIdAsync(someParticipant.Id, randomCancellationToken))
                    .ReturnsAsync(noParticipant);

            // when
            ValueTask<Participant> modifyParticipantTask =
                this.participantService.ModifyParticipantAsync(
                    someParticipant, randomCancellationToken);

            ParticipantValidationException actualParticipantValidationException =
                await Assert.ThrowsAsync<ParticipantValidationException>(
                    modifyParticipantTask.AsTask);

            // then
            actualParticipantValidationException.Should()
                .BeEquivalentTo(expectedParticipantValidationException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectParticipantByIdAsync(someParticipant.Id, randomCancellationToken),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateParticipantAsync(
                    It.IsAny<Participant>(), It.IsAny<Participant>(), It.IsAny<CancellationToken>()),
                        Times.Never);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedParticipantValidationException))),
                        Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnModifyIfOtherDetailsChangedAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            Participant invalidParticipant = CreateRandomModifiedParticipant(randomDateTimeOffset);

            Participant storageParticipant =
                CreateRandomParticipant(randomDateTimeOffset.AddDays(-2));

            storageParticipant.RequiresCode = invalidParticipant.RequiresCode;
            storageParticipant.Id = invalidParticipant.Id;

            var invalidParticipantException =
                new InvalidParticipantException(
                    message: "Participant is invalid, fix the errors and try again.");

            invalidParticipantException.AddData(
                key: nameof(Participant.TenantId),
                values: "Must not change");

            invalidParticipantException.AddData(
                key: nameof(Participant.SigningSessionId),
                values: "Must not change");

            invalidParticipantException.AddData(
                key: nameof(Participant.Name),
                values: "Must not change");

            invalidParticipantException.AddData(
                key: nameof(Participant.Email),
                values: "Must not change");

            invalidParticipantException.AddData(
                key: nameof(Participant.Role),
                values: "Must not change");

            invalidParticipantException.AddData(
                key: nameof(Participant.SigningOrder),
                values: "Must not change");

            invalidParticipantException.AddData(
                key: nameof(Participant.CreatedDate),
                values: "Must not change");

            var expectedParticipantValidationException =
                new ParticipantValidationException(
                    message: "Participant validation error occurred, fix the errors and try again.",
                    innerException: invalidParticipantException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectParticipantByIdAsync(invalidParticipant.Id, randomCancellationToken))
                    .ReturnsAsync(storageParticipant);

            // when
            ValueTask<Participant> modifyParticipantTask =
                this.participantService.ModifyParticipantAsync(
                    invalidParticipant, randomCancellationToken);

            ParticipantValidationException actualParticipantValidationException =
                await Assert.ThrowsAsync<ParticipantValidationException>(
                    modifyParticipantTask.AsTask);

            // then
            actualParticipantValidationException.Should()
                .BeEquivalentTo(expectedParticipantValidationException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectParticipantByIdAsync(invalidParticipant.Id, randomCancellationToken),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateParticipantAsync(
                    It.IsAny<Participant>(), It.IsAny<Participant>(), It.IsAny<CancellationToken>()),
                        Times.Never);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedParticipantValidationException))),
                        Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnModifyIfParticipantIsAlreadyCompletedAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            Participant invalidParticipant = CreateRandomModifiedParticipant(randomDateTimeOffset);
            Participant storageParticipant = invalidParticipant.DeepClone();
            storageParticipant.Status = ParticipantStatus.Declined;

            var invalidParticipantException =
                new InvalidParticipantException(
                    message: "Participant is invalid, fix the errors and try again.");

            invalidParticipantException.AddData(
                key: nameof(Participant.Status),
                values: "Already signed or declined");

            var expectedParticipantValidationException =
                new ParticipantValidationException(
                    message: "Participant validation error occurred, fix the errors and try again.",
                    innerException: invalidParticipantException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectParticipantByIdAsync(invalidParticipant.Id, randomCancellationToken))
                    .ReturnsAsync(storageParticipant);

            // when
            ValueTask<Participant> modifyParticipantTask =
                this.participantService.ModifyParticipantAsync(
                    invalidParticipant, randomCancellationToken);

            ParticipantValidationException actualParticipantValidationException =
                await Assert.ThrowsAsync<ParticipantValidationException>(
                    modifyParticipantTask.AsTask);

            // then
            actualParticipantValidationException.Should()
                .BeEquivalentTo(expectedParticipantValidationException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectParticipantByIdAsync(invalidParticipant.Id, randomCancellationToken),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateParticipantAsync(
                    It.IsAny<Participant>(), It.IsAny<Participant>(), It.IsAny<CancellationToken>()),
                        Times.Never);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedParticipantValidationException))),
                        Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnModifyIfConfirmationIsInvalidAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            var invalidParticipant = new Participant();
            invalidParticipant.CompletedDate = GetRandomDateTimeOffset();

            var invalidParticipantException =
                new InvalidParticipantException(
                    message: "Participant is invalid, fix the errors and try again.");

            invalidParticipantException.AddData(
                key: nameof(Participant.Id),
                values: "Required");

            invalidParticipantException.AddData(
                key: nameof(Participant.ConfirmedDate),
                values: "Required");

            invalidParticipantException.AddData(
                key: nameof(Participant.CompletedDate),
                values: "Must be empty until signed or declined");

            var expectedParticipantValidationException =
                new ParticipantValidationException(
                    message: "Participant validation error occurred, fix the errors and try again.",
                    innerException: invalidParticipantException);

            // when
            ValueTask<Participant> modifyParticipantTask =
                this.participantService.ModifyParticipantAsync(
                    invalidParticipant, randomCancellationToken);

            ParticipantValidationException actualParticipantValidationException =
                await Assert.ThrowsAsync<ParticipantValidationException>(
                    modifyParticipantTask.AsTask);

            // then
            actualParticipantValidationException.Should()
                .BeEquivalentTo(expectedParticipantValidationException);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateParticipantAsync(
                    It.IsAny<Participant>(), It.IsAny<Participant>(), It.IsAny<CancellationToken>()),
                        Times.Never);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedParticipantValidationException))),
                        Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(-61)]
        [InlineData(61)]
        public async Task ShouldThrowValidationExceptionOnModifyIfConfirmedDateIsNotRecentAndLogItAsync(
            int secondsFromNow)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            DateTimeOffset invalidDate = randomDateTimeOffset.AddSeconds(secondsFromNow);
            Participant invalidParticipant = CreateRandomConfirmedParticipant(invalidDate);

            var invalidParticipantException =
                new InvalidParticipantException(
                    message: "Participant is invalid, fix the errors and try again.");

            invalidParticipantException.AddData(
                key: nameof(Participant.ConfirmedDate),
                values: "Date is not recent");

            var expectedParticipantValidationException =
                new ParticipantValidationException(
                    message: "Participant validation error occurred, fix the errors and try again.",
                    innerException: invalidParticipantException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            // when
            ValueTask<Participant> modifyParticipantTask =
                this.participantService.ModifyParticipantAsync(
                    invalidParticipant, randomCancellationToken);

            ParticipantValidationException actualParticipantValidationException =
                await Assert.ThrowsAsync<ParticipantValidationException>(
                    modifyParticipantTask.AsTask);

            // then
            actualParticipantValidationException.Should()
                .BeEquivalentTo(expectedParticipantValidationException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateParticipantAsync(
                    It.IsAny<Participant>(), It.IsAny<Participant>(), It.IsAny<CancellationToken>()),
                        Times.Never);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedParticipantValidationException))),
                        Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnModifyIfRequiresCodeChangedAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            Participant invalidParticipant = CreateRandomModifiedParticipant(randomDateTimeOffset);
            Participant storageParticipant = invalidParticipant.DeepClone();
            storageParticipant.Status = ParticipantStatus.Pending;
            storageParticipant.RequiresCode = !invalidParticipant.RequiresCode;

            var invalidParticipantException =
                new InvalidParticipantException(
                    message: "Participant is invalid, fix the errors and try again.");

            invalidParticipantException.AddData(
                key: nameof(Participant.RequiresCode),
                values: "Must not change");

            var expectedParticipantValidationException =
                new ParticipantValidationException(
                    message: "Participant validation error occurred, fix the errors and try again.",
                    innerException: invalidParticipantException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectParticipantByIdAsync(invalidParticipant.Id, randomCancellationToken))
                    .ReturnsAsync(storageParticipant);

            // when
            ValueTask<Participant> modifyParticipantTask =
                this.participantService.ModifyParticipantAsync(
                    invalidParticipant, randomCancellationToken);

            ParticipantValidationException actualParticipantValidationException =
                await Assert.ThrowsAsync<ParticipantValidationException>(
                    modifyParticipantTask.AsTask);

            // then
            actualParticipantValidationException.Should()
                .BeEquivalentTo(expectedParticipantValidationException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectParticipantByIdAsync(invalidParticipant.Id, randomCancellationToken),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateParticipantAsync(
                    It.IsAny<Participant>(), It.IsAny<Participant>(), It.IsAny<CancellationToken>()),
                        Times.Never);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedParticipantValidationException))),
                        Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnModifyIfConfirmedDateChangedOnCompletionAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            Participant invalidParticipant = CreateRandomModifiedParticipant(randomDateTimeOffset);
            Participant storageParticipant = invalidParticipant.DeepClone();
            storageParticipant.Status = ParticipantStatus.Pending;
            storageParticipant.ConfirmedDate = randomDateTimeOffset.AddMinutes(-5);

            var invalidParticipantException =
                new InvalidParticipantException(
                    message: "Participant is invalid, fix the errors and try again.");

            invalidParticipantException.AddData(
                key: nameof(Participant.ConfirmedDate),
                values: "Must not change");

            var expectedParticipantValidationException =
                new ParticipantValidationException(
                    message: "Participant validation error occurred, fix the errors and try again.",
                    innerException: invalidParticipantException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectParticipantByIdAsync(invalidParticipant.Id, randomCancellationToken))
                    .ReturnsAsync(storageParticipant);

            // when
            ValueTask<Participant> modifyParticipantTask =
                this.participantService.ModifyParticipantAsync(
                    invalidParticipant, randomCancellationToken);

            ParticipantValidationException actualParticipantValidationException =
                await Assert.ThrowsAsync<ParticipantValidationException>(
                    modifyParticipantTask.AsTask);

            // then
            actualParticipantValidationException.Should()
                .BeEquivalentTo(expectedParticipantValidationException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectParticipantByIdAsync(invalidParticipant.Id, randomCancellationToken),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateParticipantAsync(
                    It.IsAny<Participant>(), It.IsAny<Participant>(), It.IsAny<CancellationToken>()),
                        Times.Never);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedParticipantValidationException))),
                        Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(-61)]
        [InlineData(61)]
        public async Task ShouldThrowValidationExceptionOnModifyIfRemindedDateIsNotRecentAndLogItAsync(
            int secondsFromNow)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            DateTimeOffset invalidDate = randomDateTimeOffset.AddSeconds(secondsFromNow);
            Participant invalidParticipant = CreateRandomRemindedParticipant(invalidDate);

            var invalidParticipantException =
                new InvalidParticipantException(
                    message: "Participant is invalid, fix the errors and try again.");

            invalidParticipantException.AddData(
                key: nameof(Participant.RemindedDate),
                values: "Date is not recent");

            var expectedParticipantValidationException =
                new ParticipantValidationException(
                    message: "Participant validation error occurred, fix the errors and try again.",
                    innerException: invalidParticipantException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            // when
            ValueTask<Participant> modifyParticipantTask =
                this.participantService.ModifyParticipantAsync(
                    invalidParticipant, randomCancellationToken);

            ParticipantValidationException actualParticipantValidationException =
                await Assert.ThrowsAsync<ParticipantValidationException>(
                    modifyParticipantTask.AsTask);

            // then
            actualParticipantValidationException.Should()
                .BeEquivalentTo(expectedParticipantValidationException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateParticipantAsync(
                    It.IsAny<Participant>(), It.IsAny<Participant>(), It.IsAny<CancellationToken>()),
                        Times.Never);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedParticipantValidationException))),
                        Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnModifyIfRemindedDateChangedOnCompletionAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            Participant invalidParticipant = CreateRandomModifiedParticipant(randomDateTimeOffset);
            Participant storageParticipant = invalidParticipant.DeepClone();
            storageParticipant.Status = ParticipantStatus.Pending;
            storageParticipant.RemindedDate = randomDateTimeOffset.AddDays(-1);

            var invalidParticipantException =
                new InvalidParticipantException(
                    message: "Participant is invalid, fix the errors and try again.");

            invalidParticipantException.AddData(
                key: nameof(Participant.RemindedDate),
                values: "Must not change");

            var expectedParticipantValidationException =
                new ParticipantValidationException(
                    message: "Participant validation error occurred, fix the errors and try again.",
                    innerException: invalidParticipantException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectParticipantByIdAsync(invalidParticipant.Id, randomCancellationToken))
                    .ReturnsAsync(storageParticipant);

            // when
            ValueTask<Participant> modifyParticipantTask =
                this.participantService.ModifyParticipantAsync(
                    invalidParticipant, randomCancellationToken);

            ParticipantValidationException actualParticipantValidationException =
                await Assert.ThrowsAsync<ParticipantValidationException>(
                    modifyParticipantTask.AsTask);

            // then
            actualParticipantValidationException.Should()
                .BeEquivalentTo(expectedParticipantValidationException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectParticipantByIdAsync(invalidParticipant.Id, randomCancellationToken),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateParticipantAsync(
                    It.IsAny<Participant>(), It.IsAny<Participant>(), It.IsAny<CancellationToken>()),
                        Times.Never);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedParticipantValidationException))),
                        Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnModifyIfConfirmedDateChangedOnReminderAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            Participant invalidParticipant = CreateRandomRemindedParticipant(randomDateTimeOffset);
            Participant storageParticipant = invalidParticipant.DeepClone();
            storageParticipant.Status = ParticipantStatus.Pending;
            storageParticipant.RemindedDate = null;
            storageParticipant.ConfirmedDate = randomDateTimeOffset.AddDays(-6);

            var invalidParticipantException =
                new InvalidParticipantException(
                    message: "Participant is invalid, fix the errors and try again.");

            invalidParticipantException.AddData(
                key: nameof(Participant.ConfirmedDate),
                values: "Must not change");

            var expectedParticipantValidationException =
                new ParticipantValidationException(
                    message: "Participant validation error occurred, fix the errors and try again.",
                    innerException: invalidParticipantException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectParticipantByIdAsync(invalidParticipant.Id, randomCancellationToken))
                    .ReturnsAsync(storageParticipant);

            // when
            ValueTask<Participant> modifyParticipantTask =
                this.participantService.ModifyParticipantAsync(
                    invalidParticipant, randomCancellationToken);

            ParticipantValidationException actualParticipantValidationException =
                await Assert.ThrowsAsync<ParticipantValidationException>(
                    modifyParticipantTask.AsTask);

            // then
            actualParticipantValidationException.Should()
                .BeEquivalentTo(expectedParticipantValidationException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectParticipantByIdAsync(invalidParticipant.Id, randomCancellationToken),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateParticipantAsync(
                    It.IsAny<Participant>(), It.IsAny<Participant>(), It.IsAny<CancellationToken>()),
                        Times.Never);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedParticipantValidationException))),
                        Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnModifyIfAlreadyRemindedAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            Participant invalidParticipant = CreateRandomRemindedParticipant(randomDateTimeOffset);
            Participant storageParticipant = invalidParticipant.DeepClone();
            storageParticipant.Status = ParticipantStatus.Pending;
            storageParticipant.RemindedDate = randomDateTimeOffset.AddHours(-23).AddSeconds(1);

            var invalidParticipantException =
                new InvalidParticipantException(
                    message: "Participant is invalid, fix the errors and try again.");

            invalidParticipantException.AddData(
                key: nameof(Participant.RemindedDate),
                values: "Already reminded in the last 23 hours");

            var expectedParticipantValidationException =
                new ParticipantValidationException(
                    message: "Participant validation error occurred, fix the errors and try again.",
                    innerException: invalidParticipantException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectParticipantByIdAsync(invalidParticipant.Id, randomCancellationToken))
                    .ReturnsAsync(storageParticipant);

            // when
            ValueTask<Participant> modifyParticipantTask =
                this.participantService.ModifyParticipantAsync(
                    invalidParticipant, randomCancellationToken);

            ParticipantValidationException actualParticipantValidationException =
                await Assert.ThrowsAsync<ParticipantValidationException>(
                    modifyParticipantTask.AsTask);

            // then
            actualParticipantValidationException.Should()
                .BeEquivalentTo(expectedParticipantValidationException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectParticipantByIdAsync(invalidParticipant.Id, randomCancellationToken),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateParticipantAsync(
                    It.IsAny<Participant>(), It.IsAny<Participant>(), It.IsAny<CancellationToken>()),
                        Times.Never);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedParticipantValidationException))),
                        Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
