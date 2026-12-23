// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Avalonia.Brokers.Loggings;
using Signaryx.Avalonia.Models.Services.Foundations.DocumentPages;
using Signaryx.Avalonia.Models.Services.Foundations.Signings;
using Signaryx.Avalonia.Models.Views.SigningViews;
using Signaryx.Avalonia.Services.Foundations.DocumentPages;
using Signaryx.Avalonia.Services.Foundations.Signings;

namespace Signaryx.Avalonia.Services.Orchestrations.SigningViews
{
    internal partial class SigningViewOrchestrationService : ISigningViewOrchestrationService
    {
        private readonly ISigningService signingService;
        private readonly IDocumentPageService documentPageService;
        private readonly ILoggingBroker loggingBroker;

        public SigningViewOrchestrationService(
            ISigningService signingService,
            IDocumentPageService documentPageService,
            ILoggingBroker loggingBroker)
        {
            this.signingService = signingService;
            this.documentPageService = documentPageService;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<SigningView> RetrieveSigningViewAsync(CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            Signing signing = await this.signingService.RetrieveSigningAsync(cancellationToken);

            return MapToSigningView(signing);
        }, cancellationToken);

        public ValueTask<List<DocumentPage>> RetrieveDocumentPagesAsync(
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            byte[] document = await this.signingService.RetrieveSigningDocumentAsync(cancellationToken);

            return await this.documentPageService.RetrieveDocumentPagesAsync(document, cancellationToken);
        }, cancellationToken);

        public ValueTask<Uri> RetrieveSigningPageAsync(CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            return await this.signingService.RetrieveSigningPageAsync(cancellationToken);
        }, cancellationToken);

        public ValueTask<DateTimeOffset> AddSigningCodeAsync(CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            return await this.signingService.AddSigningCodeAsync(cancellationToken);
        }, cancellationToken);

        public ValueTask<SigningView> ConfirmSigningCodeAsync(
            string code,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            Signing signing = await this.signingService.ConfirmSigningCodeAsync(code, cancellationToken);

            return MapToSigningView(signing);
        }, cancellationToken);

        public ValueTask<SigningView> SignDocumentAsync(
            byte[] image,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            Signing signing = await this.signingService.SignDocumentAsync(image, cancellationToken);

            return MapToSigningView(signing);
        }, cancellationToken);

        public ValueTask<SigningView> DeclineDocumentAsync(
            string reason,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            Signing signing = await this.signingService.DeclineDocumentAsync(reason, cancellationToken);

            return MapToSigningView(signing);
        }, cancellationToken);

        private static SigningView MapToSigningView(Signing signing)
        {
            return new SigningView
            {
                DocumentName = signing.DocumentName,
                SignerName = signing.SignerName,
                ProviderName = signing.ProviderName,
                ExpirationDate = signing.ExpirationDate,
                RequiresCode = signing.RequiresCode,
                HasDocument = signing.Status is SigningStatus.InProgress or SigningStatus.Completed,
                State = FindState(signing),
                Fields = MapToSigningFieldViews(signing.Fields)
            };
        }

        // An API with an older version of Signaryx.AspNetCore doesn't send the fields.
        private static List<SigningFieldView> MapToSigningFieldViews(List<SigningField> signingFields)
        {
            return (signingFields ?? []).Select(signingField => new SigningFieldView
            {
                PageNumber = signingField.PageNumber,
                Left = signingField.Left,
                Top = signingField.Top,
                Width = signingField.Width,
                Height = signingField.Height
            }).ToList();
        }

        private static SigningViewState FindState(Signing signing)
        {
            return signing switch
            {
                { Status: SigningStatus.Completed } => SigningViewState.Completed,
                { Status: SigningStatus.Declined } => SigningViewState.Declined,
                { Status: SigningStatus.Expired } => SigningViewState.Expired,
                { Status: SigningStatus.Cancelled } => SigningViewState.Cancelled,
                { Status: SigningStatus.Created } => SigningViewState.Waiting,
                { SignerStatus: SignerStatus.Declined } => SigningViewState.Declined,
                { SignerStatus: SignerStatus.Signed } => SigningViewState.Signed,
                { ProviderName: not null } => SigningViewState.SigningWithProvider,
                { IsTurn: false } => SigningViewState.Waiting,
                { RequiresCode: true, ConfirmedDate: null } => SigningViewState.ConfirmingCode,
                _ => SigningViewState.Signing
            };
        }
    }
}
