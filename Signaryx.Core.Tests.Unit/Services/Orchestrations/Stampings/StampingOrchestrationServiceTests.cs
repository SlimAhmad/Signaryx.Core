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
using Signaryx.Core.Models.Services.Foundations.Approvals.Exceptions;
using Signaryx.Core.Models.Services.Foundations.Pdfs.Exceptions;
using Signaryx.Core.Models.Services.Foundations.SignatureIdentities;
using Signaryx.Core.Models.Services.Foundations.SignatureIdentities.Exceptions;
using Signaryx.Core.Services.Foundations.Approvals;
using Signaryx.Core.Services.Foundations.Pdfs;
using Signaryx.Core.Services.Foundations.SignatureIdentities;
using Signaryx.Core.Services.Orchestrations.Stampings;
using Tynamix.ObjectFiller;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Services.Orchestrations.Stampings
{
    public partial class StampingOrchestrationServiceTests
    {
        private readonly Mock<ISignatureIdentityService> signatureIdentityServiceMock;
        private readonly Mock<IApprovalService> approvalServiceMock;
        private readonly Mock<IPdfService> pdfServiceMock;
        private readonly Mock<IDateTimeBroker> dateTimeBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly IStampingOrchestrationService stampingOrchestrationService;

        public StampingOrchestrationServiceTests()
        {
            this.signatureIdentityServiceMock = new Mock<ISignatureIdentityService>(MockBehavior.Strict);
            this.approvalServiceMock = new Mock<IApprovalService>(MockBehavior.Strict);
            this.pdfServiceMock = new Mock<IPdfService>(MockBehavior.Strict);
            this.dateTimeBrokerMock = new Mock<IDateTimeBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.stampingOrchestrationService = new StampingOrchestrationService(
                signatureIdentityService: this.signatureIdentityServiceMock.Object,
                approvalService: this.approvalServiceMock.Object,
                pdfService: this.pdfServiceMock.Object,
                dateTimeBroker: this.dateTimeBrokerMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        private void VerifyNoOtherCalls()
        {
            this.signatureIdentityServiceMock.VerifyNoOtherCalls();
            this.approvalServiceMock.VerifyNoOtherCalls();
            this.pdfServiceMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private static Expression<Func<PdfStamp, bool>> SameStampAs(PdfStamp expectedStamp) =>
            actualStamp => new CompareLogic().Compare(expectedStamp, actualStamp).AreEqual;

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static int GetRandomNumber() =>
            new IntRange(min: 2, max: 9).GetValue();

        private static DateTimeOffset GetRandomDateTimeOffset() =>
            new DateTimeRange(earliestDate: DateTime.UnixEpoch).GetValue();

        private static Stream CreateRandomStream() =>
            new MemoryStream(buffer: Guid.NewGuid().ToByteArray());

        private static PdfStamp CreateRandomStamp() =>
            new Filler<PdfStamp>().Create();

        private static Approval CreateRandomApproval()
        {
            var filler = new Filler<Approval>();

            filler.Setup()
                .OnType<Guid>().Use(Guid.NewGuid)
                .OnType<DateTimeOffset>().Use(GetRandomDateTimeOffset());

            return filler.Create();
        }

        private static SignatureIdentity CreateActiveSignatureIdentity(
            Approval approval,
            DateTimeOffset currentDate)
        {
            return new SignatureIdentity
            {
                Id = approval.SignatureIdentityId,
                TenantId = approval.TenantId,
                UserId = approval.ApproverId,
                Name = GetRandomString(),
                Title = GetRandomString(),
                Image = Guid.NewGuid().ToByteArray(),
                EffectiveDate = currentDate.AddDays(-GetRandomNumber()),
                RevokedDate = null,
                CreatedDate = currentDate.AddDays(-GetRandomNumber())
            };
        }

        public static TheoryData<Xeption> DependencyValidationExceptions()
        {
            var innerException = new Xeption(message: GetRandomString());

            return new TheoryData<Xeption>
            {
                new SignatureIdentityValidationException(
                    message: GetRandomString(),
                    innerException),

                new SignatureIdentityDependencyValidationException(
                    message: GetRandomString(),
                    innerException),

                new ApprovalValidationException(
                    message: GetRandomString(),
                    innerException),

                new ApprovalDependencyValidationException(
                    message: GetRandomString(),
                    innerException),

                new PdfValidationException(
                    message: GetRandomString(),
                    innerException),

                new PdfDependencyValidationException(
                    message: GetRandomString(),
                    innerException)
            };
        }

        public static TheoryData<Xeption> DependencyExceptions()
        {
            var innerException = new Xeption(message: GetRandomString());

            return new TheoryData<Xeption>
            {
                new SignatureIdentityDependencyException(
                    message: GetRandomString(),
                    innerException),

                new SignatureIdentityServiceException(
                    message: GetRandomString(),
                    innerException),

                new ApprovalDependencyException(
                    message: GetRandomString(),
                    innerException),

                new ApprovalServiceException(
                    message: GetRandomString(),
                    innerException),

                new PdfDependencyException(
                    message: GetRandomString(),
                    innerException),

                new PdfServiceException(
                    message: GetRandomString(),
                    innerException)
            };
        }
    }
}
