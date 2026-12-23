// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Data.Common;
using System.Linq.Expressions;
using Force.DeepCloner;
using Moq;
using Signaryx.Core.Brokers.DateTimes;
using Signaryx.Core.Brokers.Loggings;
using Signaryx.Core.Brokers.Storages;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Services.Foundations.Participants;
using Tynamix.ObjectFiller;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.Participants
{
    public partial class ParticipantServiceTests
    {
        private readonly Mock<IStorageBroker> storageBrokerMock;
        private readonly Mock<IDateTimeBroker> dateTimeBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly IParticipantService participantService;

        public ParticipantServiceTests()
        {
            this.storageBrokerMock = new Mock<IStorageBroker>();
            this.dateTimeBrokerMock = new Mock<IDateTimeBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.participantService = new ParticipantService(
                storageBroker: this.storageBrokerMock.Object,
                dateTimeBroker: this.dateTimeBrokerMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private static DbException CreateDbException() =>
            new Mock<DbException>(GetRandomString()) { CallBase = true }.Object;

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static string GetRandomStringWithLengthOf(int length) =>
            new MnemonicString(wordCount: 1, wordMinLength: length, wordMaxLength: length).GetValue();

        private static string GetRandomEmail() =>
            $"{Guid.NewGuid():N}@example.com";

        private static int GetRandomNumber() =>
            new IntRange(min: 2, max: 1_000_000).GetValue();

        private static DateTimeOffset GetRandomDateTimeOffset() =>
            new DateTimeRange(earliestDate: DateTime.UnixEpoch).GetValue();

        private static Participant CreateRandomParticipant(DateTimeOffset createdDate) =>
            CreateParticipantFiller(createdDate).Create();

        private static Filler<Participant> CreateParticipantFiller(DateTimeOffset createdDate)
        {
            var filler = new Filler<Participant>();

            filler.Setup()
                .OnType<DateTimeOffset>().Use(createdDate)
                .OnType<DateTimeOffset?>().IgnoreIt()
                .OnType<Guid>().Use(Guid.NewGuid)
                .OnType<ParticipantStatus>().Use(ParticipantStatus.Pending)
                .OnProperty(participant => participant.Email).Use(GetRandomEmail)
                .OnProperty(participant => participant.SigningOrder).Use(GetRandomNumber);

            return filler;
        }

        private static Participant CreateRandomModifiedParticipant(DateTimeOffset modifiedDate)
        {
            Participant participant = CreateRandomParticipant(modifiedDate.AddDays(-1));
            participant.Status = ParticipantStatus.Signed;
            participant.CompletedDate = modifiedDate;

            return participant;
        }

        private static Participant CreateStorageParticipant(Participant modifiedParticipant)
        {
            Participant storageParticipant = modifiedParticipant.DeepClone();
            storageParticipant.Status = ParticipantStatus.Pending;
            storageParticipant.CompletedDate = null;

            return storageParticipant;
        }

        private static Participant CreateRandomConfirmedParticipant(DateTimeOffset confirmedDate)
        {
            Participant participant = CreateRandomParticipant(confirmedDate.AddDays(-1));
            participant.ConfirmedDate = confirmedDate;

            return participant;
        }

        private static Participant CreateRandomRemindedParticipant(DateTimeOffset remindedDate)
        {
            Participant participant = CreateRandomParticipant(remindedDate.AddDays(-9));
            participant.ConfirmedDate = remindedDate.AddDays(-5);
            participant.RemindedDate = remindedDate;

            return participant;
        }
    }
}
