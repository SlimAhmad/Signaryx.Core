// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using Microsoft.Data.SqlClient;
using Moq;
using Signaryx.Core.Brokers.DateTimes;
using Signaryx.Core.Brokers.Loggings;
using Signaryx.Core.Brokers.Storages;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Services.Foundations.Documents;
using Tynamix.ObjectFiller;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.Documents
{
    public partial class DocumentServiceTests
    {
        private readonly Mock<IStorageBroker> storageBrokerMock;
        private readonly Mock<IDateTimeBroker> dateTimeBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly IDocumentService documentService;

        public DocumentServiceTests()
        {
            this.storageBrokerMock = new Mock<IStorageBroker>();
            this.dateTimeBrokerMock = new Mock<IDateTimeBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.documentService = new DocumentService(
                storageBroker: this.storageBrokerMock.Object,
                dateTimeBroker: this.dateTimeBrokerMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private static SqlException CreateSqlException() =>
            (SqlException)RuntimeHelpers.GetUninitializedObject(type: typeof(SqlException));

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

        private static Document CreateRandomDocument(DateTimeOffset createdDate) =>
            CreateDocumentFiller(createdDate).Create();

        private static Filler<Document> CreateDocumentFiller(DateTimeOffset createdDate)
        {
            var filler = new Filler<Document>();
            Guid documentId = Guid.NewGuid();

            filler.Setup()
                .OnType<DateTimeOffset>().Use(createdDate)
                .OnProperty(document => document.Id).Use(documentId)
                .OnProperty(document => document.OriginalDocumentId).Use(documentId)
                .OnProperty(document => document.Version).Use(1)
                .OnProperty(document => document.Name).Use(GetRandomString())
                .OnProperty(document => document.ContentType).Use(GetRandomString())
                .OnProperty(document => document.FileReference).Use(GetRandomString())
                .OnProperty(document => document.Hash).Use(GetRandomHash())
                .OnProperty(document => document.Size).Use(GetRandomNumber());

            return filler;
        }
    }
}
