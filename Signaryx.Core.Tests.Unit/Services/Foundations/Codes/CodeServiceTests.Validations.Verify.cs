// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Core.Models.Services.Foundations.Codes.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.Codes
{
    public partial class CodeServiceTests
    {
        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public async Task ShouldThrowValidationExceptionOnVerifyIfInputIsInvalidAndLogItAsync(string invalidText)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            string invalidCode = invalidText;
            string invalidHash = invalidText;

            var invalidCodeException =
                new InvalidCodeException(
                    message: "Code is invalid, fix the errors and try again.");

            invalidCodeException.AddData(
                key: "code",
                values: "Required");

            invalidCodeException.AddData(
                key: "hash",
                values: "Required");

            var expectedException =
                new CodeValidationException(
                    message: "Code validation error occurred, fix the errors and try again.",
                    innerException: invalidCodeException);

            // when
            ValueTask<bool> verifyCodeTask =
                this.codeService.VerifyCodeAsync(
                    invalidCode, invalidHash, randomCancellationToken);

            CodeValidationException actualException =
                await Assert.ThrowsAsync<CodeValidationException>(
                    verifyCodeTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
