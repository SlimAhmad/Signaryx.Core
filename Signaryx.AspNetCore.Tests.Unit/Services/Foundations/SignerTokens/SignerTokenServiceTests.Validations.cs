// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.AspNetCore.Models.Services.Foundations.SignerTokens;
using Signaryx.AspNetCore.Models.Services.Foundations.SignerTokens.Exceptions;
using Xeptions;

namespace Signaryx.AspNetCore.Tests.Unit.Services.Foundations.SignerTokens
{
    public partial class SignerTokenServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnAddIfSignerIsNullAndLogItAsync()
        {
            // given . when . then
            await AssertValidationExceptionAsync(
                () => this.signerTokenService.AddSignerTokenAsync(
                    signer: null, DateTimeOffset.UtcNow, TestToken).AsTask(),
                new NullSignerTokenException(message: "Signer is null."));

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnAddIfSignerIsInvalidAndLogItAsync()
        {
            // given . when . then
            await AssertValidationExceptionAsync(
                () => this.signerTokenService.AddSignerTokenAsync(
                    new Signer(), expirationDate: default, TestToken).AsTask(),
                CreateInvalidException(
                    (nameof(Signer.TenantId), "Id is required"),
                    (nameof(Signer.SigningSessionId), "Id is required"),
                    (nameof(Signer.ParticipantId), "Id is required"),
                    ("expirationDate", "Date is required")));

            VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfTokenIsInvalidAndLogItAsync(string invalidToken)
        {
            // given . when . then
            await AssertValidationExceptionAsync(
                () => this.signerTokenService.RetrieveSignerByTokenAsync(invalidToken, TestToken).AsTask(),
                CreateInvalidException(("signerToken", "Text is required")));

            VerifyNoOtherCalls();
        }

        private async Task AssertValidationExceptionAsync(Func<Task> action, Xeption expectedInnerException)
        {
            var expectedException =
                new SignerTokenValidationException(
                    message: "Signer token validation error occurred, fix the errors and try again.",
                    innerException: expectedInnerException);

            var actualException = await Assert.ThrowsAsync<SignerTokenValidationException>(action);
            actualException.SameExceptionAs(expectedException).Should().BeTrue();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(actualException),
                    Times.Once);
        }

        private static InvalidSignerTokenException CreateInvalidException(params (string Key, string Value)[] errors)
        {
            var invalidException = new InvalidSignerTokenException(
                message: "Signer token is invalid, fix the errors and try again.");

            foreach ((string key, string value) in errors)
            {
                invalidException.UpsertDataList(key, value);
            }

            return invalidException;
        }
    }
}
