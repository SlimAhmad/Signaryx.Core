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
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Services.Foundations.SigningSessions;
using Tynamix.ObjectFiller;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.SigningSessions
{
    public partial class SigningSessionServiceTests
    {
        private readonly Mock<IStorageBroker> storageBrokerMock;
        private readonly Mock<IDateTimeBroker> dateTimeBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly ISigningSessionService signingSessionService;

        public SigningSessionServiceTests()
        {
            this.storageBrokerMock = new Mock<IStorageBroker>();
            this.dateTimeBrokerMock = new Mock<IDateTimeBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.signingSessionService = new SigningSessionService(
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

        private static string GetRandomHash() =>
            $"{Guid.NewGuid():N}{Guid.NewGuid():N}";

        private static DateTimeOffset GetRandomDateTimeOffset() =>
            new DateTimeRange(earliestDate: DateTime.UnixEpoch).GetValue();

        private static SigningSession CreateRandomSigningSession(DateTimeOffset createdDate) =>
            CreateSigningSessionFiller(createdDate).Create();

        private static Filler<SigningSession> CreateSigningSessionFiller(DateTimeOffset createdDate)
        {
            var filler = new Filler<SigningSession>();

            filler.Setup()
                .OnType<DateTimeOffset>().Use(createdDate)
                .OnType<DateTimeOffset?>().Use(createdDate.AddDays(1))
                .OnType<Guid>().Use(Guid.NewGuid)
                .OnType<SigningSessionStatus>().Use(SigningSessionStatus.Created)
                .OnProperty(signingSession => signingSession.DocumentHash).Use(GetRandomHash)
                .OnProperty(signingSession => signingSession.CreatedBy).Use(GetRandomString);

            return filler;
        }

        private static SigningSession CreateRandomModifiedSigningSession(DateTimeOffset modifiedDate)
        {
            SigningSession signingSession = CreateRandomSigningSession(modifiedDate.AddDays(-1));
            signingSession.Status = SigningSessionStatus.InProgress;
            signingSession.UpdatedDate = modifiedDate;

            return signingSession;
        }

        private static SigningSession CreateStorageSigningSession(SigningSession modifiedSigningSession)
        {
            SigningSession storageSigningSession = modifiedSigningSession.DeepClone();
            storageSigningSession.Status = SigningSessionStatus.Created;
            storageSigningSession.UpdatedDate = storageSigningSession.CreatedDate;

            return storageSigningSession;
        }
    }
}
