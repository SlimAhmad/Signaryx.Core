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
        public async Task ShouldThrowValidationExceptionOnHashIfCodeIsInvalidAndLogItAsync(string invalidCode)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            var invalidCodeException =
                new InvalidCodeException(
                    message: "Code is invalid, fix the errors and try again.");

            invalidCodeException.AddData(
                key: "code",
                values: "Required");

            var expectedException =
                new CodeValidationException(
                    message: "Code validation error occurred, fix the errors and try again.",
                    innerException: invalidCodeException);

            // when
            ValueTask<string> hashCodeTask =
                this.codeService.HashCodeAsync(
                    invalidCode, randomCancellationToken);

            CodeValidationException actualException =
                await Assert.ThrowsAsync<CodeValidationException>(
                    hashCodeTask.AsTask);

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
