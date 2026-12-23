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
using Signaryx.Core.Brokers.Loggings;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SignatureFields;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.Documents.Exceptions;
using Signaryx.Core.Models.Services.Orchestrations.SignatureFields.Exceptions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions.Exceptions;
using Signaryx.Core.Services.Coordinations.SigningRequests;
using Signaryx.Core.Services.Orchestrations.Documents;
using Signaryx.Core.Services.Orchestrations.SignatureFields;
using Signaryx.Core.Services.Orchestrations.SigningSessions;
using Tynamix.ObjectFiller;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Services.Coordinations.SigningRequests
{
    public partial class SigningRequestCoordinationServiceTests
    {
        private readonly Mock<IDocumentOrchestrationService> documentOrchestrationServiceMock;
        private readonly Mock<ISigningSessionOrchestrationService> signingSessionOrchestrationServiceMock;
        private readonly Mock<ISignatureFieldOrchestrationService> signatureFieldOrchestrationServiceMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly ISigningRequestCoordinationService signingRequestCoordinationService;

        public SigningRequestCoordinationServiceTests()
        {
            this.documentOrchestrationServiceMock = new Mock<IDocumentOrchestrationService>(MockBehavior.Strict);
            this.signingSessionOrchestrationServiceMock =
                new Mock<ISigningSessionOrchestrationService>(MockBehavior.Strict);
            this.signatureFieldOrchestrationServiceMock =
                new Mock<ISignatureFieldOrchestrationService>(MockBehavior.Strict);

            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.signingRequestCoordinationService = new SigningRequestCoordinationService(
                documentOrchestrationService: this.documentOrchestrationServiceMock.Object,
                signingSessionOrchestrationService: this.signingSessionOrchestrationServiceMock.Object,
                signatureFieldOrchestrationService: this.signatureFieldOrchestrationServiceMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        private void VerifyNoOtherCalls()
        {
            this.documentOrchestrationServiceMock.VerifyNoOtherCalls();
            this.signingSessionOrchestrationServiceMock.VerifyNoOtherCalls();
            this.signatureFieldOrchestrationServiceMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static DateTimeOffset GetRandomDateTimeOffset() =>
            new DateTimeRange(earliestDate: DateTime.UnixEpoch).GetValue();

        private static SigningSession CreateRandomSigningSession()
        {
            var filler = new Filler<SigningSession>();

            filler.Setup()
                .OnType<Guid>().Use(Guid.NewGuid)
                .OnType<DateTimeOffset>().Use(GetRandomDateTimeOffset())
                .OnType<DateTimeOffset?>().IgnoreIt()
                .OnProperty(signingSession => signingSession.ProviderName).IgnoreIt();

            return filler.Create();
        }

        private static List<Participant> CreateRandomParticipants()
        {
            var filler = new Filler<Participant>();

            filler.Setup()
                .OnType<Guid>().Use(Guid.NewGuid)
                .OnType<DateTimeOffset>().Use(GetRandomDateTimeOffset())
                .OnType<DateTimeOffset?>().IgnoreIt();

            return filler.Create(count: 2).ToList();
        }

        private static List<SignatureField> CreateRandomSignatureFields(
            SigningSession signingSession,
            List<Participant> participants)
        {
            return participants.Select(participant => new SignatureField
            {
                Id = Guid.NewGuid(),
                TenantId = signingSession.TenantId,
                SigningSessionId = signingSession.Id,
                ParticipantId = participant.Id,
                PageNumber = 1,
                Left = 0.1,
                Top = 0.8,
                Width = 0.2,
                Height = 0.05,
                CreatedDate = GetRandomDateTimeOffset()
            }).ToList();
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

        private static byte[] GetRandomImage() =>
            Guid.NewGuid().ToByteArray();

        private static SigningAction CreateRandomSigningAction()
        {
            var filler = new Filler<SigningAction>();

            filler.Setup()
                .OnType<Guid>().Use(Guid.NewGuid)
                .OnType<Guid?>().Use(() => Guid.NewGuid());

            return filler.Create();
        }

        // The smallest PNG: one transparent pixel.
        private static byte[] GetBlankImage() =>
            Convert.FromBase64String(
                "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mNkYPhfDwAChwGA60e6kgAAAABJRU5ErkJggg==");

        private static Expression<Func<List<SignatureField>, bool>> SameSignatureFieldsAs(
            List<SignatureField> expectedSignatureFields)
        {
            return actualSignatureFields =>
                new CompareLogic().Compare(expectedSignatureFields, actualSignatureFields).AreEqual;
        }

        public static TheoryData<Action<SignatureField>, string, string> MismatchedSignatureFields()
        {
            return new TheoryData<Action<SignatureField>, string, string>
            {
                {
                    signatureField => signatureField.TenantId = Guid.NewGuid(),
                    nameof(SignatureField.TenantId),
                    "Does not match the signing session"
                },
                {
                    signatureField => signatureField.SigningSessionId = Guid.NewGuid(),
                    nameof(SignatureField.SigningSessionId),
                    "Does not match the signing session"
                },
                {
                    signatureField => signatureField.ParticipantId = Guid.NewGuid(),
                    nameof(SignatureField.ParticipantId),
                    "Is not a participant of the signing session"
                }
            };
        }

        public static TheoryData<byte[], string> InvalidSignatureImages()
        {
            const int maximumImageSize = 1024 * 1024;

            return new TheoryData<byte[], string>
            {
                { null, "Image is required" },
                { [], "Image is required" },
                { new byte[maximumImageSize + 1], "Must be 1 MB or smaller" }
            };
        }
    }
}
