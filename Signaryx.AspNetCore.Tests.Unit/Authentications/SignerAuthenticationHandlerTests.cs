// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Text.Encodings.Web;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;
using Signaryx.AspNetCore.Authentications;
using Signaryx.AspNetCore.Models.Services.Foundations.SignerTokens;
using Signaryx.AspNetCore.Models.Services.Foundations.SignerTokens.Exceptions;
using Signaryx.AspNetCore.Services.Foundations.SignerTokens;
using Xeptions;

namespace Signaryx.AspNetCore.Tests.Unit.Authentications
{
    public class SignerAuthenticationHandlerTests
    {
        private readonly Mock<ISignerTokenService> signerTokenServiceMock = new();

        [Fact]
        public async Task ShouldAcceptSignerTokenAsync()
        {
            // given
            var signer = new Signer
            {
                TenantId = Guid.NewGuid(),
                SigningSessionId = Guid.NewGuid(),
                ParticipantId = Guid.NewGuid()
            };

            this.signerTokenServiceMock.Setup(service =>
                service.RetrieveSignerByTokenAsync("some-token", It.IsAny<CancellationToken>()))
                    .ReturnsAsync(signer);

            // when
            AuthenticateResult actualResult = await AuthenticateAsync("Bearer some-token");

            // then
            actualResult.Succeeded.Should().BeTrue();
            actualResult.Principal.GetSigner().Should().BeEquivalentTo(signer);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("Basic some-token")]
        [InlineData("some-token")]
        public async Task ShouldIgnoreRequestWithoutBearerTokenAsync(string authorization)
        {
            // given . when
            AuthenticateResult actualResult = await AuthenticateAsync(authorization);

            // then
            actualResult.None.Should().BeTrue();
            this.signerTokenServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRefuseInvalidSignerTokenAsync()
        {
            // given
            var innerException = new Xeption("Some error.");

            this.signerTokenServiceMock.SetupSequence(service =>
                service.RetrieveSignerByTokenAsync("some-token", It.IsAny<CancellationToken>()))
                    .ThrowsAsync(new SignerTokenValidationException("Invalid.", innerException))
                    .ThrowsAsync(new SignerTokenDependencyValidationException("Refused.", innerException));

            // when
            AuthenticateResult invalidResult = await AuthenticateAsync("Bearer some-token");
            AuthenticateResult refusedResult = await AuthenticateAsync("Bearer some-token");

            // then
            invalidResult.Succeeded.Should().BeFalse();
            invalidResult.Failure.Should().NotBeNull();
            refusedResult.Succeeded.Should().BeFalse();
            refusedResult.Failure.Should().NotBeNull();
        }

        private async ValueTask<AuthenticateResult> AuthenticateAsync(string authorization)
        {
            var optionsMonitorMock = new Mock<IOptionsMonitor<AuthenticationSchemeOptions>>();

            optionsMonitorMock.Setup(monitor =>
                monitor.Get(It.IsAny<string>()))
                    .Returns(new AuthenticationSchemeOptions());

            var signerAuthenticationHandler = new SignerAuthenticationHandler(
                optionsMonitorMock.Object,
                NullLoggerFactory.Instance,
                UrlEncoder.Default,
                this.signerTokenServiceMock.Object);

            var httpContext = new DefaultHttpContext();
            httpContext.Request.Headers.Authorization = authorization;

            await signerAuthenticationHandler.InitializeAsync(
                new AuthenticationScheme(
                    SignerAuthentication.SchemeName,
                    displayName: null,
                    handlerType: typeof(SignerAuthenticationHandler)),
                httpContext);

            return await signerAuthenticationHandler.AuthenticateAsync();
        }
    }
}
