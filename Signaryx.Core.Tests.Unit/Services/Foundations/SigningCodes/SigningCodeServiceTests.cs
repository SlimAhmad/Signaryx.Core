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
using Signaryx.Core.Models.Services.Foundations.SigningCodes;
using Signaryx.Core.Services.Foundations.SigningCodes;
using Tynamix.ObjectFiller;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.SigningCodes
{
    public partial class SigningCodeServiceTests
    {
        private readonly Mock<IStorageBroker> storageBrokerMock;
        private readonly Mock<IDateTimeBroker> dateTimeBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly ISigningCodeService signingCodeService;

        public SigningCodeServiceTests()
        {
            this.storageBrokerMock = new Mock<IStorageBroker>();
            this.dateTimeBrokerMock = new Mock<IDateTimeBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.signingCodeService = new SigningCodeService(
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


        private static DateTimeOffset GetRandomDateTimeOffset() =>
            new DateTimeRange(earliestDate: DateTime.UnixEpoch).GetValue();

        private static SigningCode CreateRandomSigningCode(DateTimeOffset createdDate) =>
            CreateSigningCodeFiller(createdDate).Create();

        private static Filler<SigningCode> CreateSigningCodeFiller(DateTimeOffset createdDate)
        {
            var filler = new Filler<SigningCode>();

            filler.Setup()
                .OnType<DateTimeOffset>().Use(createdDate)
                .OnType<DateTimeOffset?>().IgnoreIt()
                .OnType<Guid>().Use(Guid.NewGuid)
                .OnType<SigningCodeStatus>().Use(SigningCodeStatus.Pending)
                .OnProperty(signingCode => signingCode.FailedAttempts).Use(0)
                .OnProperty(signingCode => signingCode.SendNumber).Use(1)
                .OnProperty(signingCode => signingCode.ExpirationDate).Use(createdDate.AddMinutes(10));

            return filler;
        }

        private static SigningCode CreateRandomModifiedSigningCode(DateTimeOffset modifiedDate)
        {
            SigningCode signingCode = CreateRandomSigningCode(modifiedDate.AddDays(-1));
            signingCode.Status = SigningCodeStatus.Used;
            signingCode.AttemptedDate = modifiedDate;

            return signingCode;
        }

        private static SigningCode CreateStorageSigningCode(SigningCode modifiedSigningCode)
        {
            SigningCode storageSigningCode = modifiedSigningCode.DeepClone();
            storageSigningCode.Status = SigningCodeStatus.Pending;
            storageSigningCode.AttemptedDate = null;

            return storageSigningCode;
        }
    }
}
