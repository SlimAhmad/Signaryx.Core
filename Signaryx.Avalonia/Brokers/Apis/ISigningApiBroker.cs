// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using Signaryx.Avalonia.Models.Services.Foundations.Signings;

namespace Signaryx.Avalonia.Brokers.Apis
{
    internal interface ISigningApiBroker
    {
        ValueTask<Signing> GetSigningAsync(CancellationToken cancellationToken = default);

        ValueTask<byte[]> GetSigningDocumentAsync(CancellationToken cancellationToken = default);

        ValueTask<SigningPageAddress> GetSigningPageAsync(CancellationToken cancellationToken = default);

        ValueTask<SigningCodeDelivery> PostSigningCodeAsync(CancellationToken cancellationToken = default);

        ValueTask<Signing> PostConfirmationAsync(
            SigningCodeForm signingCodeForm,
            CancellationToken cancellationToken = default);

        ValueTask<Signing> PostSignatureAsync(
            SignatureForm signatureForm,
            CancellationToken cancellationToken = default);

        ValueTask<Signing> PostDeclineAsync(
            DeclineForm declineForm,
            CancellationToken cancellationToken = default);
    }
}
