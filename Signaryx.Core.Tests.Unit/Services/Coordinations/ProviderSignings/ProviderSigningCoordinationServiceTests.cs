// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using Force.DeepCloner;
using KellermanSoftware.CompareNetObjects;
using Moq;
using Signaryx.Abstractions.SigningProviders;
using Signaryx.Core.Brokers.DateTimes;
using Signaryx.Core.Brokers.Loggings;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.Documents.Exceptions;
using Signaryx.Core.Models.Services.Orchestrations.ProviderRequests.Exceptions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions.Exceptions;
using Signaryx.Core.Services.Coordinations.ProviderSignings;
using Signaryx.Core.Services.Orchestrations.Documents;
using Signaryx.Core.Services.Orchestrations.ProviderRequests;
using Signaryx.Core.Services.Orchestrations.SigningSessions;
using Tynamix.ObjectFiller;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Services.Coordinations.ProviderSignings
{
    public partial class ProviderSigningCoordinationServiceTests
    {
        private readonly Mock<IDocumentOrchestrationService> documentOrchestrationServiceMock;
        private readonly Mock<ISigningSessionOrchestrationService> signingSessionOrchestrationServiceMock;
        private readonly Mock<IProviderRequestOrchestrationService> providerRequestOrchestrationServiceMock;
        private readonly Mock<IDateTimeBroker> dateTimeBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly IProviderSigningCoordinationService providerSigningCoordinationService;

        public ProviderSigningCoordinationServiceTests()
        {
            this.documentOrchestrationServiceMock = new Mock<IDocumentOrchestrationService>(MockBehavior.Strict);
            this.signingSessionOrchestrationServiceMock =
                new Mock<ISigningSessionOrchestrationService>(MockBehavior.Strict);
            this.providerRequestOrchestrationServiceMock =
                new Mock<IProviderRequestOrchestrationService>(MockBehavior.Strict);
            this.dateTimeBrokerMock = new Mock<IDateTimeBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.providerSigningCoordinationService = new ProviderSigningCoordinationService(
                documentOrchestrationService: this.documentOrchestrationServiceMock.Object,
                signingSessionOrchestrationService: this.signingSessionOrchestrationServiceMock.Object,
                providerRequestOrchestrationService: this.providerRequestOrchestrationServiceMock.Object,
                dateTimeBroker: this.dateTimeBrokerMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        private void VerifyNoOtherCalls()
        {
            this.documentOrchestrationServiceMock.VerifyNoOtherCalls();
            this.signingSessionOrchestrationServiceMock.VerifyNoOtherCalls();
            this.providerRequestOrchestrationServiceMock.VerifyNoOtherCalls();
            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static DateTimeOffset GetRandomDateTimeOffset() =>
            new DateTimeRange(earliestDate: DateTime.UnixEpoch).GetValue();

        private static Expression<Func<T, bool>> SameAs<T>(T expected) =>
            actual => new CompareLogic().Compare(expected, actual).AreEqual;

        private static SigningSession CreateRandomSigningSession(SigningSessionStatus status)
        {
            return new SigningSession
            {
                Id = Guid.NewGuid(),
                TenantId = Guid.NewGuid(),
                DocumentId = Guid.NewGuid(),
                DocumentHash = GetRandomString(),
                Status = status,
                ExpirationDate = GetRandomDateTimeOffset(),
                ProviderName = GetRandomString()
            };
        }

        private static Document CreateRandomDocument(SigningSession signingSession)
        {
            return new Document
            {
                Id = signingSession.DocumentId,
                TenantId = signingSession.TenantId,
                OriginalDocumentId = Guid.NewGuid(),
                Version = 1,
                Name = GetRandomString(),
                ContentType = "application/pdf",
                Hash = signingSession.DocumentHash
            };
        }

        private static Participant CreateRandomParticipant(int signingOrder)
        {
            return new Participant
            {
                Id = Guid.NewGuid(),
                Name = GetRandomString(),
                Email = GetRandomString(),
                SigningOrder = signingOrder
            };
        }

        private static SigningAction CreateRandomSigningAction(SigningSession signingSession)
        {
            return new SigningAction
            {
                TenantId = signingSession.TenantId,
                SigningSessionId = signingSession.Id,
                ActorId = GetRandomString()
            };
        }

        private static SigningRequest CreateSigningRequest(
            SigningSession signingSession,
            Document document,
            List<Participant> participants)
        {
            return new SigningRequest
            {
                TenantId = signingSession.TenantId,
                SigningSessionId = signingSession.Id,
                DocumentName = document.Name,
                ExpirationDate = signingSession.ExpirationDate,
                Signers = participants.Select(participant =>
                    new SigningRequestSigner
                    {
                        ParticipantId = participant.Id,
                        Name = participant.Name,
                        Email = participant.Email,
                        SigningOrder = participant.SigningOrder
                    })
                        .ToList()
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

                new SigningSessionOrchestrationValidationException(
                    message: GetRandomString(),
                    innerException),

                new SigningSessionOrchestrationDependencyValidationException(
                    message: GetRandomString(),
                    innerException),

                new ProviderRequestOrchestrationValidationException(
                    message: GetRandomString(),
                    innerException),

                new ProviderRequestOrchestrationDependencyValidationException(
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

                new ProviderRequestOrchestrationDependencyException(
                    message: GetRandomString(),
                    innerException),

                new ProviderRequestOrchestrationServiceException(
                    message: GetRandomString(),
                    innerException)
            };
        }

        private static SigningAction CreateProviderAction(SigningSession signingSession, Guid? participantId = null)
        {
            return new SigningAction
            {
                TenantId = signingSession.TenantId,
                SigningSessionId = signingSession.Id,
                ParticipantId = participantId,
                ActorId = signingSession.ProviderName,
                ProviderName = signingSession.ProviderName
            };
        }

        private static SigningSession WithStatus(SigningSession signingSession, SigningSessionStatus status)
        {
            SigningSession changedSigningSession = signingSession.DeepClone();
            changedSigningSession.Status = status;

            return changedSigningSession;
        }

        private static SigningReport CreateDeclinedReport(Guid signedParticipantId, Guid declinedParticipantId)
        {
            return new SigningReport
            {
                Status = SigningReportStatus.Declined,
                Signers =
                [
                    new SignerReport { ParticipantId = signedParticipantId, SignedDate = GetRandomDateTimeOffset() },
                    new SignerReport { ParticipantId = declinedParticipantId, DeclinedDate = GetRandomDateTimeOffset() }
                ]
            };
        }
    }
}
