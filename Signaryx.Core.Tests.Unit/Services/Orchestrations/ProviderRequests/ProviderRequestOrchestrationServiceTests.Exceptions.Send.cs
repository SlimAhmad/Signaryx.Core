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
using Moq;
using Signaryx.Abstractions.SigningProviders;
using Signaryx.Core.Models.Services.Foundations.ProviderRequests;
using Signaryx.Core.Models.Services.Orchestrations.ProviderRequests.Exceptions;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Services.Orchestrations.ProviderRequests
{
    public partial class ProviderRequestOrchestrationServiceTests
    {
        [Theory]
        [MemberData(nameof(DependencyValidationExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyValidationExceptionOnSendIfDependencyIsInvalidAndLogItAsync(
            Xeption dependencyValidationException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            string someProviderName = GetRandomString();
            var someSigningRequest = new SigningRequest();
            var someContent = new MemoryStream();

            var expectedException =
                new ProviderRequestOrchestrationDependencyValidationException(
                    message: "Provider request orchestration dependency validation error occurred, "
                        + "fix the errors and try again.",
                    innerException: dependencyValidationException.InnerException as Xeption);

            this.signingRequestServiceMock.Setup(service =>
                service.RetrieveProviderNameAsync(randomCancellationToken))
                    .ThrowsAsync(dependencyValidationException);

            // when
            ValueTask<ProviderRequest> sendSigningRequestTask =
                this.providerRequestOrchestrationService.SendSigningRequestAsync(
                    someProviderName, someSigningRequest, someContent, randomCancellationToken);

            ProviderRequestOrchestrationDependencyValidationException actualException =
                await Assert.ThrowsAsync<ProviderRequestOrchestrationDependencyValidationException>(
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

        [Theory]
        [MemberData(nameof(DependencyExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyExceptionOnSendIfDependencyErrorOccursAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            string someProviderName = GetRandomString();
            var someSigningRequest = new SigningRequest();
            var someContent = new MemoryStream();

            var expectedException =
                new ProviderRequestOrchestrationDependencyException(
                    message: "Provider request orchestration dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.signingRequestServiceMock.Setup(service =>
                service.RetrieveProviderNameAsync(randomCancellationToken))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<ProviderRequest> sendSigningRequestTask =
                this.providerRequestOrchestrationService.SendSigningRequestAsync(
                    someProviderName, someSigningRequest, someContent, randomCancellationToken);

            ProviderRequestOrchestrationDependencyException actualException =
                await Assert.ThrowsAsync<ProviderRequestOrchestrationDependencyException>(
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
        public async Task ShouldThrowServiceExceptionOnSendIfExceptionOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            string someProviderName = GetRandomString();
            var someSigningRequest = new SigningRequest();
            var someContent = new MemoryStream();
            var serviceException = new Exception(message: GetRandomString());
            serviceException.Data.Add("ErrorCode", new List<string> { "ServiceException" });

            var failedProviderRequestOrchestrationServiceException =
                new FailedProviderRequestOrchestrationServiceException(
                    message: "Failed provider request orchestration service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedException =
                new ProviderRequestOrchestrationServiceException(
                    message: "Provider request orchestration service error occurred, contact support.",
                    innerException: failedProviderRequestOrchestrationServiceException);

            this.signingRequestServiceMock.Setup(service =>
                service.RetrieveProviderNameAsync(randomCancellationToken))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<ProviderRequest> sendSigningRequestTask =
                this.providerRequestOrchestrationService.SendSigningRequestAsync(
                    someProviderName, someSigningRequest, someContent, randomCancellationToken);

            ProviderRequestOrchestrationServiceException actualException =
                await Assert.ThrowsAsync<ProviderRequestOrchestrationServiceException>(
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
        public async Task ShouldRethrowOperationCanceledExceptionOnSendIfCanceledAsync()
        {
            // given
            using var cancellationTokenSource = new CancellationTokenSource();
            CancellationToken inputCancellationToken = cancellationTokenSource.Token;
            string someProviderName = GetRandomString();
            var someSigningRequest = new SigningRequest();
            var someContent = new MemoryStream();
            var operationCanceledException = new OperationCanceledException();
            OperationCanceledException expectedException = operationCanceledException;

            this.signingRequestServiceMock.Setup(service =>
                service.RetrieveProviderNameAsync(inputCancellationToken))
                    .Callback(cancellationTokenSource.Cancel)
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<ProviderRequest> sendSigningRequestTask =
                this.providerRequestOrchestrationService.SendSigningRequestAsync(
                    someProviderName, someSigningRequest, someContent, inputCancellationToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    sendSigningRequestTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);

            this.signingRequestServiceMock.Verify(service =>
                service.RetrieveProviderNameAsync(inputCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnSendIfAlreadyCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);
            string someProviderName = GetRandomString();
            var someSigningRequest = new SigningRequest();
            var someContent = new MemoryStream();

            // when
            ValueTask<ProviderRequest> sendSigningRequestTask =
                this.providerRequestOrchestrationService.SendSigningRequestAsync(
                    someProviderName, someSigningRequest, someContent, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                sendSigningRequestTask.AsTask);

            VerifyNoOtherCalls();
        }
    }
}
