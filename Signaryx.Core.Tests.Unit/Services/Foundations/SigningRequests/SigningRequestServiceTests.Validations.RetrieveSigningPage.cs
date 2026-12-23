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
        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public async Task ShouldThrowValidationExceptionOnRetrieveSigningPageIfReferenceIsInvalidAndLogItAsync(
            string invalidText)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid invalidTenantId = Guid.Empty;
            string invalidReference = invalidText;
            Guid invalidParticipantId = Guid.Empty;

            var invalidSigningRequestException =
                new InvalidSigningRequestException(
                    message: "Signing request is invalid, fix the errors and try again.");

            invalidSigningRequestException.AddData(
                key: nameof(SigningRequest.TenantId),
                values: "Required");

            invalidSigningRequestException.AddData(
                key: "reference",
                values: "Required");

            invalidSigningRequestException.AddData(
                key: "participantId",
                values: "Required");

            var expectedException =
                new SigningRequestValidationException(
                    message: "Signing request validation error occurred, fix the errors and try again.",
                    innerException: invalidSigningRequestException);

            // when
            ValueTask<Uri> retrieveSigningPageTask =
                this.signingRequestService.RetrieveSigningPageAsync(
                    invalidTenantId, invalidReference, invalidParticipantId, randomCancellationToken);

            SigningRequestValidationException actualException =
                await Assert.ThrowsAsync<SigningRequestValidationException>(
                    retrieveSigningPageTask.AsTask);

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
