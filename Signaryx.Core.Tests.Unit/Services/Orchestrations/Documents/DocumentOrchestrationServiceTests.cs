// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.IO;
using System.Linq.Expressions;
using System.Text;
using KellermanSoftware.CompareNetObjects;
using Moq;
using Signaryx.Core.Brokers.Loggings;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Foundations.Documents.Exceptions;
using Signaryx.Core.Models.Services.Foundations.Files.Exceptions;
using Signaryx.Core.Models.Services.Foundations.Hashes.Exceptions;
using Signaryx.Core.Services.Foundations.Documents;
using Signaryx.Core.Services.Foundations.Files;
using Signaryx.Core.Services.Foundations.Hashes;
using Signaryx.Core.Services.Orchestrations.Documents;
using Tynamix.ObjectFiller;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Services.Orchestrations.Documents
{
    public partial class DocumentOrchestrationServiceTests
    {
        private readonly Mock<IHashService> hashServiceMock;
        private readonly Mock<IFileService> fileServiceMock;
        private readonly Mock<IDocumentService> documentServiceMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly IDocumentOrchestrationService documentOrchestrationService;

        public DocumentOrchestrationServiceTests()
        {
            this.hashServiceMock = new Mock<IHashService>(MockBehavior.Strict);
            this.fileServiceMock = new Mock<IFileService>(MockBehavior.Strict);
            this.documentServiceMock = new Mock<IDocumentService>(MockBehavior.Strict);
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.documentOrchestrationService = new DocumentOrchestrationService(
                hashService: this.hashServiceMock.Object,
                fileService: this.fileServiceMock.Object,
                documentService: this.documentServiceMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private static Expression<Func<Document, bool>> SameDocumentAs(Document expectedDocument) =>
            actualDocument => new CompareLogic().Compare(expectedDocument, actualDocument).AreEqual;

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static Stream CreateRandomStream() =>
            new MemoryStream(Encoding.UTF8.GetBytes(GetRandomString()));

        private static Stream CreateUnseekableStream() =>
            new Mock<Stream>().Object;

        private static Document CreateRandomDocument()
        {
            Document document = CreateDocumentFiller().Create();
            document.OriginalDocumentId = document.Id;
            document.Version = 1;

            return document;
        }

        private static Document CreateNextVersion(Document document)
        {
            Document nextVersion = CreateDocumentFiller().Create();
            nextVersion.TenantId = document.TenantId;
            nextVersion.OriginalDocumentId = document.OriginalDocumentId;
            nextVersion.Version = document.Version + 1;

            return nextVersion;
        }

        private static Filler<Document> CreateDocumentFiller()
        {
            var filler = new Filler<Document>();

            filler.Setup()
                .OnType<DateTimeOffset>().Use(DateTimeOffset.UtcNow);

            return filler;
        }

        public static TheoryData<Xeption> DependencyValidationExceptions()
        {
            var innerException = new Xeption(message: GetRandomString());

            return new TheoryData<Xeption>
            {
                new HashValidationException(
                    message: GetRandomString(),
                    innerException),

                new FileValidationException(
                    message: GetRandomString(),
                    innerException),

                new DocumentValidationException(
                    message: GetRandomString(),
                    innerException),

                new DocumentDependencyValidationException(
                    message: GetRandomString(),
                    innerException)
            };
        }

        public static TheoryData<Xeption> DependencyExceptions()
        {
            var innerException = new Xeption(message: GetRandomString());

            return new TheoryData<Xeption>
            {
                new HashDependencyException(
                    message: GetRandomString(),
                    innerException),

                new HashServiceException(
                    message: GetRandomString(),
                    innerException),

                new FileDependencyException(
                    message: GetRandomString(),
                    innerException),

                new FileServiceException(
                    message: GetRandomString(),
                    innerException),

                new DocumentDependencyException(
                    message: GetRandomString(),
                    innerException),

                new DocumentServiceException(
                    message: GetRandomString(),
                    innerException)
            };
        }
    }
}
