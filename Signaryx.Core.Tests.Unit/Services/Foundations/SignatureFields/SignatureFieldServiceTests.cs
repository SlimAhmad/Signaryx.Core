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
using Signaryx.Core.Models.Services.Foundations.SignatureFields;
using Signaryx.Core.Services.Foundations.SignatureFields;
using Tynamix.ObjectFiller;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.SignatureFields
{
    public partial class SignatureFieldServiceTests
    {
        private readonly Mock<IStorageBroker> storageBrokerMock;
        private readonly Mock<IDateTimeBroker> dateTimeBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly ISignatureFieldService signatureFieldService;

        public SignatureFieldServiceTests()
        {
            this.storageBrokerMock = new Mock<IStorageBroker>();
            this.dateTimeBrokerMock = new Mock<IDateTimeBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.signatureFieldService = new SignatureFieldService(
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

        private static double GetRandomFraction() =>
            new DoubleRange(minValue: 0.01, maxValue: 0.49).GetValue();

        private static byte[] CreateRandomImage() =>
            [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, .. Guid.NewGuid().ToByteArray()];

        private static int GetRandomNumber() =>
            new IntRange(min: 2, max: 1_000).GetValue();

        private static DateTimeOffset GetRandomDateTimeOffset() =>
            new DateTimeRange(earliestDate: DateTime.UnixEpoch).GetValue();

        private static SignatureField CreateRandomSignatureField(DateTimeOffset createdDate) =>
            CreateSignatureFieldFiller(createdDate).Create();

        private static Filler<SignatureField> CreateSignatureFieldFiller(DateTimeOffset createdDate)
        {
            var filler = new Filler<SignatureField>();

            filler.Setup()
                .OnType<DateTimeOffset>().Use(createdDate)
                .OnType<DateTimeOffset?>().IgnoreIt()
                .OnType<byte[]>().IgnoreIt()
                .OnType<Guid>().Use(Guid.NewGuid)
                .OnType<double>().Use(GetRandomFraction)
                .OnType<int>().Use(GetRandomNumber);

            return filler;
        }

        private static SignatureField CreateRandomModifiedSignatureField(DateTimeOffset modifiedDate)
        {
            SignatureField signatureField = CreateRandomSignatureField(modifiedDate.AddDays(-1));
            signatureField.Image = CreateRandomImage();
            signatureField.SignedDate = modifiedDate;

            return signatureField;
        }

        private static SignatureField CreateStorageSignatureField(SignatureField modifiedSignatureField)
        {
            SignatureField storageSignatureField = modifiedSignatureField.DeepClone();
            storageSignatureField.Image = null;
            storageSignatureField.SignedDate = null;

            return storageSignatureField;
        }
    }
}
