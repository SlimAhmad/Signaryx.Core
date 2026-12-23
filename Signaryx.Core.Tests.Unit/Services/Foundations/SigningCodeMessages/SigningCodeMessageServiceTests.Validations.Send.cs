// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Abstractions.SigningCodes;
using Signaryx.Core.Models.Services.Foundations.SigningCodeMessages.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.SigningCodeMessages
{
    public partial class SigningCodeMessageServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnSendIfMessageIsNullAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningCodeMessage nullMessage = null;

            var nullSigningCodeMessageException =
                new NullSigningCodeMessageException(
                    message: "Signing code message is null.");

            var expectedException =
                new SigningCodeMessageValidationException(
                    message: "Signing code message validation error occurred, fix the errors and try again.",
                    innerException: nullSigningCodeMessageException);

            // when
            ValueTask<SigningCodeMessage> sendSigningCodeMessageTask =
                this.signingCodeMessageService.SendSigningCodeMessageAsync(
                    nullMessage, randomCancellationToken);

            SigningCodeMessageValidationException actualException =
                await Assert.ThrowsAsync<SigningCodeMessageValidationException>(
                    sendSigningCodeMessageTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public async Task ShouldThrowValidationExceptionOnSendIfMessageIsInvalidAndLogItAsync(string invalidText)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            var invalidMessage = new SigningCodeMessage
            {
                Name = invalidText,
                Email = invalidText,
                Code = invalidText
            };

            var invalidSigningCodeMessageException =
                new InvalidSigningCodeMessageException(
                    message: "Signing code message is invalid, fix the errors and try again.");

            invalidSigningCodeMessageException.AddData(
                key: nameof(SigningCodeMessage.TenantId),
                values: "Required");

            invalidSigningCodeMessageException.AddData(
                key: nameof(SigningCodeMessage.SigningSessionId),
                values: "Required");

            invalidSigningCodeMessageException.AddData(
                key: nameof(SigningCodeMessage.ParticipantId),
                values: "Required");

            invalidSigningCodeMessageException.AddData(
                key: nameof(SigningCodeMessage.Name),
                values: "Required");

            invalidSigningCodeMessageException.AddData(
                key: nameof(SigningCodeMessage.Email),
                values: "Required");

            invalidSigningCodeMessageException.AddData(
                key: nameof(SigningCodeMessage.Code),
                values: "Required");

            invalidSigningCodeMessageException.AddData(
                key: nameof(SigningCodeMessage.ExpirationDate),
                values: "Required");

            var expectedException =
                new SigningCodeMessageValidationException(
                    message: "Signing code message validation error occurred, fix the errors and try again.",
                    innerException: invalidSigningCodeMessageException);

            // when
            ValueTask<SigningCodeMessage> sendSigningCodeMessageTask =
                this.signingCodeMessageService.SendSigningCodeMessageAsync(
                    invalidMessage, randomCancellationToken);

            SigningCodeMessageValidationException actualException =
                await Assert.ThrowsAsync<SigningCodeMessageValidationException>(
                    sendSigningCodeMessageTask.AsTask);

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
