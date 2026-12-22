// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Data.Common;
using System.Linq.Expressions;
using Moq;
using Signaryx.Core.Brokers.DateTimes;
using Signaryx.Core.Brokers.Loggings;
using Signaryx.Core.Brokers.Storages;
using Signaryx.Core.Models.Services.Foundations.AuditEvents;
using Signaryx.Core.Services.Foundations.AuditEvents;
using Tynamix.ObjectFiller;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.AuditEvents
{
    public partial class AuditEventServiceTests
    {
        private readonly Mock<IStorageBroker> storageBrokerMock;
        private readonly Mock<IDateTimeBroker> dateTimeBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly IAuditEventService auditEventService;

        public AuditEventServiceTests()
        {
            this.storageBrokerMock = new Mock<IStorageBroker>();
            this.dateTimeBrokerMock = new Mock<IDateTimeBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.auditEventService = new AuditEventService(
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

        private static int GetRandomNumber() =>
            new IntRange(min: 2, max: 9).GetValue();

        private static DateTimeOffset GetRandomDateTimeOffset() =>
            new DateTimeRange(earliestDate: DateTime.UnixEpoch).GetValue();

        private static AuditEvent CreateRandomAuditEvent(DateTimeOffset createdDate) =>
            CreateAuditEventFiller(createdDate).Create();

        private static Filler<AuditEvent> CreateAuditEventFiller(DateTimeOffset createdDate)
        {
            var filler = new Filler<AuditEvent>();

            filler.Setup()
                .OnType<DateTimeOffset>().Use(createdDate)
                .OnType<Guid>().Use(Guid.NewGuid)
                .OnType<Guid?>().Use(() => Guid.NewGuid())
                .OnProperty(auditEvent => auditEvent.SequenceNumber).Use(GetRandomNumber)
                .OnProperty(auditEvent => auditEvent.DocumentHash).Use(GetRandomHash)
                .OnProperty(auditEvent => auditEvent.PreviousHash).Use(GetRandomHash)
                .OnProperty(auditEvent => auditEvent.Hash).Use(GetRandomHash);

            return filler;
        }
    }
}
