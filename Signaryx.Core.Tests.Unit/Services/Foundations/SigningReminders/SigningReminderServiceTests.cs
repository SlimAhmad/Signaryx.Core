// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Linq.Expressions;
using KellermanSoftware.CompareNetObjects;
using Moq;
using Signaryx.Abstractions.SigningReminders;
using Signaryx.Core.Brokers.Loggings;
using Signaryx.Core.Brokers.SigningReminderSenders;
using Signaryx.Core.Services.Foundations.SigningReminders;
using Tynamix.ObjectFiller;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.SigningReminders
{
    public partial class SigningReminderServiceTests
    {
        private readonly Mock<ISigningReminderSenderBroker> signingReminderSenderBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly ISigningReminderService signingReminderService;

        public SigningReminderServiceTests()
        {
            this.signingReminderSenderBrokerMock = new Mock<ISigningReminderSenderBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.signingReminderService = new SigningReminderService(
                signingReminderSenderBroker: this.signingReminderSenderBrokerMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        private void VerifyNoOtherCalls()
        {
            this.signingReminderSenderBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static DateTimeOffset GetRandomDateTimeOffset() =>
            new DateTimeRange(earliestDate: DateTime.UnixEpoch).GetValue();

        private static SigningReminder CreateRandomSigningReminder() =>
            CreateSigningReminderFiller().Create();

        private static Filler<SigningReminder> CreateSigningReminderFiller()
        {
            var filler = new Filler<SigningReminder>();

            filler.Setup()
                .OnType<DateTimeOffset?>().Use(GetRandomDateTimeOffset())
                .OnType<Guid>().Use(Guid.NewGuid);

            return filler;
        }
    }
}
