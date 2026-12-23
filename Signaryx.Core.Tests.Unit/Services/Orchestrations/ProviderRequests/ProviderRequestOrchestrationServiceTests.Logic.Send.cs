// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using Signaryx.Abstractions.SigningProviders;
using Signaryx.Core.Models.Services.Foundations.ProviderRequests;
using Signaryx.Core.Models.Services.Foundations.ProviderRequests.Exceptions;
using Signaryx.Core.Models.Services.Foundations.SignatureFields;

namespace Signaryx.Core.Tests.Unit.Services.Orchestrations.ProviderRequests
{
    public partial class ProviderRequestOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldSendSigningRequestAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            ProviderRequest newProviderRequest = CreateProviderRequest(randomDateTimeOffset);
            string inputProviderName = newProviderRequest.ProviderName;
            SigningRequest inputSigningRequest = CreateSigningRequest(newProviderRequest);
            var inputContent = new MemoryStream();
            List<SignatureField> retrievedSignatureFields = CreateSignatureFields(inputSigningRequest);
            SigningRequest filledSigningRequest = AddFields(inputSigningRequest);
            string returnedReference = GetRandomString();
            ProviderRequest sentProviderRequest = newProviderRequest.DeepClone();
            sentProviderRequest.Reference = returnedReference;
            ProviderRequest expectedProviderRequest = sentProviderRequest.DeepClone();

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            var sequence = new MockSequence();

            this.signingRequestServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveProviderNameAsync(randomCancellationToken))
                    .ReturnsAsync(inputProviderName);

            this.providerRequestServiceMock.InSequence(sequence).Setup(service =>
                service.AddProviderRequestAsync(
                    It.Is(SameProviderRequestAs(newProviderRequest)), randomCancellationToken))
                    .ReturnsAsync(newProviderRequest.DeepClone());

            this.signatureFieldServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSignatureFieldsBySigningSessionIdAsync(
                    inputSigningRequest.SigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedSignatureFields);

            this.signingRequestServiceMock.InSequence(sequence).Setup(service =>
                service.SendSigningRequestAsync(
                    It.Is(SameSigningRequestAs(filledSigningRequest)), inputContent, randomCancellationToken))
                    .ReturnsAsync(returnedReference);

            this.providerRequestServiceMock.InSequence(sequence).Setup(service =>
                service.ModifyProviderRequestAsync(
                    It.Is(SameProviderRequestAs(sentProviderRequest)), CancellationToken.None))
                    .ReturnsAsync(sentProviderRequest);

            // when
            ProviderRequest actualProviderRequest =
                await this.providerRequestOrchestrationService.SendSigningRequestAsync(
                    inputProviderName, inputSigningRequest, inputContent, randomCancellationToken);

            // then
            actualProviderRequest.Should().BeEquivalentTo(expectedProviderRequest);

            this.signingRequestServiceMock.Verify(service =>
                service.RetrieveProviderNameAsync(randomCancellationToken),
                    Times.Once);

            this.providerRequestServiceMock.Verify(service =>
                service.AddProviderRequestAsync(
                    It.Is(SameProviderRequestAs(newProviderRequest)), randomCancellationToken),
                    Times.Once);

            this.signatureFieldServiceMock.Verify(service =>
                service.RetrieveSignatureFieldsBySigningSessionIdAsync(
                    inputSigningRequest.SigningSessionId, randomCancellationToken),
                    Times.Once);

            this.signingRequestServiceMock.Verify(service =>
                service.SendSigningRequestAsync(
                    It.Is(SameSigningRequestAs(filledSigningRequest)), inputContent, randomCancellationToken),
                    Times.Once);

            this.providerRequestServiceMock.Verify(service =>
                service.ModifyProviderRequestAsync(
                    It.Is(SameProviderRequestAs(sentProviderRequest)), CancellationToken.None),
                    Times.Once);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Exactly(2));

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldNotSendSigningRequestAgainIfAlreadySentAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            ProviderRequest newProviderRequest = CreateProviderRequest(randomDateTimeOffset);
            string inputProviderName = newProviderRequest.ProviderName;
            SigningRequest inputSigningRequest = CreateSigningRequest(newProviderRequest);
            var inputContent = new MemoryStream();
            ProviderRequest sentProviderRequest = newProviderRequest.DeepClone();
            sentProviderRequest.Reference = GetRandomString();
            ProviderRequest expectedProviderRequest = sentProviderRequest.DeepClone();

            var alreadyExistsProviderRequestException =
                new AlreadyExistsProviderRequestException(
                    message: GetRandomString(),
                    innerException: new Exception(),
                    data: null);

            var providerRequestDependencyValidationException =
                new ProviderRequestDependencyValidationException(
                    message: GetRandomString(),
                    innerException: alreadyExistsProviderRequestException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            var sequence = new MockSequence();

            this.signingRequestServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveProviderNameAsync(randomCancellationToken))
                    .ReturnsAsync(inputProviderName);

            this.providerRequestServiceMock.InSequence(sequence).Setup(service =>
                service.AddProviderRequestAsync(
                    It.Is(SameProviderRequestAs(newProviderRequest)), randomCancellationToken))
                    .ThrowsAsync(providerRequestDependencyValidationException);

            this.providerRequestServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveProviderRequestByIdAsync(newProviderRequest.Id, randomCancellationToken))
                    .ReturnsAsync(sentProviderRequest);

            // when
            ProviderRequest actualProviderRequest =
                await this.providerRequestOrchestrationService.SendSigningRequestAsync(
                    inputProviderName, inputSigningRequest, inputContent, randomCancellationToken);

            // then
            actualProviderRequest.Should().BeEquivalentTo(expectedProviderRequest);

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
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldSendSigningRequestAgainIfSendingStoppedHalfwayAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            ProviderRequest newProviderRequest = CreateProviderRequest(randomDateTimeOffset);
            string inputProviderName = newProviderRequest.ProviderName;
            SigningRequest inputSigningRequest = CreateSigningRequest(newProviderRequest);
            var inputContent = new MemoryStream();
            List<SignatureField> retrievedSignatureFields = CreateSignatureFields(inputSigningRequest);
            SigningRequest filledSigningRequest = AddFields(inputSigningRequest);
            ProviderRequest stoppedProviderRequest = newProviderRequest.DeepClone();
            stoppedProviderRequest.CreatedDate = randomDateTimeOffset.AddMinutes(-2);
            stoppedProviderRequest.UpdatedDate = randomDateTimeOffset.AddMinutes(-2);
            ProviderRequest claimedProviderRequest = stoppedProviderRequest.DeepClone();
            claimedProviderRequest.UpdatedDate = randomDateTimeOffset;
            string returnedReference = GetRandomString();
            ProviderRequest sentProviderRequest = claimedProviderRequest.DeepClone();
            sentProviderRequest.Reference = returnedReference;
            ProviderRequest expectedProviderRequest = sentProviderRequest.DeepClone();

            var alreadyExistsProviderRequestException =
                new AlreadyExistsProviderRequestException(
                    message: GetRandomString(),
                    innerException: new Exception(),
                    data: null);

            var providerRequestDependencyValidationException =
                new ProviderRequestDependencyValidationException(
                    message: GetRandomString(),
                    innerException: alreadyExistsProviderRequestException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            var sequence = new MockSequence();

            this.signingRequestServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveProviderNameAsync(randomCancellationToken))
                    .ReturnsAsync(inputProviderName);

            this.providerRequestServiceMock.InSequence(sequence).Setup(service =>
                service.AddProviderRequestAsync(
                    It.Is(SameProviderRequestAs(newProviderRequest)), randomCancellationToken))
                    .ThrowsAsync(providerRequestDependencyValidationException);

            this.providerRequestServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveProviderRequestByIdAsync(newProviderRequest.Id, randomCancellationToken))
                    .ReturnsAsync(stoppedProviderRequest);

            this.providerRequestServiceMock.InSequence(sequence).Setup(service =>
                service.ModifyProviderRequestAsync(
                    It.Is(SameProviderRequestAs(claimedProviderRequest)), randomCancellationToken))
                    .ReturnsAsync(claimedProviderRequest.DeepClone());

            this.signatureFieldServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSignatureFieldsBySigningSessionIdAsync(
                    inputSigningRequest.SigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedSignatureFields);

            this.signingRequestServiceMock.InSequence(sequence).Setup(service =>
                service.SendSigningRequestAsync(
                    It.Is(SameSigningRequestAs(filledSigningRequest)), inputContent, randomCancellationToken))
                    .ReturnsAsync(returnedReference);

            this.providerRequestServiceMock.InSequence(sequence).Setup(service =>
                service.ModifyProviderRequestAsync(
                    It.Is(SameProviderRequestAs(sentProviderRequest)), CancellationToken.None))
                    .ReturnsAsync(sentProviderRequest);

            // when
            ProviderRequest actualProviderRequest =
                await this.providerRequestOrchestrationService.SendSigningRequestAsync(
                    inputProviderName, inputSigningRequest, inputContent, randomCancellationToken);

            // then
            actualProviderRequest.Should().BeEquivalentTo(expectedProviderRequest);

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

            this.providerRequestServiceMock.Verify(service =>
                service.ModifyProviderRequestAsync(
                    It.Is(SameProviderRequestAs(claimedProviderRequest)), randomCancellationToken),
                    Times.Once);

            this.signatureFieldServiceMock.Verify(service =>
                service.RetrieveSignatureFieldsBySigningSessionIdAsync(
                    inputSigningRequest.SigningSessionId, randomCancellationToken),
                    Times.Once);

            this.signingRequestServiceMock.Verify(service =>
                service.SendSigningRequestAsync(
                    It.Is(SameSigningRequestAs(filledSigningRequest)), inputContent, randomCancellationToken),
                    Times.Once);

            this.providerRequestServiceMock.Verify(service =>
                service.ModifyProviderRequestAsync(
                    It.Is(SameProviderRequestAs(sentProviderRequest)), CancellationToken.None),
                    Times.Once);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Exactly(3));

            VerifyNoOtherCalls();
        }
    }
}
