// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.IO;
using System.Linq.Expressions;
using KellermanSoftware.CompareNetObjects;
using Moq;
using Signaryx.Abstractions.Pdfs;
using Signaryx.Core.Brokers.DateTimes;
using Signaryx.Core.Brokers.Loggings;
using Signaryx.Core.Models.Services.Foundations.Approvals;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Orchestrations.Documents.Exceptions;
using Signaryx.Core.Models.Services.Orchestrations.Stampings.Exceptions;
using Signaryx.Core.Services.Coordinations.Approvals;
using Signaryx.Core.Services.Orchestrations.Documents;
using Signaryx.Core.Services.Orchestrations.Stampings;
using Tynamix.ObjectFiller;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Services.Coordinations.Approvals
{
    public partial class ApprovalCoordinationServiceTests
    {
        private readonly Mock<IDocumentOrchestrationService> documentOrchestrationServiceMock;
        private readonly Mock<IStampingOrchestrationService> stampingOrchestrationServiceMock;
        private readonly Mock<IDateTimeBroker> dateTimeBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly IApprovalCoordinationService approvalCoordinationService;

        public ApprovalCoordinationServiceTests()
        {
            this.documentOrchestrationServiceMock = new Mock<IDocumentOrchestrationService>(MockBehavior.Strict);
            this.stampingOrchestrationServiceMock = new Mock<IStampingOrchestrationService>(MockBehavior.Strict);
            this.dateTimeBrokerMock = new Mock<IDateTimeBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.approvalCoordinationService = new ApprovalCoordinationService(
                documentOrchestrationService: this.documentOrchestrationServiceMock.Object,
                stampingOrchestrationService: this.stampingOrchestrationServiceMock.Object,
                dateTimeBroker: this.dateTimeBrokerMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        private void VerifyNoOtherCalls()
        {
            this.documentOrchestrationServiceMock.VerifyNoOtherCalls();
            this.stampingOrchestrationServiceMock.VerifyNoOtherCalls();
            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private static Expression<Func<Document, bool>> SameDocumentAs(Document expectedDocument) =>
            actualDocument => new CompareLogic().Compare(expectedDocument, actualDocument).AreEqual;

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static DateTimeOffset GetRandomDateTimeOffset() =>
            new DateTimeRange(earliestDate: DateTime.UnixEpoch).GetValue();

        private static Stream CreateRandomStream() =>
            new MemoryStream(buffer: Guid.NewGuid().ToByteArray());

        private static PdfStamp CreateRandomStamp() =>
            new Filler<PdfStamp>().Create();

        private static Document CreateRandomDocument()
        {
            var filler = new Filler<Document>();

            filler.Setup()
                .OnType<Guid>().Use(Guid.NewGuid)
                .OnType<DateTimeOffset>().Use(GetRandomDateTimeOffset());

            return filler.Create();
        }

        private static Approval CreateRandomApproval(Document document)
        {
            return new Approval
            {
                Id = Guid.NewGuid(),
                TenantId = document.TenantId,
                DocumentId = document.Id,
                DocumentHash = document.Hash,
                SignatureIdentityId = Guid.NewGuid(),
                ApproverId = GetRandomString(),
                CreatedDate = GetRandomDateTimeOffset()
            };
        }

        public static TheoryData<Xeption> DependencyValidationExceptions()
        {
            var innerException = new Xeption(message: GetRandomString());

            return new TheoryData<Xeption>
            {
                new DocumentOrchestrationValidationException(
                    message: GetRandomString(),
                    innerException),

                new DocumentOrchestrationDependencyValidationException(
                    message: GetRandomString(),
                    innerException),

                new StampingOrchestrationValidationException(
                    message: GetRandomString(),
                    innerException),

                new StampingOrchestrationDependencyValidationException(
                    message: GetRandomString(),
                    innerException)
            };
        }

        public static TheoryData<Xeption> DependencyExceptions()
        {
            var innerException = new Xeption(message: GetRandomString());

            return new TheoryData<Xeption>
            {
                new DocumentOrchestrationDependencyException(
                    message: GetRandomString(),
                    innerException),

                new DocumentOrchestrationServiceException(
                    message: GetRandomString(),
                    innerException),

                new StampingOrchestrationDependencyException(
                    message: GetRandomString(),
                    innerException),

                new StampingOrchestrationServiceException(
                    message: GetRandomString(),
                    innerException)
            };
        }
    }
}
