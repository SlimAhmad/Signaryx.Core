// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Signaryx.Samples.Api.Models.Configurations;

namespace Signaryx.Samples.Api.Authentications
{
    public class ApiKeyAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
    {
        public const string SchemeName = "ApiKey";
        public const string HeaderName = "X-Api-Key";
        private readonly ApiKeyConfiguration apiKeyConfiguration;

        public ApiKeyAuthenticationHandler(
            IOptionsMonitor<AuthenticationSchemeOptions> options,
            ILoggerFactory loggerFactory,
            UrlEncoder urlEncoder,
            ApiKeyConfiguration apiKeyConfiguration)
            : base(options, loggerFactory, urlEncoder)
        {
            this.apiKeyConfiguration = apiKeyConfiguration;
        }

        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            string key = Request.Headers[HeaderName].ToString();

            return Task.FromResult(IsValid(key)
                ? AuthenticateResult.Success(CreateTicket())
                : AuthenticateResult.Fail("API key is missing or wrong."));
        }

        private bool IsValid(string key)
        {
            return string.IsNullOrWhiteSpace(this.apiKeyConfiguration.Key) is false
                && CryptographicOperations.FixedTimeEquals(
                    left: SHA256.HashData(Encoding.UTF8.GetBytes(key)),
                    right: SHA256.HashData(Encoding.UTF8.GetBytes(this.apiKeyConfiguration.Key)));
        }

        private AuthenticationTicket CreateTicket()
        {
            var identity = new ClaimsIdentity(
                claims:
                [
                    new Claim(ClaimsPrincipalExtensions.TenantIdClaim, this.apiKeyConfiguration.TenantId.ToString()),
                    new Claim(ClaimTypes.NameIdentifier, "sample-api")
                ],
                authenticationType: Scheme.Name);

            return new AuthenticationTicket(new ClaimsPrincipal(identity), Scheme.Name);
        }
    }
}
