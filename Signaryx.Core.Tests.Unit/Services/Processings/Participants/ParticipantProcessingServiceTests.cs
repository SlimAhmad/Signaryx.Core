// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Linq.Expressions;
using KellermanSoftware.CompareNetObjects;
using Moq;
using Signaryx.Core.Brokers.DateTimes;
using Signaryx.Core.Brokers.Loggings;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.Participants.Exceptions;
using Signaryx.Core.Services.Foundations.Participants;
using Signaryx.Core.Services.Processings.Participants;
using Tynamix.ObjectFiller;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Services.Processings.Participants
{
    public partial class ParticipantProcessingServiceTests
    {
        private readonly Mock<IParticipantService> participantServiceMock;
        private readonly Mock<IDateTimeBroker> dateTimeBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly IParticipantProcessingService participantProcessingService;

        public ParticipantProcessingServiceTests()
        {
            this.participantServiceMock = new Mock<IParticipantService>();
            this.dateTimeBrokerMock = new Mock<IDateTimeBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.participantProcessingService = new ParticipantProcessingService(
                participantService: this.participantServiceMock.Object,
                dateTimeBroker: this.dateTimeBrokerMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        private void VerifyNoOtherCalls()
        {
            this.participantServiceMock.VerifyNoOtherCalls();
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

        private static Participant CreateRandomParticipant(
            Guid signingSessionId,
            int signingOrder = 1,
            ParticipantStatus status = ParticipantStatus.Pending)
        {
            var filler = new Filler<Participant>();

            filler.Setup()
                .OnType<Guid>().Use(Guid.NewGuid)
                .OnType<DateTimeOffset>().Use(GetRandomDateTimeOffset())
                .OnType<DateTimeOffset?>().IgnoreIt()
                .OnType<ParticipantStatus>().Use(status)
                .OnProperty(participant => participant.SigningOrder).Use(signingOrder)
                .OnProperty(participant => participant.RequiresCode).Use(false)
                .OnProperty(participant => participant.SigningSessionId).Use(signingSessionId);

            return filler.Create();
        }

        public static TheoryData<Xeption> DependencyValidationExceptions()
        {
            var innerException = new Xeption(message: GetRandomString());

            return new TheoryData<Xeption>
            {
                new ParticipantValidationException(
                    message: GetRandomString(),
                    innerException),

                new ParticipantDependencyValidationException(
                    message: GetRandomString(),
                    innerException)
            };
        }

        public static TheoryData<Xeption> DependencyExceptions()
        {
            var innerException = new Xeption(message: GetRandomString());

            return new TheoryData<Xeption>
            {
                new ParticipantDependencyException(
                    message: GetRandomString(),
                    innerException),

                new ParticipantServiceException(
                    message: GetRandomString(),
                    innerException)
            };
        }
    }
}
