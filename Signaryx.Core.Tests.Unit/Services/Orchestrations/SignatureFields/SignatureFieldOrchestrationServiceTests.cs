// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using KellermanSoftware.CompareNetObjects;
using Moq;
using Signaryx.Abstractions.Pdfs;
using Signaryx.Core.Brokers.DateTimes;
using Signaryx.Core.Brokers.Loggings;
using Signaryx.Core.Models.Services.Foundations.Pdfs.Exceptions;
using Signaryx.Core.Models.Services.Foundations.SignatureFields;
using Signaryx.Core.Models.Services.Foundations.SignatureFields.Exceptions;
using Signaryx.Core.Services.Foundations.Pdfs;
using Signaryx.Core.Services.Foundations.SignatureFields;
using Signaryx.Core.Services.Orchestrations.SignatureFields;
using Tynamix.ObjectFiller;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Services.Orchestrations.SignatureFields
{
    public partial class SignatureFieldOrchestrationServiceTests
    {
        private readonly Mock<ISignatureFieldService> signatureFieldServiceMock;
        private readonly Mock<IPdfService> pdfServiceMock;
        private readonly Mock<IDateTimeBroker> dateTimeBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly ISignatureFieldOrchestrationService signatureFieldOrchestrationService;

        public SignatureFieldOrchestrationServiceTests()
        {
            this.signatureFieldServiceMock = new Mock<ISignatureFieldService>(MockBehavior.Strict);
            this.pdfServiceMock = new Mock<IPdfService>(MockBehavior.Strict);
            this.dateTimeBrokerMock = new Mock<IDateTimeBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.signatureFieldOrchestrationService = new SignatureFieldOrchestrationService(
                signatureFieldService: this.signatureFieldServiceMock.Object,
                pdfService: this.pdfServiceMock.Object,
                dateTimeBroker: this.dateTimeBrokerMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        private void VerifyNoOtherCalls()
        {
            this.signatureFieldServiceMock.VerifyNoOtherCalls();
            this.pdfServiceMock.VerifyNoOtherCalls();
            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static DateTimeOffset GetRandomDateTimeOffset() =>
            new DateTimeRange(earliestDate: DateTime.UnixEpoch).GetValue();

        private static Expression<Func<SignatureField, bool>> SameSignatureFieldAs(
            SignatureField expectedSignatureField)
        {
            return actualSignatureField =>
                new CompareLogic().Compare(expectedSignatureField, actualSignatureField).AreEqual;
        }

        private static Expression<Func<PdfStamp, bool>> SameStampAs(SignatureField signatureField)
        {
            var expectedStamp = new PdfStamp
            {
                Image = signatureField.Image,
                PageNumber = signatureField.PageNumber,
                Left = signatureField.Left,
                Top = signatureField.Top,
                Width = signatureField.Width,
                Height = signatureField.Height
            };

            return actualStamp => new CompareLogic().Compare(expectedStamp, actualStamp).AreEqual;
        }

        private static List<SignatureField> CreateRandomSignatureFields()
        {
            Guid tenantId = Guid.NewGuid();
            Guid signingSessionId = Guid.NewGuid();
            var filler = new Filler<SignatureField>();

            filler.Setup()
                .OnType<Guid>().Use(Guid.NewGuid)
                .OnType<DateTimeOffset>().Use(GetRandomDateTimeOffset())
                .OnType<DateTimeOffset?>().IgnoreIt()
                .OnType<byte[]>().Use(() => Guid.NewGuid().ToByteArray())
                .OnProperty(signatureField => signatureField.TenantId).Use(tenantId)
                .OnProperty(signatureField => signatureField.SigningSessionId).Use(signingSessionId);

            return filler.Create(count: 2).ToList();
        }

        public static TheoryData<Xeption> DependencyValidationExceptions()
        {
            var innerException = new Xeption(message: GetRandomString());

            return new TheoryData<Xeption>
            {
                new SignatureFieldValidationException(
                    message: GetRandomString(),
                    innerException),

                new SignatureFieldDependencyValidationException(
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
                new SignatureFieldDependencyException(
                    message: GetRandomString(),
                    innerException),

                new SignatureFieldServiceException(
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

        public static TheoryData<Action<List<SignatureField>>> DifferentSignatureFields()
        {
            return new TheoryData<Action<List<SignatureField>>>
            {
                signatureFields => signatureFields.RemoveAt(index: 0),
                signatureFields => signatureFields[0].TenantId = Guid.NewGuid(),
                signatureFields => signatureFields[0].ParticipantId = Guid.NewGuid(),
                signatureFields => signatureFields[0].PageNumber++,
                signatureFields => signatureFields[0].Left++,
                signatureFields => signatureFields[0].Top++,
                signatureFields => signatureFields[0].Width++,
                signatureFields => signatureFields[0].Height++
            };
        }
    }
}
