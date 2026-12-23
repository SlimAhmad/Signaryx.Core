// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Avalonia.Brokers.Apis;
using Signaryx.Avalonia.Brokers.Loggings;
using Signaryx.Avalonia.Models.Services.Foundations.Signings;

namespace Signaryx.Avalonia.Services.Foundations.Signings
{
    internal partial class SigningService : ISigningService
    {
        private readonly ISigningApiBroker signingApiBroker;
        private readonly ILoggingBroker loggingBroker;

        public SigningService(
            ISigningApiBroker signingApiBroker,
            ILoggingBroker loggingBroker)
        {
            this.signingApiBroker = signingApiBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<Signing> RetrieveSigningAsync(CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();

        public ValueTask<byte[]> RetrieveSigningDocumentAsync(CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();

        public ValueTask<Uri> RetrieveSigningPageAsync(CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();

        public ValueTask<DateTimeOffset> AddSigningCodeAsync(CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();

        public ValueTask<Signing> ConfirmSigningCodeAsync(
            string code,
            CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();

        public ValueTask<Signing> SignDocumentAsync(
            byte[] image,
            CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();

        public ValueTask<Signing> DeclineDocumentAsync(
            string reason,
            CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();
    }
}
