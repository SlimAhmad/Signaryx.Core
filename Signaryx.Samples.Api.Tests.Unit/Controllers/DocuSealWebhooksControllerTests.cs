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
using Signaryx.Samples.Api.Controllers;
using Signaryx.Samples.Api.Models.Services.Orchestrations.Signings;
using Signaryx.Samples.Api.Services.Orchestrations.Signings;
using Xeptions;

namespace Signaryx.Samples.Api.Tests.Unit.Controllers
{
    public class DocuSealWebhooksControllerTests
    {
        private const string Body = "{ \"event_type\":  \"form.completed\" }\n";
        private readonly Mock<ISigningOrchestrationService> signingOrchestrationServiceMock = new();
        private readonly DocuSealWebhooksController docuSealWebhooksController;

        public DocuSealWebhooksControllerTests()
        {
            var httpContext = new DefaultHttpContext();
            httpContext.Request.Body = new MemoryStream(Encoding.UTF8.GetBytes(Body));
            httpContext.Request.Headers["X-Docuseal-Signature"] = "signature";

            this.docuSealWebhooksController =
                new DocuSealWebhooksController(this.signingOrchestrationServiceMock.Object)
                {
                    ControllerContext = new ControllerContext { HttpContext = httpContext }
                };
        }

        private static CancellationToken TestToken =>
            TestContext.Current.CancellationToken;

        [Fact]
        public async Task ShouldPassMessageOnUnchangedAsync()
        {
            // given
            Guid tenantId = Guid.NewGuid();
            var signing = new Signing { Id = Guid.NewGuid() };

            this.signingOrchestrationServiceMock.Setup(service =>
                service.ProcessSigningWebhookAsync(
                    tenantId,
                    It.Is<SigningWebhook>(signingWebhook =>
                        signingWebhook.Body == Body
                            && signingWebhook.Headers["X-Docuseal-Signature"] == "signature"),
                    TestToken))
                        .ReturnsAsync(signing);

            // when
            ActionResult<Signing> actualResult =
                await this.docuSealWebhooksController.PostDocuSealWebhookAsync(tenantId, TestToken);

            // then
            actualResult.Result.Should().BeAssignableTo<ObjectResult>()
                .Which.Value.Should().BeSameAs(signing);
        }

        [Theory]
        [MemberData(nameof(SigningsControllerTests.Failures), MemberType = typeof(SigningsControllerTests))]
        public async Task ShouldReturnErrorAsync(Xeption failure, int expectedStatusCode)
        {
            // given
            this.signingOrchestrationServiceMock.Setup(service =>
                service.ProcessSigningWebhookAsync(It.IsAny<Guid>(), It.IsAny<SigningWebhook>(), TestToken))
                    .ThrowsAsync(failure);

            // when
            ActionResult<Signing> actualResult =
                await this.docuSealWebhooksController.PostDocuSealWebhookAsync(Guid.NewGuid(), TestToken);

            // then
            actualResult.Result.Should().BeAssignableTo<ObjectResult>()
                .Which.StatusCode.Should().Be(expectedStatusCode);
        }
    }
}
