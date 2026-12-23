// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using Signaryx.Abstractions.SigningProviders;
using Signaryx.Core.Models.Services.Foundations.ProviderRequests;
using Signaryx.Core.Models.Services.Foundations.ProviderRequests.Exceptions;
using Signaryx.Core.Models.Services.Orchestrations.ProviderRequests.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Orchestrations.ProviderRequests
{
    public partial class ProviderRequestOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnSendIfSigningRequestIsNullAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            string someProviderName = GetRandomString();
            var someContent = new MemoryStream();
            SigningRequest nullSigningRequest = null;

            var nullProviderRequestOrchestrationException =
                new NullProviderRequestOrchestrationException(
                    message: "Signing request is null.");

            var expectedException =
                new ProviderRequestOrchestrationValidationException(
                    message: "Provider request orchestration validation error occurred, fix the errors and try again.",
                    innerException: nullProviderRequestOrchestrationException);

            // when
            ValueTask<ProviderRequest> sendSigningRequestTask =
                this.providerRequestOrchestrationService.SendSigningRequestAsync(
                    someProviderName, nullSigningRequest, someContent, randomCancellationToken);

            ProviderRequestOrchestrationValidationException actualException =
                await Assert.ThrowsAsync<ProviderRequestOrchestrationValidationException>(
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
        public async Task ShouldThrowValidationExceptionOnSendIfProviderIsDifferentAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            string someProviderName = GetRandomString();
            var someContent = new MemoryStream();
            string otherProviderName = GetRandomString();
            var someSigningRequest = new SigningRequest();

            var invalidProviderRequestOrchestrationException =
                new InvalidProviderRequestOrchestrationException(
                    message: "Provider request is invalid, fix the errors and try again.");

            invalidProviderRequestOrchestrationException.AddData(
                key: nameof(ProviderRequest.ProviderName),
                values: $"Provider {someProviderName} is not set up");

            var expectedException =
                new ProviderRequestOrchestrationValidationException(
                    message: "Provider request orchestration validation error occurred, fix the errors and try again.",
                    innerException: invalidProviderRequestOrchestrationException);

            this.signingRequestServiceMock.Setup(service =>
                service.RetrieveProviderNameAsync(randomCancellationToken))
                    .ReturnsAsync(otherProviderName);

            // when
            ValueTask<ProviderRequest> sendSigningRequestTask =
                this.providerRequestOrchestrationService.SendSigningRequestAsync(
                    someProviderName, someSigningRequest, someContent, randomCancellationToken);

            ProviderRequestOrchestrationValidationException actualException =
                await Assert.ThrowsAsync<ProviderRequestOrchestrationValidationException>(
                    sendSigningRequestTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingRequestServiceMock.Verify(service =>
                service.RetrieveProviderNameAsync(randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnSendIfSigningRequestIsBeingSentAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            ProviderRequest newProviderRequest = CreateProviderRequest(randomDateTimeOffset);
            string someProviderName = newProviderRequest.ProviderName;
            SigningRequest someSigningRequest = CreateSigningRequest(newProviderRequest);
            var someContent = new MemoryStream();
            ProviderRequest existingProviderRequest = newProviderRequest.DeepClone();
            existingProviderRequest.UpdatedDate = randomDateTimeOffset.AddSeconds(-119);

            var alreadyExistsProviderRequestException =
                new AlreadyExistsProviderRequestException(
                    message: GetRandomString(),
                    innerException: new Exception(),
                    data: null);

            var providerRequestDependencyValidationException =
                new ProviderRequestDependencyValidationException(
                    message: GetRandomString(),
                    innerException: alreadyExistsProviderRequestException);

            var invalidProviderRequestOrchestrationException =
                new InvalidProviderRequestOrchestrationException(
                    message: "Provider request is invalid, fix the errors and try again.");

            invalidProviderRequestOrchestrationException.AddData(
                key: nameof(ProviderRequest.Reference),
                values: "Is being sent, try again in 2 minutes");

            var sequence = new MockSequence();

            var expectedException =
                new ProviderRequestOrchestrationValidationException(
                    message: "Provider request orchestration validation error occurred, fix the errors and try again.",
                    innerException: invalidProviderRequestOrchestrationException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.signingRequestServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveProviderNameAsync(randomCancellationToken))
                    .ReturnsAsync(someProviderName);

            this.providerRequestServiceMock.InSequence(sequence).Setup(service =>
                service.AddProviderRequestAsync(
                    It.Is(SameProviderRequestAs(newProviderRequest)), randomCancellationToken))
                    .ThrowsAsync(providerRequestDependencyValidationException);

            this.providerRequestServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveProviderRequestByIdAsync(newProviderRequest.Id, randomCancellationToken))
                    .ReturnsAsync(existingProviderRequest);

            // when
            ValueTask<ProviderRequest> sendSigningRequestTask =
                this.providerRequestOrchestrationService.SendSigningRequestAsync(
                    someProviderName, someSigningRequest, someContent, randomCancellationToken);

            ProviderRequestOrchestrationValidationException actualException =
                await Assert.ThrowsAsync<ProviderRequestOrchestrationValidationException>(
                    sendSigningRequestTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingRequestServiceMock.Verify(service =>
                service.RetrieveProviderNameAsync(randomCancellationToken),
                    Times.Once);

            this.providerRequestServiceMock.Verify(service =>
                service.AddProviderRequestAsync(
                    It.Is(SameProviderRequestAs(newProviderRequest)), randomCancellationToken),
                    Times.Once);

            this.providerRequestServiceMock.Verify(service =>
                service.RetrieveProviderRequestByIdAsync(newProviderRequest.Id, randomCancellationToken),
                    Times.Once);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.AtLeastOnce);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
