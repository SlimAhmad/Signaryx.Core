// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using Moq;
using Signaryx.AspNetCore.Brokers.Loggings;
using Signaryx.AspNetCore.Services.Foundations.Documents;
using Signaryx.AspNetCore.Services.Foundations.SigningCodes;
using Signaryx.AspNetCore.Services.Foundations.SigningSessions;
using Signaryx.AspNetCore.Services.Orchestrations.Signings;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SignatureFields;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;

namespace Signaryx.AspNetCore.Tests.Unit.Services.Orchestrations.Signings
{
    public partial class SigningOrchestrationServiceTests
    {
        private readonly Mock<IDocumentService> documentServiceMock = new();
        private readonly Mock<ISigningSessionService> signingSessionServiceMock = new();
        private readonly Mock<ISigningCodeService> signingCodeServiceMock = new();
        private readonly Mock<ILoggingBroker> loggingBrokerMock = new();
        private readonly ISigningOrchestrationService signingOrchestrationService;

        public SigningOrchestrationServiceTests()
        {
            this.signingOrchestrationService = new SigningOrchestrationService(
                this.documentServiceMock.Object,
                this.signingSessionServiceMock.Object,
                this.signingCodeServiceMock.Object,
                this.loggingBrokerMock.Object);
        }

        private static CancellationToken TestToken =>
            TestContext.Current.CancellationToken;

        private static SigningSession CreateSigningSession(
            SigningSessionStatus status = SigningSessionStatus.InProgress,
            string providerName = null)
        {
            return new SigningSession
            {
                Id = Guid.NewGuid(),
                TenantId = Guid.NewGuid(),
                DocumentId = Guid.NewGuid(),
                Status = status,
                ExpirationDate = DateTimeOffset.UtcNow.AddDays(3),
                ProviderName = providerName
            };
        }

        private static Participant CreateParticipant(
            int signingOrder,
            ParticipantStatus status = ParticipantStatus.Pending)
        {
            return new Participant
            {
                Id = Guid.NewGuid(),
                Name = Guid.NewGuid().ToString(),
                SigningOrder = signingOrder,
                RequiresCode = true,
                ConfirmedDate = DateTimeOffset.UtcNow,
                Status = status
            };
        }

        // Differs for each participant, so that a mix-up shows.
        private static SignatureField CreateSignatureField(Participant participant)
        {
            return new SignatureField
            {
                Id = Guid.NewGuid(),
                ParticipantId = participant.Id,
                PageNumber = participant.SigningOrder,
                Left = 0.1 * participant.SigningOrder,
                Top = 0.5,
                Width = 0.3,
                Height = 0.06,
                Image = Guid.NewGuid().ToByteArray()
            };
        }

        private static Document CreateDocument(SigningSession signingSession)
        {
            return new Document
            {
                Id = signingSession.DocumentId,
                TenantId = signingSession.TenantId,
                Name = Guid.NewGuid().ToString(),
                ContentType = "application/pdf"
            };
        }

        private static SigningAction CreateSigningAction(SigningSession signingSession, Participant signer)
        {
            return new SigningAction
            {
                TenantId = signingSession.TenantId,
                SigningSessionId = signingSession.Id,
                ParticipantId = signer.Id
            };
        }

        private void SetupSigning(
            SigningSession signingSession,
            List<Participant> participants,
            Document document)
        {
            this.signingSessionServiceMock.Setup(service =>
                service.RetrieveSignatureFieldsAsync(signingSession.TenantId, signingSession.Id, TestToken))
                    .ReturnsAsync(participants.ConvertAll(CreateSignatureField));

            this.signingSessionServiceMock.Setup(service =>
                service.RetrieveSigningSessionByIdAsync(signingSession.TenantId, signingSession.Id, TestToken))
                    .ReturnsAsync(signingSession);

            this.signingSessionServiceMock.Setup(service =>
                service.RetrieveParticipantsAsync(signingSession.TenantId, signingSession.Id, TestToken))
                    .ReturnsAsync(participants);

            this.documentServiceMock.Setup(service =>
                service.RetrieveDocumentByIdAsync(signingSession.DocumentId, TestToken))
                    .ReturnsAsync(document);
        }
    }
}
