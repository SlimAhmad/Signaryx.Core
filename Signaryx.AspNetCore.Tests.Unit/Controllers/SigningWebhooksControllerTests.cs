// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Signaryx.Abstractions.SigningProviders;
using Signaryx.AspNetCore.Controllers;
using Signaryx.AspNetCore.Models.Services.Orchestrations.Signings.Exceptions;
using Signaryx.AspNetCore.Services.Orchestrations.Signings;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Foundations.SigningSessions.Exceptions;
using Xeptions;

namespace Signaryx.AspNetCore.Tests.Unit.Controllers
{
    public class SigningWebhooksControllerTests
    {
        private const string Body = "{ \"event_type\": \"form.completed\" }\n";
        private readonly Mock<ISigningOrchestrationService> signingOrchestrationServiceMock = new();
        private readonly SigningWebhooksController signingWebhooksController;

        public SigningWebhooksControllerTests()
        {
            var httpContext = new DefaultHttpContext();
            httpContext.Request.Body = new MemoryStream(Encoding.UTF8.GetBytes(Body));
            httpContext.Request.Headers["X-Docuseal-Signature"] = "some-signature";

            this.signingWebhooksController = new SigningWebhooksController(this.signingOrchestrationServiceMock.Object);
            this.signingWebhooksController.ControllerContext = new ControllerContext { HttpContext = httpContext };
        }

        private static CancellationToken TestToken =>
            TestContext.Current.CancellationToken;

        public static TheoryData<Xeption, int> Failures()
        {
            var someException = new Xeption("Some error.");
            var notFoundException = new NotFoundSigningSessionException("Not found.");

            return new TheoryData<Xeption, int>
            {
                { new SigningOrchestrationValidationException("Invalid.", someException), 400 },
                { new SigningOrchestrationDependencyValidationException("Invalid.", someException), 400 },
                { new SigningOrchestrationDependencyValidationException("Invalid.", notFoundException), 404 },
                { new SigningOrchestrationDependencyException("Failed.", someException), 500 },
                { new SigningOrchestrationServiceException("Failed.", someException), 500 }
            };
        }

        [Fact]
        public async Task ShouldReturnOkWithoutContentOnPostAsync()
        {
            // given
            Guid tenantId = Guid.NewGuid();

            this.signingOrchestrationServiceMock.Setup(service =>
                service.ProcessSigningWebhookAsync(
                    tenantId,
                    It.Is<SigningWebhook>(signingWebhook =>
                        signingWebhook.Body == Body
                            && signingWebhook.Headers["X-Docuseal-Signature"] == "some-signature"),
                    TestToken))
                        .ReturnsAsync(new SigningSession());

            // when
            ActionResult actualResult =
                await this.signingWebhooksController.PostSigningWebhookAsync(tenantId, TestToken);

            // then
            actualResult.Should().BeOfType<OkResult>();
            this.signingOrchestrationServiceMock.VerifyAll();
        }

        [Theory]
        [MemberData(nameof(Failures), DisableDiscoveryEnumeration = true)]
        public async Task ShouldReturnErrorOnPostAsync(Xeption failure, int expectedStatusCode)
        {
            // given
            this.signingOrchestrationServiceMock.Setup(service =>
                service.ProcessSigningWebhookAsync(It.IsAny<Guid>(), It.IsAny<SigningWebhook>(), TestToken))
                    .ThrowsAsync(failure);

            // when
            ActionResult actualResult =
                await this.signingWebhooksController.PostSigningWebhookAsync(Guid.NewGuid(), TestToken);

            // then
            actualResult.Should().BeAssignableTo<ObjectResult>()
                .Which.StatusCode.Should().Be(expectedStatusCode);
        }
    }
}
