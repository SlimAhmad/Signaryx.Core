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
using Signaryx.Core.Brokers.DateTimes;
using Signaryx.Core.Brokers.Loggings;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Foundations.SignatureFields;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.Documents.Exceptions;
using Signaryx.Core.Models.Services.Orchestrations.SignatureFields.Exceptions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions.Exceptions;
using Signaryx.Core.Services.Coordinations.SigningCompletions;
using Signaryx.Core.Services.Orchestrations.Documents;
using Signaryx.Core.Services.Orchestrations.SignatureFields;
using Signaryx.Core.Services.Orchestrations.SigningSessions;
using Tynamix.ObjectFiller;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Services.Coordinations.SigningCompletions
{
    public partial class SigningCompletionCoordinationServiceTests
    {
        private readonly Mock<IDocumentOrchestrationService> documentOrchestrationServiceMock;
        private readonly Mock<ISigningSessionOrchestrationService> signingSessionOrchestrationServiceMock;
        private readonly Mock<ISignatureFieldOrchestrationService> signatureFieldOrchestrationServiceMock;
        private readonly Mock<IDateTimeBroker> dateTimeBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly ISigningCompletionCoordinationService signingCompletionCoordinationService;

        public SigningCompletionCoordinationServiceTests()
        {
            this.documentOrchestrationServiceMock = new Mock<IDocumentOrchestrationService>(MockBehavior.Strict);
            this.signingSessionOrchestrationServiceMock =
                new Mock<ISigningSessionOrchestrationService>(MockBehavior.Strict);
            this.signatureFieldOrchestrationServiceMock =
                new Mock<ISignatureFieldOrchestrationService>(MockBehavior.Strict);
            this.dateTimeBrokerMock = new Mock<IDateTimeBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.signingCompletionCoordinationService = new SigningCompletionCoordinationService(
                documentOrchestrationService: this.documentOrchestrationServiceMock.Object,
                signingSessionOrchestrationService: this.signingSessionOrchestrationServiceMock.Object,
                signatureFieldOrchestrationService: this.signatureFieldOrchestrationServiceMock.Object,
                dateTimeBroker: this.dateTimeBrokerMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        private void VerifyNoOtherCalls()
        {
            this.documentOrchestrationServiceMock.VerifyNoOtherCalls();
            this.signingSessionOrchestrationServiceMock.VerifyNoOtherCalls();
            this.signatureFieldOrchestrationServiceMock.VerifyNoOtherCalls();
            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static DateTimeOffset GetRandomDateTimeOffset() =>
            new DateTimeRange(earliestDate: DateTime.UnixEpoch).GetValue();

        private static SigningSession CreateCompletedSigningSession()
        {
            var filler = new Filler<SigningSession>();

            filler.Setup()
                .OnType<Guid>().Use(Guid.NewGuid)
                .OnType<DateTimeOffset>().Use(GetRandomDateTimeOffset())
                .OnType<DateTimeOffset?>().IgnoreIt()
                .OnType<SigningSessionStatus>().Use(SigningSessionStatus.Completed)
                .OnProperty(signingSession => signingSession.ProviderName).IgnoreIt();

            return filler.Create();
        }

        private static Document CreateRandomDocument(SigningSession signingSession)
        {
            var filler = new Filler<Document>();

            filler.Setup()
                .OnType<Guid>().Use(Guid.NewGuid)
                .OnType<DateTimeOffset>().Use(GetRandomDateTimeOffset())
                .OnProperty(document => document.Id).Use(signingSession.DocumentId)
                .OnProperty(document => document.TenantId).Use(signingSession.TenantId)
                .OnProperty(document => document.Hash).Use(signingSession.DocumentHash);

            return filler.Create();
        }

        private static List<SignatureField> CreateSignedSignatureFields(SigningSession signingSession)
        {
            var filler = new Filler<SignatureField>();

            filler.Setup()
                .OnType<Guid>().Use(Guid.NewGuid)
                .OnType<DateTimeOffset>().Use(GetRandomDateTimeOffset())
                .OnType<DateTimeOffset?>().Use(GetRandomDateTimeOffset())
                .OnType<byte[]>().Use(() => Guid.NewGuid().ToByteArray())
                .OnProperty(signatureField => signatureField.SigningSessionId).Use(signingSession.Id);

            return filler.Create(count: 2).ToList();
        }

        private static Expression<Func<Document, bool>> SameDocumentAs(Document expectedDocument)
        {
            return actualDocument =>
                new CompareLogic().Compare(expectedDocument, actualDocument).AreEqual;
        }

        // A renewed document gets an id of its own.
        private static Expression<Func<Document, bool>> SameNewDocumentAs(Document expectedDocument)
        {
            var compareLogic = new CompareLogic();
            compareLogic.Config.MembersToIgnore.Add(nameof(Document.Id));

            return actualDocument =>
                compareLogic.Compare(expectedDocument, actualDocument).AreEqual
                    && actualDocument.Id != Guid.Empty
                    && actualDocument.Id != expectedDocument.SigningSessionId;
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

                new SigningSessionOrchestrationValidationException(
                    message: GetRandomString(),
                    innerException),

                new SigningSessionOrchestrationDependencyValidationException(
                    message: GetRandomString(),
                    innerException),

                new SignatureFieldOrchestrationValidationException(
                    message: GetRandomString(),
                    innerException),

                new SignatureFieldOrchestrationDependencyValidationException(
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

                new SigningSessionOrchestrationDependencyException(
                    message: GetRandomString(),
                    innerException),

                new SigningSessionOrchestrationServiceException(
                    message: GetRandomString(),
                    innerException),

                new SignatureFieldOrchestrationDependencyException(
                    message: GetRandomString(),
                    innerException),

                new SignatureFieldOrchestrationServiceException(
                    message: GetRandomString(),
                    innerException)
            };
        }
    }
}
