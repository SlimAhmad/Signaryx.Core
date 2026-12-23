// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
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
        public async Task ShouldThrowValidationExceptionOnReadWebhookIfSigningWebhookIsNullAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someTenantId = Guid.NewGuid();
            SigningWebhook nullSigningWebhook = null;

            var nullSigningRequestException =
                new NullSigningRequestException(
                    message: "Signing webhook is null.");

            var expectedException =
                new SigningRequestValidationException(
                    message: "Signing request validation error occurred, fix the errors and try again.",
                    innerException: nullSigningRequestException);

            // when
            ValueTask<Guid?> readSigningWebhookTask =
                this.signingRequestService.ReadSigningWebhookAsync(
                    someTenantId, nullSigningWebhook, randomCancellationToken);

            SigningRequestValidationException actualException =
                await Assert.ThrowsAsync<SigningRequestValidationException>(
                    readSigningWebhookTask.AsTask);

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
        public async Task ShouldThrowValidationExceptionOnReadWebhookIfSigningWebhookIsInvalidAndLogItAsync(
            string invalidText)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid invalidTenantId = Guid.Empty;
            var invalidSigningWebhook = new SigningWebhook();
            invalidSigningWebhook.Body = invalidText;

            var invalidSigningRequestException =
                new InvalidSigningRequestException(
                    message: "Signing request is invalid, fix the errors and try again.");

            invalidSigningRequestException.AddData(
                key: nameof(SigningRequest.TenantId),
                values: "Required");

            invalidSigningRequestException.AddData(
                key: nameof(SigningWebhook.Body),
                values: "Required");

            invalidSigningRequestException.AddData(
                key: nameof(SigningWebhook.Headers),
                values: "Required");

            var expectedException =
                new SigningRequestValidationException(
                    message: "Signing request validation error occurred, fix the errors and try again.",
                    innerException: invalidSigningRequestException);

            // when
            ValueTask<Guid?> readSigningWebhookTask =
                this.signingRequestService.ReadSigningWebhookAsync(
                    invalidTenantId, invalidSigningWebhook, randomCancellationToken);

            SigningRequestValidationException actualException =
                await Assert.ThrowsAsync<SigningRequestValidationException>(
                    readSigningWebhookTask.AsTask);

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
