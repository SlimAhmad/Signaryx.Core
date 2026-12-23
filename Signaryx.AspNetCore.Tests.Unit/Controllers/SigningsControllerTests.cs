// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.IO;
using System.Net;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Signaryx.AspNetCore.Authentications;
using Signaryx.AspNetCore.Controllers;
using Signaryx.AspNetCore.Models.Controllers.Signings;
using Signaryx.AspNetCore.Models.Services.Orchestrations.Signings;
using Signaryx.AspNetCore.Models.Services.Orchestrations.Signings.Exceptions;
using Signaryx.AspNetCore.Services.Orchestrations.Signings;
using Signaryx.Core.Models.Services.Foundations.Documents.Exceptions;
using Signaryx.Core.Models.Services.Foundations.SigningSessions.Exceptions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;
using Signaryx.Core.Models.Services.Processings.Participants.Exceptions;
using Xeptions;

namespace Signaryx.AspNetCore.Tests.Unit.Controllers
{
    public class SigningsControllerTests
    {
        private readonly Mock<ISigningOrchestrationService> signingOrchestrationServiceMock = new();
        private readonly SigningsController signingsController;
        private readonly Guid tenantId = Guid.NewGuid();
        private readonly Guid signingSessionId = Guid.NewGuid();
        private readonly Guid participantId = Guid.NewGuid();

        public SigningsControllerTests()
        {
            var identity = new ClaimsIdentity(
            [
                new Claim(ClaimsPrincipalExtensions.TenantIdClaim, this.tenantId.ToString()),
                new Claim(ClaimsPrincipalExtensions.SigningSessionIdClaim, this.signingSessionId.ToString()),
                new Claim(ClaimsPrincipalExtensions.ParticipantIdClaim, this.participantId.ToString())
            ]);

            var httpContext = new DefaultHttpContext { User = new ClaimsPrincipal(identity) };
            httpContext.Connection.RemoteIpAddress = IPAddress.Parse("203.0.113.7");
            httpContext.Request.Headers.UserAgent = new string('a', count: 600);

            this.signingsController = new SigningsController(this.signingOrchestrationServiceMock.Object);
            this.signingsController.ControllerContext = new ControllerContext { HttpContext = httpContext };
        }

        private static CancellationToken TestToken =>
            TestContext.Current.CancellationToken;

        public static TheoryData<Xeption, int> Failures()
        {
            var someException = new Xeption("Some error.");

            return new TheoryData<Xeption, int>
            {
                { new SigningOrchestrationValidationException("Invalid.", someException), 400 },
                { new SigningOrchestrationDependencyValidationException("Invalid.", someException), 400 },
                {
                    new SigningOrchestrationValidationException(
                        "Invalid.", new NotFoundSigningOrchestrationException("Not found.")), 404
                },
                {
                    new SigningOrchestrationDependencyValidationException(
                        "Invalid.", new NotFoundSigningSessionException("Not found.")), 404
                },
                {
                    new SigningOrchestrationDependencyValidationException(
                        "Invalid.", new NotFoundDocumentException("Not found.")), 404
                },
                {
                    new SigningOrchestrationDependencyValidationException(
                        "Invalid.", new NotFoundParticipantProcessingException("Not found.")), 404
                },
                {
                    new SigningOrchestrationDependencyValidationException(
                        "Invalid.",
                        new LockedSigningSessionException("Locked.", someException, someException.Data)), 423
                },
                {
                    new SigningOrchestrationDependencyValidationException(
                        "Invalid.",
                        new AlreadyExistsDocumentException("Exists.", someException, someException.Data)), 409
                },
                { new SigningOrchestrationDependencyException("Failed.", someException), 500 },
                { new SigningOrchestrationServiceException("Failed.", someException), 500 }
            };
        }

        [Fact]
        public async Task ShouldReturnOkOnGetAsync()
        {
            // given
            var signing = new Signing();

            this.signingOrchestrationServiceMock.Setup(service =>
                service.RetrieveSigningAsync(It.Is<SigningAction>(action => IsFromSigner(action, null)), TestToken))
                    .ReturnsAsync(signing);

            // when
            ActionResult<Signing> actualResult =
                await this.signingsController.GetSigningAsync(TestToken);

            // then
            AssertResult(actualResult.Result, expectedStatusCode: 200, expectedValue: signing);
        }

        [Fact]
        public async Task ShouldReturnFileOnGetDocumentAsync()
        {
            // given
            var signingDocument = new SigningDocument
            {
                Name = "Offer letter.pdf",
                ContentType = "application/pdf",
                Content = new MemoryStream()
            };

            this.signingOrchestrationServiceMock.Setup(service =>
                service.RetrieveSigningDocumentAsync(
                    It.Is<SigningAction>(action => IsFromSigner(action, null)), TestToken))
                        .ReturnsAsync(signingDocument);

            // when
            ActionResult actualResult =
                await this.signingsController.GetSigningDocumentAsync(TestToken);

            // then
            FileStreamResult fileResult = actualResult.Should().BeOfType<FileStreamResult>().Subject;
            fileResult.FileStream.Should().BeSameAs(signingDocument.Content);
            fileResult.ContentType.Should().Be(signingDocument.ContentType);
            fileResult.FileDownloadName.Should().Be(signingDocument.Name);
        }

        [Fact]
        public async Task ShouldReturnOkOnGetPageAsync()
        {
            // given
            var address = new Uri("https://example.com/s/some-page");

            this.signingOrchestrationServiceMock.Setup(service =>
                service.RetrieveSigningPageAsync(
                    It.Is<SigningAction>(action => IsFromSigner(action, null)), TestToken))
                        .ReturnsAsync(address);

            // when
            ActionResult<SigningPage> actualResult =
                await this.signingsController.GetSigningPageAsync(TestToken);

            // then
            ObjectResult objectResult = actualResult.Result.Should().BeAssignableTo<ObjectResult>().Subject;
            objectResult.StatusCode.Should().Be(200);

            objectResult.Value.Should().BeOfType<SigningPage>()
                .Which.Address.Should().BeSameAs(address);
        }

        [Fact]
        public async Task ShouldReturnCreatedOnPostCodeAsync()
        {
            // given
            DateTimeOffset expirationDate = DateTimeOffset.UtcNow;

            this.signingOrchestrationServiceMock.Setup(service =>
                service.AddSigningCodeAsync(It.Is<SigningAction>(action => IsFromSigner(action, null)), TestToken))
                    .ReturnsAsync(expirationDate);

            // when
            ActionResult<SigningCodeDelivery> actualResult =
                await this.signingsController.PostSigningCodeAsync(TestToken);

            // then
            ObjectResult objectResult = actualResult.Result.Should().BeAssignableTo<ObjectResult>().Subject;
            objectResult.StatusCode.Should().Be(201);

            objectResult.Value.Should().BeOfType<SigningCodeDelivery>()
                .Which.ExpirationDate.Should().Be(expirationDate);
        }

        [Fact]
        public async Task ShouldReturnCreatedOnPostConfirmationAsync()
        {
            // given
            var signing = new Signing();

            this.signingOrchestrationServiceMock.Setup(service =>
                service.ConfirmSigningCodeAsync(
                    It.Is<SigningAction>(action => IsFromSigner(action, null)), "123456", TestToken))
                        .ReturnsAsync(signing);

            // when
            ActionResult<Signing> actualResult =
                await this.signingsController.PostConfirmationAsync(
                    new SigningCodeForm { Code = "123456" }, TestToken);

            // then
            AssertResult(actualResult.Result, expectedStatusCode: 201, expectedValue: signing);
        }

        [Fact]
        public async Task ShouldReturnCreatedOnPostSignatureAsync()
        {
            // given
            var signing = new Signing();
            byte[] image = Guid.NewGuid().ToByteArray();

            this.signingOrchestrationServiceMock.Setup(service =>
                service.SignDocumentAsync(
                    It.Is<SigningAction>(action => IsFromSigner(action, null)), image, TestToken))
                        .ReturnsAsync(signing);

            // when
            ActionResult<Signing> actualResult =
                await this.signingsController.PostSignatureAsync(new SignatureForm { Image = image }, TestToken);

            // then
            AssertResult(actualResult.Result, expectedStatusCode: 201, expectedValue: signing);
        }

        [Fact]
        public async Task ShouldReturnCreatedOnPostDeclineAsync()
        {
            // given
            var signing = new Signing();

            this.signingOrchestrationServiceMock.Setup(service =>
                service.DeclineDocumentAsync(
                    It.Is<SigningAction>(action => IsFromSigner(action, "Wrong salary")), TestToken))
                        .ReturnsAsync(signing);

            // when
            ActionResult<Signing> actualResult =
                await this.signingsController.PostDeclineAsync(
                    new DeclineForm { Reason = "Wrong salary" }, TestToken);

            // then
            AssertResult(actualResult.Result, expectedStatusCode: 201, expectedValue: signing);
        }

        [Theory]
        [MemberData(nameof(Failures), DisableDiscoveryEnumeration = true)]
        public async Task ShouldReturnErrorAsync(Xeption failure, int expectedStatusCode)
        {
            // given
            this.signingOrchestrationServiceMock.SetReturnsDefault(ValueTask.FromException<Signing>(failure));
            this.signingOrchestrationServiceMock.SetReturnsDefault(ValueTask.FromException<DateTimeOffset>(failure));
            this.signingOrchestrationServiceMock.SetReturnsDefault(ValueTask.FromException<SigningDocument>(failure));
            this.signingOrchestrationServiceMock.SetReturnsDefault(ValueTask.FromException<Uri>(failure));

            // when
            ActionResult[] actualResults =
            [
                (await this.signingsController.GetSigningAsync(TestToken)).Result,
                await this.signingsController.GetSigningDocumentAsync(TestToken),
                (await this.signingsController.GetSigningPageAsync(TestToken)).Result,
                (await this.signingsController.PostSigningCodeAsync(TestToken)).Result,
                (await this.signingsController.PostConfirmationAsync(new SigningCodeForm(), TestToken)).Result,
                (await this.signingsController.PostSignatureAsync(new SignatureForm(), TestToken)).Result,
                (await this.signingsController.PostDeclineAsync(new DeclineForm(), TestToken)).Result
            ];

            // then
            actualResults.Should().AllSatisfy(actualResult =>
                actualResult.Should().BeAssignableTo<ObjectResult>()
                    .Which.StatusCode.Should().Be(expectedStatusCode));
        }

        private bool IsFromSigner(SigningAction signingAction, string expectedDetail)
        {
            return signingAction.TenantId == this.tenantId
                && signingAction.SigningSessionId == this.signingSessionId
                && signingAction.ParticipantId == this.participantId
                && signingAction.ActorId == this.participantId.ToString()
                && signingAction.Detail == expectedDetail
                && signingAction.IpAddress == "203.0.113.7"
                && signingAction.UserAgent.Length == 512;
        }

        private static void AssertResult(ActionResult actualResult, int expectedStatusCode, object expectedValue)
        {
            ObjectResult objectResult = actualResult.Should().BeAssignableTo<ObjectResult>().Subject;
            objectResult.StatusCode.Should().Be(expectedStatusCode);
            objectResult.Value.Should().BeSameAs(expectedValue);
        }
    }
}
