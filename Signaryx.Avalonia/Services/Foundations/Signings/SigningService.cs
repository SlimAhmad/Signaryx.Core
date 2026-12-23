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
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            return await this.signingApiBroker.GetSigningAsync(cancellationToken);
        }, cancellationToken);

        public ValueTask<byte[]> RetrieveSigningDocumentAsync(CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            return await this.signingApiBroker.GetSigningDocumentAsync(cancellationToken);
        }, cancellationToken);

        public ValueTask<Uri> RetrieveSigningPageAsync(CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            SigningPageAddress signingPageAddress =
                await this.signingApiBroker.GetSigningPageAsync(cancellationToken);

            ValidateSigningPageAddress(signingPageAddress);

            return signingPageAddress.Address;
        }, cancellationToken);

        public ValueTask<DateTimeOffset> AddSigningCodeAsync(CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            SigningCodeDelivery signingCodeDelivery =
                await this.signingApiBroker.PostSigningCodeAsync(cancellationToken);

            return signingCodeDelivery.ExpirationDate;
        }, cancellationToken);

        public ValueTask<Signing> ConfirmSigningCodeAsync(
            string code,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            Validate((Rule: IsInvalid(code), Parameter: nameof(code)));
            var signingCodeForm = new SigningCodeForm();
            signingCodeForm.Code = code;

            return await this.signingApiBroker.PostConfirmationAsync(signingCodeForm, cancellationToken);
        }, cancellationToken);

        public ValueTask<Signing> SignDocumentAsync(
            byte[] image,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            Validate((Rule: IsInvalid(image), Parameter: nameof(image)));
            var signatureForm = new SignatureForm();
            signatureForm.Image = image;

            return await this.signingApiBroker.PostSignatureAsync(signatureForm, cancellationToken);
        }, cancellationToken);

        public ValueTask<Signing> DeclineDocumentAsync(
            string reason,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            Validate((Rule: IsInvalid(reason), Parameter: nameof(reason)));
            var declineForm = new DeclineForm();
            declineForm.Reason = reason;

            return await this.signingApiBroker.PostDeclineAsync(declineForm, cancellationToken);
        }, cancellationToken);
    }
}
