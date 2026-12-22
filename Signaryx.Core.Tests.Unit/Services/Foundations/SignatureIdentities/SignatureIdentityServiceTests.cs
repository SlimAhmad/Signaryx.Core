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
using Signaryx.Core.Models.Services.Foundations.SignatureIdentities;
using Signaryx.Core.Services.Foundations.SignatureIdentities;
using Tynamix.ObjectFiller;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.SignatureIdentities
{
    public partial class SignatureIdentityServiceTests
    {
        private readonly Mock<IStorageBroker> storageBrokerMock;
        private readonly Mock<IDateTimeBroker> dateTimeBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly ISignatureIdentityService signatureIdentityService;

        public SignatureIdentityServiceTests()
        {
            this.storageBrokerMock = new Mock<IStorageBroker>();
            this.dateTimeBrokerMock = new Mock<IDateTimeBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.signatureIdentityService = new SignatureIdentityService(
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

        private static byte[] CreateRandomImage() =>
            [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, .. Guid.NewGuid().ToByteArray()];

        private static DateTimeOffset GetRandomDateTimeOffset() =>
            new DateTimeRange(earliestDate: DateTime.UnixEpoch).GetValue();

        private static SignatureIdentity CreateRandomSignatureIdentity(DateTimeOffset createdDate) =>
            CreateSignatureIdentityFiller(createdDate).Create();

        private static Filler<SignatureIdentity> CreateSignatureIdentityFiller(DateTimeOffset createdDate)
        {
            var filler = new Filler<SignatureIdentity>();

            filler.Setup()
                .OnType<DateTimeOffset>().Use(createdDate)
                .OnType<DateTimeOffset?>().Use((DateTimeOffset?)null)
                .OnProperty(signatureIdentity => signatureIdentity.Id).Use(Guid.NewGuid())
                .OnProperty(signatureIdentity => signatureIdentity.TenantId).Use(Guid.NewGuid())
                .OnProperty(signatureIdentity => signatureIdentity.UserId).Use(GetRandomString())
                .OnProperty(signatureIdentity => signatureIdentity.Name).Use(GetRandomString())
                .OnProperty(signatureIdentity => signatureIdentity.Title).Use(GetRandomString())
                .OnProperty(signatureIdentity => signatureIdentity.Image).Use(CreateRandomImage());

            return filler;
        }

        private static SignatureIdentity CreateRandomRevokedSignatureIdentity(DateTimeOffset revokedDate)
        {
            SignatureIdentity signatureIdentity = CreateRandomSignatureIdentity(revokedDate.AddDays(-1));
            signatureIdentity.RevokedDate = revokedDate;

            return signatureIdentity;
        }
    }
}
