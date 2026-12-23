// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.DataProtection;

namespace Signaryx.AspNetCore.Brokers.Protections
{
    internal class ProtectionBroker : IProtectionBroker
    {
        private const string Purpose = "Signaryx.AspNetCore.SignerTokens.v1";
        private readonly ITimeLimitedDataProtector dataProtector;

        public ProtectionBroker(IDataProtectionProvider dataProtectionProvider)
        {
            this.dataProtector = dataProtectionProvider.CreateProtector(Purpose)
                .ToTimeLimitedDataProtector();
        }

        public async ValueTask<string> ProtectAsync(
            string text,
            DateTimeOffset expirationDate,
            CancellationToken cancellationToken = default)
        {
            return this.dataProtector.Protect(text, expirationDate);
        }

        public async ValueTask<string> UnprotectAsync(
            string protectedText,
            CancellationToken cancellationToken = default)
        {
            return this.dataProtector.Unprotect(protectedText);
        }
    }
}
