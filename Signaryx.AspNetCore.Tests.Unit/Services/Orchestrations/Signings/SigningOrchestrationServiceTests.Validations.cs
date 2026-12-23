// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Abstractions.SigningProviders;
using Signaryx.AspNetCore.Models.Services.Orchestrations.Signings;
using Signaryx.AspNetCore.Models.Services.Orchestrations.Signings.Exceptions;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;
using Xeptions;

namespace Signaryx.AspNetCore.Tests.Unit.Services.Orchestrations.Signings
{
    public partial class SigningOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionIfSigningActionIsNullAndLogItAsync()
        {
            // given . when . then
            await AssertValidationExceptionAsync(
                () => this.signingOrchestrationService.RetrieveSigningAsync(signingAction: null, TestToken).AsTask(),
                new NullSigningOrchestrationException(message: "Signing action is null."));

            await AssertValidationExceptionAsync(
                () => this.signingOrchestrationService.RetrieveSigningDocumentAsync(
                    signingAction: null, TestToken).AsTask(),
                new NullSigningOrchestrationException(message: "Signing action is null."));

            await AssertValidationExceptionAsync(
                () => this.signingOrchestrationService.RetrieveSigningPageAsync(
                    signingAction: null, TestToken).AsTask(),
                new NullSigningOrchestrationException(message: "Signing action is null."));

            await AssertValidationExceptionAsync(
                () => this.signingOrchestrationService.AddSigningCodeAsync(signingAction: null, TestToken).AsTask(),
                new NullSigningOrchestrationException(message: "Signing action is null."));

            await AssertValidationExceptionAsync(
                () => this.signingOrchestrationService.ConfirmSigningCodeAsync(
                    signingAction: null, "123456", TestToken).AsTask(),
                new NullSigningOrchestrationException(message: "Signing action is null."));

            await AssertValidationExceptionAsync(
                () => this.signingOrchestrationService.SignDocumentAsync(signingAction: null, [], TestToken).AsTask(),
                new NullSigningOrchestrationException(message: "Signing action is null."));

            await AssertValidationExceptionAsync(
                () => this.signingOrchestrationService.DeclineDocumentAsync(signingAction: null, TestToken).AsTask(),
                new NullSigningOrchestrationException(message: "Signing action is null."));
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionIfSignerIsNotInTheSessionAndLogItAsync()
        {
            // given
            SigningSession signingSession = CreateSigningSession();
            Participant stranger = CreateParticipant(signingOrder: 1);
            SetupSigning(signingSession, [CreateParticipant(signingOrder: 1)], CreateDocument(signingSession));

            // when . then
            await AssertValidationExceptionAsync(
                () => this.signingOrchestrationService.RetrieveSigningAsync(
                    CreateSigningAction(signingSession, stranger), TestToken).AsTask(),
                new NotFoundSigningOrchestrationException(
                    message: "Couldn't find this participant in the signing session."));
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionIfDocumentBelongsToAnotherTenantAndLogItAsync()
        {
            // given
            SigningSession signingSession = CreateSigningSession();
            Participant signer = CreateParticipant(signingOrder: 1);
            Document foreignDocument = CreateDocument(signingSession);
            foreignDocument.TenantId = Guid.NewGuid();
            SigningAction signingAction = CreateSigningAction(signingSession, signer);
            SetupSigning(signingSession, [signer], foreignDocument);

            var expectedInnerException = new NotFoundSigningOrchestrationException(
                message: "Couldn't find the document of the signing session.");

            // when . then
            await AssertValidationExceptionAsync(
                () => this.signingOrchestrationService.RetrieveSigningAsync(signingAction, TestToken).AsTask(),
                expectedInnerException);

            await AssertValidationExceptionAsync(
                () => this.signingOrchestrationService.RetrieveSigningDocumentAsync(signingAction, TestToken).AsTask(),
                expectedInnerException);

            this.documentServiceMock.Verify(service =>
                service.RetrieveDocumentContentAsync(It.IsAny<Document>(), TestToken),
                    Times.Never);
        }

        [Theory]
        [InlineData(SigningSessionStatus.Created)]
        [InlineData(SigningSessionStatus.Declined)]
        [InlineData(SigningSessionStatus.Expired)]
        [InlineData(SigningSessionStatus.Cancelled)]
        public async Task ShouldThrowValidationExceptionOnRetrieveDocumentIfSessionIsClosedAndLogItAsync(
            SigningSessionStatus closedStatus)
        {
            // given
            SigningSession signingSession = CreateSigningSession(closedStatus);
            Participant signer = CreateParticipant(signingOrder: 1);
            SetupSigning(signingSession, [signer], CreateDocument(signingSession));

            // when . then
            await AssertValidationExceptionAsync(
                () => this.signingOrchestrationService.RetrieveSigningDocumentAsync(
                    CreateSigningAction(signingSession, signer), TestToken).AsTask(),
                new InvalidSigningOrchestrationException(
                    message: "The document can only be read while people sign it, or after everyone signed."));
        }

        private async Task AssertValidationExceptionAsync(Func<Task> action, Xeption expectedInnerException)
        {
            var expectedException =
                new SigningOrchestrationValidationException(
                    message: "Signing orchestration validation error occurred, fix the errors and try again.",
                    innerException: expectedInnerException);

            var actualException = await Assert.ThrowsAsync<SigningOrchestrationValidationException>(action);
            actualException.SameExceptionAs(expectedException).Should().BeTrue();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(actualException),
                    Times.Once);
        }
    }
}
