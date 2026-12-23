// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Signaryx.AspNetCore.Services.Foundations.SignerTokens;

namespace Signaryx.AspNetCore.Authentications
{
    internal class SignerAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
    {
        private readonly ISignerTokenService signerTokenService;

        public SignerAuthenticationHandler(
            IOptionsMonitor<AuthenticationSchemeOptions> options,
            ILoggerFactory loggerFactory,
            UrlEncoder urlEncoder,
            ISignerTokenService signerTokenService)
            : base(options, loggerFactory, urlEncoder)
        {
            this.signerTokenService = signerTokenService;
        }

        protected override Task<AuthenticateResult> HandleAuthenticateAsync() =>
            throw new NotImplementedException();
    }
}
