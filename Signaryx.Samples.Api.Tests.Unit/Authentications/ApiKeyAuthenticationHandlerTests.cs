// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;
using Signaryx.Samples.Api.Authentications;
using Signaryx.Samples.Api.Models.Configurations;

namespace Signaryx.Samples.Api.Tests.Unit.Authentications
{
    public class ApiKeyAuthenticationHandlerTests
    {
        [Fact]
        public async Task ShouldAcceptKeyAsync()
        {
            // given
            var apiKeyConfiguration = new ApiKeyConfiguration { Key = "some-key", TenantId = Guid.NewGuid() };

            // when
            AuthenticateResult actualResult = await AuthenticateAsync(apiKeyConfiguration, key: "some-key");

            // then
            actualResult.Succeeded.Should().BeTrue();
            actualResult.Principal.GetTenantId().Should().Be(apiKeyConfiguration.TenantId);
            actualResult.Principal.GetActorId().Should().NotBeNullOrWhiteSpace();
        }

        [Theory]
        [InlineData("some-key", null)]
        [InlineData("some-key", "")]
        [InlineData("some-key", "Some-key")]
        [InlineData(null, null)]
        [InlineData("", "")]
        [InlineData(" ", " ")]
        public async Task ShouldRefuseKeyAsync(string configuredKey, string key)
        {
            // given
            var apiKeyConfiguration = new ApiKeyConfiguration { Key = configuredKey, TenantId = Guid.NewGuid() };

            // when
            AuthenticateResult actualResult = await AuthenticateAsync(apiKeyConfiguration, key);

            // then
            actualResult.Succeeded.Should().BeFalse();
        }

        private static async ValueTask<AuthenticateResult> AuthenticateAsync(
            ApiKeyConfiguration apiKeyConfiguration,
            string key)
        {
            var optionsMonitorMock = new Mock<IOptionsMonitor<AuthenticationSchemeOptions>>();

            optionsMonitorMock.Setup(monitor =>
                monitor.Get(It.IsAny<string>()))
                    .Returns(new AuthenticationSchemeOptions());

            var apiKeyAuthenticationHandler = new ApiKeyAuthenticationHandler(
                optionsMonitorMock.Object,
                NullLoggerFactory.Instance,
                UrlEncoder.Default,
                apiKeyConfiguration);

            var httpContext = new DefaultHttpContext();
            httpContext.Request.Headers[ApiKeyAuthenticationHandler.HeaderName] = key;

            await apiKeyAuthenticationHandler.InitializeAsync(
                new AuthenticationScheme(
                    ApiKeyAuthenticationHandler.SchemeName,
                    displayName: null,
                    handlerType: typeof(ApiKeyAuthenticationHandler)),
                httpContext);

            return await apiKeyAuthenticationHandler.AuthenticateAsync();
        }
    }
}
