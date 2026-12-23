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
using Signaryx.Core.Models.Services.Foundations.ProviderRequests;
using Signaryx.Core.Models.Services.Orchestrations.ProviderRequests.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Orchestrations.ProviderRequests
{
    public partial class ProviderRequestOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveReportIfSigningRequestIsNotSentAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            ProviderRequest retrievedProviderRequest = CreateProviderRequest(GetRandomDateTimeOffset());
            string providerName = retrievedProviderRequest.ProviderName;
            Guid someSigningSessionId = retrievedProviderRequest.Id;

            var invalidProviderRequestOrchestrationException =
                new InvalidProviderRequestOrchestrationException(
                    message: "Provider request is invalid, fix the errors and try again.");

            invalidProviderRequestOrchestrationException.AddData(
                key: nameof(ProviderRequest.Reference),
                values: "Sending did not finish, send the request again");

            var expectedException =
                new ProviderRequestOrchestrationValidationException(
                    message: "Provider request orchestration validation error occurred, fix the errors and try again.",
                    innerException: invalidProviderRequestOrchestrationException);

            this.providerRequestServiceMock.Setup(service =>
                service.RetrieveProviderRequestByIdAsync(someSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedProviderRequest);

            this.signingRequestServiceMock.Setup(service =>
                service.RetrieveProviderNameAsync(randomCancellationToken))
                    .ReturnsAsync(providerName);

            // when
            ValueTask<SigningReport> retrieveSigningReportTask =
                this.providerRequestOrchestrationService.RetrieveSigningReportAsync(
                    someSigningSessionId, randomCancellationToken);

            ProviderRequestOrchestrationValidationException actualException =
                await Assert.ThrowsAsync<ProviderRequestOrchestrationValidationException>(
                    retrieveSigningReportTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.providerRequestServiceMock.Verify(service =>
                service.RetrieveProviderRequestByIdAsync(someSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.signingRequestServiceMock.Verify(service =>
                service.RetrieveProviderNameAsync(randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
