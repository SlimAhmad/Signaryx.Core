// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Abstractions.SigningProviders;
using Signaryx.AspNetCore.Models.Services.Foundations.SigningSessions.Exceptions;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;
using Xeptions;

namespace Signaryx.AspNetCore.Tests.Unit.Services.Foundations.SigningSessions
{
    public partial class SigningSessionServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionIfInputIsNullAndLogItAsync()
        {
            // given . when . then
            await AssertValidationExceptionAsync(
                () => this.signingSessionService.SignDocumentAsync(
                    signingAction: null, Guid.NewGuid().ToByteArray(), TestToken).AsTask(),
                new NullSigningSessionException(message: "Signing action is null."));

            await AssertValidationExceptionAsync(
                () => this.signingSessionService.DeclineDocumentAsync(signingAction: null, TestToken).AsTask(),
                new NullSigningSessionException(message: "Signing action is null."));

            await AssertValidationExceptionAsync(
                () => this.signingSessionService.ProcessSigningWebhookAsync(
                    Guid.NewGuid(), signingWebhook: null, TestToken).AsTask(),
                new NullSigningSessionException(message: "Signing webhook is null."));

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionIfInputIsInvalidAndLogItAsync()
        {
            // given . when . then
            await AssertValidationExceptionAsync(
                () => this.signingSessionService.RetrieveSigningSessionByIdAsync(
                    Guid.Empty, Guid.Empty, TestToken).AsTask(),
                CreateInvalidException(("tenantId", "Id is required"), ("signingSessionId", "Id is required")));

            await AssertValidationExceptionAsync(
                () => this.signingSessionService.RetrieveParticipantsAsync(Guid.Empty, Guid.Empty, TestToken).AsTask(),
                CreateInvalidException(("tenantId", "Id is required"), ("signingSessionId", "Id is required")));

            await AssertValidationExceptionAsync(
                () => this.signingSessionService.RetrieveSignatureFieldsAsync(
                    Guid.Empty, Guid.Empty, TestToken).AsTask(),
                CreateInvalidException(("tenantId", "Id is required"), ("signingSessionId", "Id is required")));

            await AssertValidationExceptionAsync(
                () => this.signingSessionService.RetrieveSigningPageAsync(
                    Guid.Empty, Guid.Empty, Guid.Empty, TestToken).AsTask(),
                CreateInvalidException(
                    ("tenantId", "Id is required"),
                    ("signingSessionId", "Id is required"),
                    ("participantId", "Id is required")));

            await AssertValidationExceptionAsync(
                () => this.signingSessionService.ProcessSigningWebhookAsync(
                    Guid.Empty, new SigningWebhook(), TestToken).AsTask(),
                CreateInvalidException(("tenantId", "Id is required")));

            VerifyNoOtherCalls();
        }

        private async Task AssertValidationExceptionAsync(Func<Task> action, Xeption expectedInnerException)
        {
            var expectedException =
                new SigningSessionValidationException(
                    message: "Signing session validation error occurred, fix the errors and try again.",
                    innerException: expectedInnerException);

            var actualException = await Assert.ThrowsAsync<SigningSessionValidationException>(action);
            actualException.SameExceptionAs(expectedException).Should().BeTrue();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(actualException),
                    Times.Once);
        }

        private static InvalidSigningSessionException CreateInvalidException(params (string Key, string Value)[] errors)
        {
            var invalidException = new InvalidSigningSessionException(
                message: "Signing session request is invalid, fix the errors and try again.");

            foreach ((string key, string value) in errors)
            {
                invalidException.UpsertDataList(key, value);
            }

            return invalidException;
        }
    }
}
