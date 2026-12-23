// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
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
            throw new NotImplementedException();

        public ValueTask<List<DocumentPage>> RetrieveDocumentPagesAsync(CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();

        public ValueTask<Uri> RetrieveSigningPageAsync(CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();

        public ValueTask<DateTimeOffset> AddSigningCodeAsync(CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();

        public ValueTask<SigningView> ConfirmSigningCodeAsync(
            string code,
            CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();

        public ValueTask<SigningView> SignDocumentAsync(
            byte[] image,
            CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();

        public ValueTask<SigningView> DeclineDocumentAsync(
            string reason,
            CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();
    }
}
