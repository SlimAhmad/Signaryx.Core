// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Signaryx.AspNetCore.Models.Services.Foundations.SignerTokens;
using Signaryx.AspNetCore.Models.Services.Foundations.SignerTokens.Exceptions;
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

        protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            bool hasToken = AuthenticationHeaderValue.TryParse(
                Request.Headers.Authorization.ToString(), out AuthenticationHeaderValue header);

            if (hasToken is false
                || string.Equals(header.Scheme, "Bearer", StringComparison.OrdinalIgnoreCase) is false)
            {
                return AuthenticateResult.NoResult();
            }

            try
            {
                Signer signer =
                    await this.signerTokenService.RetrieveSignerByTokenAsync(
                        header.Parameter, Context.RequestAborted);

                return AuthenticateResult.Success(CreateTicket(signer));
            }
            catch (SignerTokenValidationException signerTokenValidationException)
            {
                return AuthenticateResult.Fail(signerTokenValidationException);
            }
            catch (SignerTokenDependencyValidationException signerTokenDependencyValidationException)
            {
                return AuthenticateResult.Fail(signerTokenDependencyValidationException);
            }
        }

        private AuthenticationTicket CreateTicket(Signer signer)
        {
            var identity = new ClaimsIdentity(
                claims:
                [
                    new Claim(ClaimsPrincipalExtensions.TenantIdClaim, signer.TenantId.ToString()),
                    new Claim(ClaimsPrincipalExtensions.SigningSessionIdClaim, signer.SigningSessionId.ToString()),
                    new Claim(ClaimsPrincipalExtensions.ParticipantIdClaim, signer.ParticipantId.ToString())
                ],
                authenticationType: Scheme.Name);

            return new AuthenticationTicket(new ClaimsPrincipal(identity), Scheme.Name);
        }
    }
}
