// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Brokers.DateTimes;
using Signaryx.Core.Brokers.Loggings;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SignatureFields;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Managements.SigningInvitations;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;
using Signaryx.Core.Services.Coordinations.ProviderSignings;
using Signaryx.Core.Services.Coordinations.SigningRequests;

namespace Signaryx.Core.Services.Managements.SigningInvitations
{
    internal partial class SigningInvitationManagementService : ISigningInvitationManagementService
    {
        private const string PdfContentType = "application/pdf";
        private readonly ISigningRequestCoordinationService signingRequestCoordinationService;
        private readonly IProviderSigningCoordinationService providerSigningCoordinationService;
        private readonly IDateTimeBroker dateTimeBroker;
        private readonly ILoggingBroker loggingBroker;

        public SigningInvitationManagementService(
            ISigningRequestCoordinationService signingRequestCoordinationService,
            IProviderSigningCoordinationService providerSigningCoordinationService,
            IDateTimeBroker dateTimeBroker,
            ILoggingBroker loggingBroker)
        {
            this.signingRequestCoordinationService = signingRequestCoordinationService;
            this.providerSigningCoordinationService = providerSigningCoordinationService;
            this.dateTimeBroker = dateTimeBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<SigningSession> SendDocumentAsync(
            SigningInvitation signingInvitation,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateSigningInvitation(signingInvitation);

            DateTimeOffset currentDate =
                await this.dateTimeBroker.GetCurrentDateTimeOffsetAsync();

            Document document =
                await this.signingRequestCoordinationService.EnsureDocumentAsync(
                    CreateDocument(signingInvitation, currentDate),
                    signingInvitation.Content,
                    cancellationToken);

            SigningSession createdSigningSession =
                await this.signingRequestCoordinationService.CreateSigningSessionAsync(
                    CreateSigningSession(signingInvitation, document, currentDate),
                    CreateParticipants(signingInvitation, currentDate),
                    CreateSignatureFields(signingInvitation, currentDate),
                    cancellationToken);

            return await SendAsync(createdSigningSession, cancellationToken);
        }, cancellationToken);

        private async ValueTask<SigningSession> SendAsync(
            SigningSession signingSession,
            CancellationToken cancellationToken)
        {
            var signingAction = new SigningAction
            {
                TenantId = signingSession.TenantId,
                SigningSessionId = signingSession.Id,
                ActorId = signingSession.CreatedBy
            };

            if (signingSession.ProviderName is null)
            {
                return await this.signingRequestCoordinationService.StartSigningSessionAsync(
                    signingAction, cancellationToken);
            }

            return await this.providerSigningCoordinationService.SendSigningSessionAsync(
                signingAction, cancellationToken);
        }

        private static Document CreateDocument(
            SigningInvitation signingInvitation,
            DateTimeOffset currentDate)
        {
            return new Document
            {
                Id = signingInvitation.DocumentId,
                TenantId = signingInvitation.TenantId,
                OriginalDocumentId = signingInvitation.DocumentId,
                Version = 1,
                Name = signingInvitation.DocumentName,
                ContentType = PdfContentType,
                CreatedDate = currentDate
            };
        }

        private static SigningSession CreateSigningSession(
            SigningInvitation signingInvitation,
            Document document,
            DateTimeOffset currentDate)
        {
            return new SigningSession
            {
                Id = signingInvitation.Id,
                TenantId = signingInvitation.TenantId,
                DocumentId = document.Id,
                DocumentHash = document.Hash,
                Status = SigningSessionStatus.Created,
                ExpirationDate = signingInvitation.ExpirationDate,
                ProviderName = signingInvitation.ProviderName,
                CreatedBy = signingInvitation.SentBy,
                CreatedDate = currentDate,
                UpdatedDate = currentDate
            };
        }

        private static List<Participant> CreateParticipants(
            SigningInvitation signingInvitation,
            DateTimeOffset currentDate)
        {
            return signingInvitation.Signers.Select(signer => new Participant
            {
                Id = signer.Id,
                TenantId = signingInvitation.TenantId,
                SigningSessionId = signingInvitation.Id,
                Name = signer.Name,
                Email = signer.Email,
                Role = signer.Role,
                SigningOrder = signer.SigningOrder,
                RequiresCode = signer.RequiresCode,
                Status = ParticipantStatus.Pending,
                CreatedDate = currentDate
            }).ToList();
        }

        private static List<SignatureField> CreateSignatureFields(
            SigningInvitation signingInvitation,
            DateTimeOffset currentDate)
        {
            return signingInvitation.Signers.SelectMany(signer =>
                signer.Places.Select(place => new SignatureField
                {
                    Id = place.Id,
                    TenantId = signingInvitation.TenantId,
                    SigningSessionId = signingInvitation.Id,
                    ParticipantId = signer.Id,
                    PageNumber = place.PageNumber,
                    Left = place.Left,
                    Top = place.Top,
                    Width = place.Width,
                    Height = place.Height,
                    CreatedDate = currentDate
                })).ToList();
        }
    }
}
