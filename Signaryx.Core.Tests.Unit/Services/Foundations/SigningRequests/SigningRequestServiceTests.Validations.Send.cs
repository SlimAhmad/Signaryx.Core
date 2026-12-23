// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.IO;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Abstractions.SigningProviders;
using Signaryx.Core.Models.Services.Foundations.SigningRequests.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.SigningRequests
{
    public partial class SigningRequestServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnSendIfSigningRequestIsNullAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningRequest nullSigningRequest = null;

            var nullSigningRequestException =
                new NullSigningRequestException(
                    message: "Signing request is null.");
            var someContent = new MemoryStream();

            var expectedException =
                new SigningRequestValidationException(
                    message: "Signing request validation error occurred, fix the errors and try again.",
                    innerException: nullSigningRequestException);

            // when
            ValueTask<string> sendSigningRequestTask =
                this.signingRequestService.SendSigningRequestAsync(
                    nullSigningRequest, someContent, randomCancellationToken);

            SigningRequestValidationException actualException =
                await Assert.ThrowsAsync<SigningRequestValidationException>(
                    sendSigningRequestTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnSendIfContentIsNullAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningRequest someSigningRequest = CreateRandomSigningRequest();
            Stream nullContent = null;

            var nullSigningRequestException =
                new NullSigningRequestException(
                    message: "Content is null.");

            var expectedException =
                new SigningRequestValidationException(
                    message: "Signing request validation error occurred, fix the errors and try again.",
                    innerException: nullSigningRequestException);

            // when
            ValueTask<string> sendSigningRequestTask =
                this.signingRequestService.SendSigningRequestAsync(
                    someSigningRequest, nullContent, randomCancellationToken);

            SigningRequestValidationException actualException =
                await Assert.ThrowsAsync<SigningRequestValidationException>(
                    sendSigningRequestTask.AsTask);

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
        public async Task ShouldThrowValidationExceptionOnSendIfSigningRequestIsInvalidAndLogItAsync(string invalidText)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            var invalidSigningRequest = new SigningRequest();
            invalidSigningRequest.DocumentName = invalidText;
            var someContent = new MemoryStream();

            var invalidSigningRequestException =
                new InvalidSigningRequestException(
                    message: "Signing request is invalid, fix the errors and try again.");

            invalidSigningRequestException.AddData(
                key: nameof(SigningRequest.TenantId),
                values: "Required");

            invalidSigningRequestException.AddData(
                key: nameof(SigningRequest.SigningSessionId),
                values: "Required");

            invalidSigningRequestException.AddData(
                key: nameof(SigningRequest.DocumentName),
                values: "Required");

            invalidSigningRequestException.AddData(
                key: nameof(SigningRequest.Signers),
                values: "At least one is required");

            var expectedException =
                new SigningRequestValidationException(
                    message: "Signing request validation error occurred, fix the errors and try again.",
                    innerException: invalidSigningRequestException);

            // when
            ValueTask<string> sendSigningRequestTask =
                this.signingRequestService.SendSigningRequestAsync(
                    invalidSigningRequest, someContent, randomCancellationToken);

            SigningRequestValidationException actualException =
                await Assert.ThrowsAsync<SigningRequestValidationException>(
                    sendSigningRequestTask.AsTask);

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
        public async Task ShouldThrowValidationExceptionOnSendIfSignerIsInvalidAndLogItAsync(string invalidText)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningRequest invalidSigningRequest = CreateRandomSigningRequest();

            invalidSigningRequest.Signers.Add(new SigningRequestSigner
            {
                Name = invalidText,
                Email = invalidText,
                Fields = []
            });

            var someContent = new MemoryStream();

            var invalidSigningRequestException =
                new InvalidSigningRequestException(
                    message: "Signing request is invalid, fix the errors and try again.");

            invalidSigningRequestException.AddData(
                key: nameof(SigningRequestSigner.ParticipantId),
                values: "Required");

            invalidSigningRequestException.AddData(
                key: nameof(SigningRequestSigner.Name),
                values: "Required");

            invalidSigningRequestException.AddData(
                key: nameof(SigningRequestSigner.Email),
                values: "Required");

            invalidSigningRequestException.AddData(
                key: nameof(SigningRequestSigner.Fields),
                values: "At least one is required");

            var expectedException =
                new SigningRequestValidationException(
                    message: "Signing request validation error occurred, fix the errors and try again.",
                    innerException: invalidSigningRequestException);

            // when
            ValueTask<string> sendSigningRequestTask =
                this.signingRequestService.SendSigningRequestAsync(
                    invalidSigningRequest, someContent, randomCancellationToken);

            SigningRequestValidationException actualException =
                await Assert.ThrowsAsync<SigningRequestValidationException>(
                    sendSigningRequestTask.AsTask);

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
