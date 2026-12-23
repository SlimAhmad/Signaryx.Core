// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Linq.Expressions;
using Force.DeepCloner;
using KellermanSoftware.CompareNetObjects;
using Moq;
using Signaryx.Abstractions.SigningReminders;
using Signaryx.Core.Brokers.DateTimes;
using Signaryx.Core.Brokers.Loggings;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.Participants.Exceptions;
using Signaryx.Core.Models.Services.Foundations.SigningReminders.Exceptions;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Foundations.SigningSessions.Exceptions;
using Signaryx.Core.Services.Foundations.Participants;
using Signaryx.Core.Services.Foundations.SigningReminders;
using Signaryx.Core.Services.Foundations.SigningSessions;
using Signaryx.Core.Services.Orchestrations.SigningReminders;
using Tynamix.ObjectFiller;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Services.Orchestrations.SigningReminders
{
    public partial class SigningReminderOrchestrationServiceTests
    {
        private readonly Mock<ISigningSessionService> signingSessionServiceMock;
        private readonly Mock<IParticipantService> participantServiceMock;
        private readonly Mock<ISigningReminderService> signingReminderServiceMock;
        private readonly Mock<IDateTimeBroker> dateTimeBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly ISigningReminderOrchestrationService signingReminderOrchestrationService;

        public SigningReminderOrchestrationServiceTests()
        {
            this.signingSessionServiceMock = new Mock<ISigningSessionService>();
            this.participantServiceMock = new Mock<IParticipantService>();
            this.signingReminderServiceMock = new Mock<ISigningReminderService>();
            this.dateTimeBrokerMock = new Mock<IDateTimeBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.signingReminderOrchestrationService = new SigningReminderOrchestrationService(
                signingSessionService: this.signingSessionServiceMock.Object,
                participantService: this.participantServiceMock.Object,
                signingReminderService: this.signingReminderServiceMock.Object,
                dateTimeBroker: this.dateTimeBrokerMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        private void VerifyNoOtherCalls()
        {
            this.signingSessionServiceMock.VerifyNoOtherCalls();
            this.participantServiceMock.VerifyNoOtherCalls();
            this.signingReminderServiceMock.VerifyNoOtherCalls();
            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static DateTimeOffset GetRandomDateTimeOffset() =>
            new DateTimeRange(earliestDate: DateTime.UnixEpoch).GetValue();

        private static Expression<Func<Participant, bool>> SameParticipantAs(Participant expectedParticipant) =>
            actualParticipant => new CompareLogic().Compare(expectedParticipant, actualParticipant).AreEqual;

        private static Expression<Func<SigningReminder, bool>> SameReminderAs(SigningReminder expectedReminder) =>
            actualReminder => new CompareLogic().Compare(expectedReminder, actualReminder).AreEqual;

        private static SigningSession CreateSigningSession(
            DateTimeOffset startedDate,
            SigningSessionStatus status = SigningSessionStatus.InProgress)
        {
            return new SigningSession
            {
                Id = Guid.NewGuid(),
                TenantId = Guid.NewGuid(),
                Status = status,
                ExpirationDate = startedDate.AddDays(9),
                UpdatedDate = startedDate
            };
        }

        private static Participant CreateParticipant(int signingOrder, DateTimeOffset? completedDate = null)
        {
            return new Participant
            {
                Id = Guid.NewGuid(),
                Name = GetRandomString(),
                Email = GetRandomString(),
                SigningOrder = signingOrder,
                Status = completedDate is null ? ParticipantStatus.Pending : ParticipantStatus.Signed,
                CompletedDate = completedDate
            };
        }

        private static Participant CreateRemindedParticipant(Participant participant, DateTimeOffset remindedDate)
        {
            Participant remindedParticipant = participant.DeepClone();
            remindedParticipant.RemindedDate = remindedDate;

            return remindedParticipant;
        }

        private static SigningReminder CreateSigningReminder(
            SigningSession signingSession,
            Participant participant)
        {
            return new SigningReminder
            {
                TenantId = signingSession.TenantId,
                SigningSessionId = signingSession.Id,
                ParticipantId = participant.Id,
                Name = participant.Name,
                Email = participant.Email,
                ExpirationDate = signingSession.ExpirationDate
            };
        }

        public static TheoryData<Xeption> DependencyValidationExceptions()
        {
            var innerException = new Xeption(message: GetRandomString());

            return new TheoryData<Xeption>
            {
                new SigningSessionValidationException(
                    message: GetRandomString(),
                    innerException),

                new SigningSessionDependencyValidationException(
                    message: GetRandomString(),
                    innerException),

                new ParticipantValidationException(
                    message: GetRandomString(),
                    innerException),

                new ParticipantDependencyValidationException(
                    message: GetRandomString(),
                    innerException),

                new SigningReminderValidationException(
                    message: GetRandomString(),
                    innerException),

                new SigningReminderDependencyValidationException(
                    message: GetRandomString(),
                    innerException)
            };
        }

        public static TheoryData<Xeption> DependencyExceptions()
        {
            var innerException = new Xeption(message: GetRandomString());

            return new TheoryData<Xeption>
            {
                new SigningSessionDependencyException(
                    message: GetRandomString(),
                    innerException),

                new SigningSessionServiceException(
                    message: GetRandomString(),
                    innerException),

                new ParticipantDependencyException(
                    message: GetRandomString(),
                    innerException),

                new ParticipantServiceException(
                    message: GetRandomString(),
                    innerException),

                new SigningReminderDependencyException(
                    message: GetRandomString(),
                    innerException),

                new SigningReminderServiceException(
                    message: GetRandomString(),
                    innerException)
            };
        }
    }
}
