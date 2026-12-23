// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.AspNetCore.Models.Services.Foundations.SigningCodes.Exceptions;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;
using Xeptions;

namespace Signaryx.AspNetCore.Tests.Unit.Services.Foundations.SigningCodes
{
    public partial class SigningCodeServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionIfInputIsNullAndLogItAsync()
        {
            // given . when . then
            await AssertValidationExceptionAsync(
                () => this.signingCodeService.AddSigningCodeAsync(signingAction: null, TestToken).AsTask(),
                new NullSigningCodeException(message: "Signing action is null."));

            await AssertValidationExceptionAsync(
                () => this.signingCodeService.ConfirmSigningCodeAsync(
                    signingAction: null, Guid.NewGuid().ToString(), TestToken).AsTask(),
                new NullSigningCodeException(message: "Signing action is null."));

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionIfInputIsInvalidAndLogItAsync()
        {
            // given . when . then
            await AssertValidationExceptionAsync(
                () => this.signingCodeService.ConfirmSigningCodeAsync(
                    new SigningAction(), code: " ", TestToken).AsTask(),
                CreateInvalidException(("code", "Text is required")));

            VerifyNoOtherCalls();
        }

        private async Task AssertValidationExceptionAsync(Func<Task> action, Xeption expectedInnerException)
        {
            var expectedException =
                new SigningCodeValidationException(
                    message: "Signing code validation error occurred, fix the errors and try again.",
                    innerException: expectedInnerException);

            var actualException = await Assert.ThrowsAsync<SigningCodeValidationException>(action);
            actualException.SameExceptionAs(expectedException).Should().BeTrue();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(actualException),
                    Times.Once);
        }

        private static InvalidSigningCodeException CreateInvalidException(params (string Key, string Value)[] errors)
        {
            var invalidException = new InvalidSigningCodeException(
                message: "Signing code request is invalid, fix the errors and try again.");

            foreach ((string key, string value) in errors)
            {
                invalidException.UpsertDataList(key, value);
            }

            return invalidException;
        }
    }
}
