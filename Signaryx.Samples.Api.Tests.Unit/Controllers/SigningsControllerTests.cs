// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.IO;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Signaryx.Core.Models.Services.Foundations.SigningSessions.Exceptions;
using Signaryx.Samples.Api.Authentications;
using Signaryx.Samples.Api.Controllers;
using Signaryx.Samples.Api.Models.Controllers.Signings;
using Signaryx.Samples.Api.Models.Services.Orchestrations.Signings;
using Signaryx.Samples.Api.Models.Services.Orchestrations.Signings.Exceptions;
using Signaryx.Samples.Api.Services.Orchestrations.Signings;
using Xeptions;

namespace Signaryx.Samples.Api.Tests.Unit.Controllers
{
    public class SigningsControllerTests
    {
        private readonly Mock<ISigningOrchestrationService> signingOrchestrationServiceMock = new();
        private readonly SigningsController signingsController;
        private readonly Guid tenantId = Guid.NewGuid();

        public SigningsControllerTests()
        {
            var identity = new ClaimsIdentity(
            [
                new Claim(ClaimsPrincipalExtensions.TenantIdClaim, this.tenantId.ToString()),
                new Claim(ClaimTypes.NameIdentifier, "someone")
            ]);

            this.signingsController = new SigningsController(this.signingOrchestrationServiceMock.Object)
            {
                ControllerContext = new ControllerContext
                {
                    HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(identity) }
                }
            };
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
        public async Task ShouldReturnCreatedOnPostAsync()
        {
            // given
            var signing = new Signing { Id = Guid.NewGuid() };
            var signingForm = new SigningForm { Signers = [new Signer()] };

            this.signingOrchestrationServiceMock.Setup(service =>
                service.SubmitSigningAsync(
                    It.Is<SigningSubmission>(signingSubmission =>
                        signingSubmission.TenantId == this.tenantId
                            && signingSubmission.ActorId == "someone"
                            && signingSubmission.Signers == signingForm.Signers),
                    TestToken))
                        .ReturnsAsync(signing);

            // when
            ActionResult<Signing> actualResult =
                await this.signingsController.PostSigningAsync(signingForm, TestToken);

            // then
            AssertResult(actualResult.Result, expectedStatusCode: 201, expectedValue: signing);
        }

        [Fact]
        public async Task ShouldReturnOkOnGetAsync()
        {
            // given
            var signing = new Signing { Id = Guid.NewGuid() };

            this.signingOrchestrationServiceMock.Setup(service =>
                service.RetrieveSigningByIdAsync(this.tenantId, signing.Id, TestToken))
                    .ReturnsAsync(signing);

            // when
            ActionResult<Signing> actualResult =
                await this.signingsController.GetSigningByIdAsync(signing.Id, TestToken);

            // then
            AssertResult(actualResult.Result, expectedStatusCode: 200, expectedValue: signing);
        }

        [Fact]
        public async Task ShouldReturnOkOnPutStatusAsync()
        {
            // given
            var signing = new Signing { Id = Guid.NewGuid() };

            this.signingOrchestrationServiceMock.Setup(service =>
                service.RefreshSigningByIdAsync(this.tenantId, signing.Id, TestToken))
                    .ReturnsAsync(signing);

            // when
            ActionResult<Signing> actualResult =
                await this.signingsController.PutSigningStatusAsync(signing.Id, TestToken);

            // then
            AssertResult(actualResult.Result, expectedStatusCode: 200, expectedValue: signing);
        }

        [Fact]
        public async Task ShouldReturnFileOnGetSignedDocumentAsync()
        {
            // given
            Guid signingId = Guid.NewGuid();

            var signedDocument = new SignedDocument
            {
                Name = "Offer letter.pdf",
                ContentType = "application/pdf",
                Content = new MemoryStream()
            };

            this.signingOrchestrationServiceMock.Setup(service =>
                service.RetrieveSignedDocumentAsync(this.tenantId, signingId, TestToken))
                    .ReturnsAsync(signedDocument);

            // when
            ActionResult actualResult =
                await this.signingsController.GetSignedDocumentAsync(signingId, TestToken);

            // then
            FileStreamResult fileResult = actualResult.Should().BeOfType<FileStreamResult>().Subject;
            fileResult.FileStream.Should().BeSameAs(signedDocument.Content);
            fileResult.ContentType.Should().Be(signedDocument.ContentType);
            fileResult.FileDownloadName.Should().Be(signedDocument.Name);
        }

        [Theory]
        [MemberData(nameof(Failures))]
        public async Task ShouldReturnErrorOnGetAsync(Xeption failure, int expectedStatusCode)
        {
            // given
            this.signingOrchestrationServiceMock.Setup(service =>
                service.RetrieveSigningByIdAsync(It.IsAny<Guid>(), It.IsAny<Guid>(), TestToken))
                    .ThrowsAsync(failure);

            // when
            ActionResult<Signing> actualResult =
                await this.signingsController.GetSigningByIdAsync(Guid.NewGuid(), TestToken);

            // then
            actualResult.Result.Should().BeAssignableTo<ObjectResult>()
                .Which.StatusCode.Should().Be(expectedStatusCode);
        }

        [Theory]
        [MemberData(nameof(Failures))]
        public async Task ShouldReturnErrorOnPutStatusAsync(Xeption failure, int expectedStatusCode)
        {
            // given
            this.signingOrchestrationServiceMock.Setup(service =>
                service.RefreshSigningByIdAsync(It.IsAny<Guid>(), It.IsAny<Guid>(), TestToken))
                    .ThrowsAsync(failure);

            // when
            ActionResult<Signing> actualResult =
                await this.signingsController.PutSigningStatusAsync(Guid.NewGuid(), TestToken);

            // then
            actualResult.Result.Should().BeAssignableTo<ObjectResult>()
                .Which.StatusCode.Should().Be(expectedStatusCode);
        }

        [Theory]
        [MemberData(nameof(Failures))]
        public async Task ShouldReturnErrorOnGetSignedDocumentAsync(Xeption failure, int expectedStatusCode)
        {
            // given
            this.signingOrchestrationServiceMock.Setup(service =>
                service.RetrieveSignedDocumentAsync(It.IsAny<Guid>(), It.IsAny<Guid>(), TestToken))
                    .ThrowsAsync(failure);

            // when
            ActionResult actualResult =
                await this.signingsController.GetSignedDocumentAsync(Guid.NewGuid(), TestToken);

            // then
            actualResult.Should().BeAssignableTo<ObjectResult>()
                .Which.StatusCode.Should().Be(expectedStatusCode);
        }

        private static void AssertResult(ActionResult actualResult, int expectedStatusCode, object expectedValue)
        {
            ObjectResult objectResult = actualResult.Should().BeAssignableTo<ObjectResult>().Subject;
            objectResult.StatusCode.Should().Be(expectedStatusCode);
            objectResult.Value.Should().BeSameAs(expectedValue);
        }
    }
}
