// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Blazor.Brokers.DateTimes;
using Signaryx.Blazor.Brokers.Identifiers;
using Signaryx.Blazor.Brokers.Loggings;
using Signaryx.Blazor.Brokers.Signaryxes;
using Signaryx.Blazor.Models.Views.AgreementViews;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SignatureFields;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;

namespace Signaryx.Blazor.Services.Views.AgreementViews
{
    internal partial class AgreementViewService : IAgreementViewService
    {
        private readonly ISignaryxBroker signaryxBroker;
        private readonly IIdentifierBroker identifierBroker;
        private readonly IDateTimeBroker dateTimeBroker;
        private readonly ILoggingBroker loggingBroker;

        public AgreementViewService(
            ISignaryxBroker signaryxBroker,
            IIdentifierBroker identifierBroker,
            IDateTimeBroker dateTimeBroker,
            ILoggingBroker loggingBroker)
        {
            this.signaryxBroker = signaryxBroker;
            this.identifierBroker = identifierBroker;
            this.dateTimeBroker = dateTimeBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<AgreementView> SendAgreementViewAsync(
            AgreementView agreementView,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            ValidateAgreementView(agreementView);
            DateTimeOffset now = await this.dateTimeBroker.GetCurrentDateTimeOffsetAsync();
            Document document = await AddDocumentAsync(agreementView, now, cancellationToken);

            SigningSession signingSession =
                await CreateSigningSessionAsync(agreementView, document, now, cancellationToken);

            SigningSession openSigningSession =
                await OpenSigningSessionAsync(signingSession, cancellationToken);

            agreementView.Id = openSigningSession.Id;
            agreementView.ExpirationDate = now.AddDays(agreementView.DaysToSign);
            agreementView.Status = openSigningSession.Status;

            return agreementView;
        }, cancellationToken);

        private async ValueTask<Document> AddDocumentAsync(
            AgreementView agreementView,
            DateTimeOffset now,
            CancellationToken cancellationToken)
        {
            Guid documentId = await this.identifierBroker.GetIdentifierAsync(cancellationToken);

            var document = new Document
            {
                Id = documentId,
                TenantId = agreementView.TenantId,
                OriginalDocumentId = documentId,
                Version = 1,
                Name = agreementView.DocumentName,
                ContentType = "application/pdf",
                CreatedDate = now
            };

            using var content = new MemoryStream(agreementView.Content);

            return await this.signaryxBroker.AddDocumentAsync(document, content, cancellationToken);
        }

        private async ValueTask<SigningSession> CreateSigningSessionAsync(
            AgreementView agreementView,
            Document document,
            DateTimeOffset now,
            CancellationToken cancellationToken)
        {
            var signingSession = new SigningSession
            {
                Id = await this.identifierBroker.GetIdentifierAsync(cancellationToken),
                TenantId = agreementView.TenantId,
                DocumentId = document.Id,
                DocumentHash = document.Hash,
                Status = SigningSessionStatus.Created,
                ExpirationDate = now.AddDays(agreementView.DaysToSign),
                ProviderName = agreementView.ProviderName,
                CreatedBy = agreementView.SenderId,
                CreatedDate = now,
                UpdatedDate = now
            };

            List<Participant> participants = [];
            List<SignatureField> signatureFields = [];

            foreach (SignerView signerView in agreementView.Signers)
            {
                signerView.Id = await this.identifierBroker.GetIdentifierAsync(cancellationToken);
                Guid signatureFieldId = await this.identifierBroker.GetIdentifierAsync(cancellationToken);
                participants.Add(MapToParticipant(signerView, signingSession));
                signatureFields.Add(MapToSignatureField(signatureFieldId, signerView, signingSession));
            }

            return await this.signaryxBroker.CreateSigningSessionAsync(
                signingSession, participants, signatureFields, cancellationToken);
        }

        private async ValueTask<SigningSession> OpenSigningSessionAsync(
            SigningSession signingSession,
            CancellationToken cancellationToken)
        {
            var signingAction = new SigningAction
            {
                TenantId = signingSession.TenantId,
                SigningSessionId = signingSession.Id,
                ActorId = signingSession.CreatedBy
            };

            return signingSession.ProviderName is null
                ? await this.signaryxBroker.StartSigningSessionAsync(signingAction, cancellationToken)
                : await this.signaryxBroker.SendProviderSigningSessionAsync(signingAction, cancellationToken);
        }

        private static Participant MapToParticipant(SignerView signerView, SigningSession signingSession)
        {
            return new Participant
            {
                Id = signerView.Id,
                TenantId = signingSession.TenantId,
                SigningSessionId = signingSession.Id,
                Name = signerView.Name,
                Email = signerView.Email,
                Role = signerView.Role,
                SigningOrder = signerView.SigningOrder,
                RequiresCode = signerView.RequiresCode,
                Status = ParticipantStatus.Pending,
                CreatedDate = signingSession.CreatedDate
            };
        }

        private static SignatureField MapToSignatureField(
            Guid signatureFieldId,
            SignerView signerView,
            SigningSession signingSession)
        {
            return new SignatureField
            {
                Id = signatureFieldId,
                TenantId = signingSession.TenantId,
                SigningSessionId = signingSession.Id,
                ParticipantId = signerView.Id,
                PageNumber = signerView.PageNumber,
                Left = signerView.Left,
                Top = signerView.Top,
                Width = signerView.Width,
                Height = signerView.Height,
                CreatedDate = signingSession.CreatedDate
            };
        }
    }
}
