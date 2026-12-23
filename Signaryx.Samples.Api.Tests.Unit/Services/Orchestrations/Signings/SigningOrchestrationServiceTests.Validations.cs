// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Abstractions.SigningProviders;
using Signaryx.Samples.Api.Models.Services.Orchestrations.Signings;
using Signaryx.Samples.Api.Models.Services.Orchestrations.Signings.Exceptions;
using Xeptions;

namespace Signaryx.Samples.Api.Tests.Unit.Services.Orchestrations.Signings
{
    public partial class SigningOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionIfInputIsNullAndLogItAsync()
        {
            // given . when . then
            await AssertValidationExceptionAsync(
                () => this.signingOrchestrationService.SubmitSigningAsync(null, TestToken).AsTask(),
                new NullSigningOrchestrationException(message: "Signing submission is null."));

            await AssertValidationExceptionAsync(
                () => this.signingOrchestrationService.ProcessSigningWebhookAsync(
                    Guid.NewGuid(), null, TestToken).AsTask(),
                new NullSigningOrchestrationException(message: "Signing webhook is null."));

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnSubmitIfSubmissionIsInvalidAndLogItAsync()
        {
            // given . when . then
            await AssertValidationExceptionAsync(
                () => this.signingOrchestrationService.SubmitSigningAsync(new SigningSubmission(), TestToken).AsTask(),
                CreateInvalidException(
                    (nameof(SigningSubmission.TenantId), "Id is required"),
                    (nameof(SigningSubmission.ActorId), "Text is required"),
                    (nameof(SigningSubmission.DocumentName), "Text is required"),
                    (nameof(SigningSubmission.Content), "File is required"),
                    (nameof(SigningSubmission.Signers), "At least one signer is required")));

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionIfIdIsInvalidAndLogItAsync()
        {
            // given . when . then
            await AssertValidationExceptionAsync(
                () => this.signingOrchestrationService.RetrieveSigningByIdAsync(
                    Guid.Empty, Guid.Empty, TestToken).AsTask(),
                CreateInvalidException(("tenantId", "Id is required"), ("signingId", "Id is required")));

            await AssertValidationExceptionAsync(
                () => this.signingOrchestrationService.RefreshSigningByIdAsync(
                    Guid.Empty, Guid.Empty, TestToken).AsTask(),
                CreateInvalidException(("tenantId", "Id is required"), ("signingId", "Id is required")));

            await AssertValidationExceptionAsync(
                () => this.signingOrchestrationService.RetrieveSignedDocumentAsync(
                    Guid.Empty, Guid.Empty, TestToken).AsTask(),
                CreateInvalidException(("tenantId", "Id is required"), ("signingId", "Id is required")));

            await AssertValidationExceptionAsync(
                () => this.signingOrchestrationService.ProcessSigningWebhookAsync(
                    Guid.Empty, new SigningWebhook(), TestToken).AsTask(),
                CreateInvalidException(("tenantId", "Id is required")));

            VerifyNoOtherCalls();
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

        private static InvalidSigningOrchestrationException CreateInvalidException(
            params (string Key, string Value)[] errors)
        {
            var invalidException = new InvalidSigningOrchestrationException(
                message: "Signing request is invalid, fix the errors and try again.");

            foreach ((string key, string value) in errors)
            {
                invalidException.UpsertDataList(key, value);
            }

            return invalidException;
        }
    }
}
