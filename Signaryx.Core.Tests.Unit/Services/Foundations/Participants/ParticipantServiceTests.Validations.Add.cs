// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.Participants.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.Participants
{
    public partial class ParticipantServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnAddIfParticipantIsNullAndLogItAsync()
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
            ValueTask<Participant> addParticipantTask =
                this.participantService.AddParticipantAsync(
                    nullParticipant, randomCancellationToken);

            ParticipantValidationException actualParticipantValidationException =
                await Assert.ThrowsAsync<ParticipantValidationException>(
                    addParticipantTask.AsTask);

            // then
            actualParticipantValidationException.Should()
                .BeEquivalentTo(expectedParticipantValidationException);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertParticipantAsync(
                    It.IsAny<Participant>(), It.IsAny<CancellationToken>()),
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
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public async Task ShouldThrowValidationExceptionOnAddIfParticipantIsInvalidAndLogItAsync(string invalidText)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            var invalidParticipant = new Participant
            {
                Name = invalidText,
                Email = invalidText
            };

            var invalidParticipantException =
                new InvalidParticipantException(
                    message: "Participant is invalid, fix the errors and try again.");

            invalidParticipantException.AddData(
                key: nameof(Participant.Id),
                values: "Required");

            invalidParticipantException.AddData(
                key: nameof(Participant.TenantId),
                values: "Required");

            invalidParticipantException.AddData(
                key: nameof(Participant.SigningSessionId),
                values: "Required");

            invalidParticipantException.AddData(
                key: nameof(Participant.Name),
                values: "Required");

            invalidParticipantException.AddData(
                key: nameof(Participant.Email),
                values: "Required");

            invalidParticipantException.AddData(
                key: nameof(Participant.SigningOrder),
                values: "Must be 1 or higher");

            invalidParticipantException.AddData(
                key: nameof(Participant.CreatedDate),
                values: "Required");

            var expectedParticipantValidationException =
                new ParticipantValidationException(
                    message: "Participant validation error occurred, fix the errors and try again.",
                    innerException: invalidParticipantException);

            // when
            ValueTask<Participant> addParticipantTask =
                this.participantService.AddParticipantAsync(
                    invalidParticipant, randomCancellationToken);

            ParticipantValidationException actualParticipantValidationException =
                await Assert.ThrowsAsync<ParticipantValidationException>(
                    addParticipantTask.AsTask);

            // then
            actualParticipantValidationException.Should()
                .BeEquivalentTo(expectedParticipantValidationException);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertParticipantAsync(
                    It.IsAny<Participant>(), It.IsAny<CancellationToken>()),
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
        public async Task ShouldThrowValidationExceptionOnAddIfTextIsTooLongAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Participant invalidParticipant = CreateRandomParticipant(GetRandomDateTimeOffset());
            invalidParticipant.Name = GetRandomStringWithLengthOf(256);
            invalidParticipant.Email = $"{new string('a', count: 309)}@example.com";
            invalidParticipant.Role = GetRandomStringWithLengthOf(256);

            var invalidParticipantException =
                new InvalidParticipantException(
                    message: "Participant is invalid, fix the errors and try again.");

            invalidParticipantException.AddData(
                key: nameof(Participant.Name),
                values: "Must be 255 characters or fewer");

            invalidParticipantException.AddData(
                key: nameof(Participant.Email),
                values: "Must be 320 characters or fewer");

            invalidParticipantException.AddData(
                key: nameof(Participant.Role),
                values: "Must be 255 characters or fewer");

            var expectedParticipantValidationException =
                new ParticipantValidationException(
                    message: "Participant validation error occurred, fix the errors and try again.",
                    innerException: invalidParticipantException);

            // when
            ValueTask<Participant> addParticipantTask =
                this.participantService.AddParticipantAsync(
                    invalidParticipant, randomCancellationToken);

            ParticipantValidationException actualParticipantValidationException =
                await Assert.ThrowsAsync<ParticipantValidationException>(
                    addParticipantTask.AsTask);

            // then
            actualParticipantValidationException.Should()
                .BeEquivalentTo(expectedParticipantValidationException);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertParticipantAsync(
                    It.IsAny<Participant>(), It.IsAny<CancellationToken>()),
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
        [InlineData("ada.obi")]
        [InlineData("ada.obi@")]
        [InlineData("Ada Obi <ada.obi@example.com>")]
        public async Task ShouldThrowValidationExceptionOnAddIfEmailIsNotAnAddressAndLogItAsync(string invalidEmail)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Participant invalidParticipant = CreateRandomParticipant(GetRandomDateTimeOffset());
            invalidParticipant.Email = invalidEmail;

            var invalidParticipantException =
                new InvalidParticipantException(
                    message: "Participant is invalid, fix the errors and try again.");

            invalidParticipantException.AddData(
                key: nameof(Participant.Email),
                values: "Must be an email address");

            var expectedParticipantValidationException =
                new ParticipantValidationException(
                    message: "Participant validation error occurred, fix the errors and try again.",
                    innerException: invalidParticipantException);

            // when
            ValueTask<Participant> addParticipantTask =
                this.participantService.AddParticipantAsync(
                    invalidParticipant, randomCancellationToken);

            ParticipantValidationException actualParticipantValidationException =
                await Assert.ThrowsAsync<ParticipantValidationException>(
                    addParticipantTask.AsTask);

            // then
            actualParticipantValidationException.Should()
                .BeEquivalentTo(expectedParticipantValidationException);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertParticipantAsync(
                    It.IsAny<Participant>(), It.IsAny<CancellationToken>()),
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
        public async Task ShouldThrowValidationExceptionOnAddIfAlreadyCompletedAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Participant invalidParticipant = CreateRandomParticipant(GetRandomDateTimeOffset());
            invalidParticipant.Status = ParticipantStatus.Signed;
            invalidParticipant.CompletedDate = invalidParticipant.CreatedDate;

            var invalidParticipantException =
                new InvalidParticipantException(
                    message: "Participant is invalid, fix the errors and try again.");

            invalidParticipantException.AddData(
                key: nameof(Participant.Status),
                values: "Must be Pending when added");

            invalidParticipantException.AddData(
                key: nameof(Participant.CompletedDate),
                values: "Must be empty when added");

            var expectedParticipantValidationException =
                new ParticipantValidationException(
                    message: "Participant validation error occurred, fix the errors and try again.",
                    innerException: invalidParticipantException);

            // when
            ValueTask<Participant> addParticipantTask =
                this.participantService.AddParticipantAsync(
                    invalidParticipant, randomCancellationToken);

            ParticipantValidationException actualParticipantValidationException =
                await Assert.ThrowsAsync<ParticipantValidationException>(
                    addParticipantTask.AsTask);

            // then
            actualParticipantValidationException.Should()
                .BeEquivalentTo(expectedParticipantValidationException);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertParticipantAsync(
                    It.IsAny<Participant>(), It.IsAny<CancellationToken>()),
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
        public async Task ShouldThrowValidationExceptionOnAddIfCreatedDateIsNotRecentAndLogItAsync(int secondsFromNow)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            DateTimeOffset invalidDate = randomDateTimeOffset.AddSeconds(secondsFromNow);
            Participant invalidParticipant = CreateRandomParticipant(invalidDate);

            var invalidParticipantException =
                new InvalidParticipantException(
                    message: "Participant is invalid, fix the errors and try again.");

            invalidParticipantException.AddData(
                key: nameof(Participant.CreatedDate),
                values: "Date is not recent");

            var expectedParticipantValidationException =
                new ParticipantValidationException(
                    message: "Participant validation error occurred, fix the errors and try again.",
                    innerException: invalidParticipantException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            // when
            ValueTask<Participant> addParticipantTask =
                this.participantService.AddParticipantAsync(
                    invalidParticipant, randomCancellationToken);

            ParticipantValidationException actualParticipantValidationException =
                await Assert.ThrowsAsync<ParticipantValidationException>(
                    addParticipantTask.AsTask);

            // then
            actualParticipantValidationException.Should()
                .BeEquivalentTo(expectedParticipantValidationException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertParticipantAsync(
                    It.IsAny<Participant>(), It.IsAny<CancellationToken>()),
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
        public async Task ShouldThrowValidationExceptionOnAddIfAlreadyConfirmedAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Participant invalidParticipant = CreateRandomParticipant(GetRandomDateTimeOffset());
            invalidParticipant.ConfirmedDate = invalidParticipant.CreatedDate;

            var invalidParticipantException =
                new InvalidParticipantException(
                    message: "Participant is invalid, fix the errors and try again.");

            invalidParticipantException.AddData(
                key: nameof(Participant.ConfirmedDate),
                values: "Must be empty when added");

            var expectedParticipantValidationException =
                new ParticipantValidationException(
                    message: "Participant validation error occurred, fix the errors and try again.",
                    innerException: invalidParticipantException);

            // when
            ValueTask<Participant> addParticipantTask =
                this.participantService.AddParticipantAsync(
                    invalidParticipant, randomCancellationToken);

            ParticipantValidationException actualParticipantValidationException =
                await Assert.ThrowsAsync<ParticipantValidationException>(
                    addParticipantTask.AsTask);

            // then
            actualParticipantValidationException.Should()
                .BeEquivalentTo(expectedParticipantValidationException);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertParticipantAsync(
                    It.IsAny<Participant>(), It.IsAny<CancellationToken>()),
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
        public async Task ShouldThrowValidationExceptionOnAddIfAlreadyRemindedAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Participant invalidParticipant = CreateRandomParticipant(GetRandomDateTimeOffset());
            invalidParticipant.RemindedDate = invalidParticipant.CreatedDate;

            var invalidParticipantException =
                new InvalidParticipantException(
                    message: "Participant is invalid, fix the errors and try again.");

            invalidParticipantException.AddData(
                key: nameof(Participant.RemindedDate),
                values: "Must be empty when added");

            var expectedParticipantValidationException =
                new ParticipantValidationException(
                    message: "Participant validation error occurred, fix the errors and try again.",
                    innerException: invalidParticipantException);

            // when
            ValueTask<Participant> addParticipantTask =
                this.participantService.AddParticipantAsync(
                    invalidParticipant, randomCancellationToken);

            ParticipantValidationException actualParticipantValidationException =
                await Assert.ThrowsAsync<ParticipantValidationException>(
                    addParticipantTask.AsTask);

            // then
            actualParticipantValidationException.Should()
                .BeEquivalentTo(expectedParticipantValidationException);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertParticipantAsync(
                    It.IsAny<Participant>(), It.IsAny<CancellationToken>()),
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
