// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Avalonia.Models.Services.Foundations.Signings;

namespace Signaryx.Avalonia.Services.Foundations.Signings
{
    internal interface ISigningService
    {
        ValueTask<Signing> RetrieveSigningAsync(CancellationToken cancellationToken = default);

        ValueTask<byte[]> RetrieveSigningDocumentAsync(CancellationToken cancellationToken = default);

        ValueTask<Uri> RetrieveSigningPageAsync(CancellationToken cancellationToken = default);

        ValueTask<DateTimeOffset> AddSigningCodeAsync(CancellationToken cancellationToken = default);

        ValueTask<Signing> ConfirmSigningCodeAsync(
            string code,
            CancellationToken cancellationToken = default);

        ValueTask<Signing> SignDocumentAsync(
            byte[] image,
            CancellationToken cancellationToken = default);

        ValueTask<Signing> DeclineDocumentAsync(
            string reason,
            CancellationToken cancellationToken = default);
    }
}
