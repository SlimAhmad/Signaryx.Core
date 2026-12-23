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
using Signaryx.Core.Models.Services.Orchestrations.ProviderRequests.Exceptions;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Services.Orchestrations.ProviderRequests
{
    public partial class ProviderRequestOrchestrationServiceTests
    {
        [Theory]
        [MemberData(nameof(DependencyValidationExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyValidationExceptionOnRetrieveSignedIfDependencyIsInvalidAndLogItAsync(
            Xeption dependencyValidationException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someSigningSessionId = Guid.NewGuid();

            var expectedException =
                new ProviderRequestOrchestrationDependencyValidationException(
                    message: "Provider request orchestration dependency validation error occurred, "
                        + "fix the errors and try again.",
                    innerException: dependencyValidationException.InnerException as Xeption);

            this.providerRequestServiceMock.Setup(service =>
                service.RetrieveProviderRequestByIdAsync(someSigningSessionId, randomCancellationToken))
                    .ThrowsAsync(dependencyValidationException);

            // when
            ValueTask<Stream> retrieveSignedDocumentTask =
                this.providerRequestOrchestrationService.RetrieveSignedDocumentAsync(
                    someSigningSessionId, randomCancellationToken);

            ProviderRequestOrchestrationDependencyValidationException actualException =
                await Assert.ThrowsAsync<ProviderRequestOrchestrationDependencyValidationException>(
                    retrieveSignedDocumentTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.providerRequestServiceMock.Verify(service =>
                service.RetrieveProviderRequestByIdAsync(someSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyExceptionOnRetrieveSignedIfDependencyErrorOccursAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someSigningSessionId = Guid.NewGuid();

            var expectedException =
                new ProviderRequestOrchestrationDependencyException(
                    message: "Provider request orchestration dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.providerRequestServiceMock.Setup(service =>
                service.RetrieveProviderRequestByIdAsync(someSigningSessionId, randomCancellationToken))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<Stream> retrieveSignedDocumentTask =
                this.providerRequestOrchestrationService.RetrieveSignedDocumentAsync(
                    someSigningSessionId, randomCancellationToken);

            ProviderRequestOrchestrationDependencyException actualException =
                await Assert.ThrowsAsync<ProviderRequestOrchestrationDependencyException>(
                    retrieveSignedDocumentTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.providerRequestServiceMock.Verify(service =>
                service.RetrieveProviderRequestByIdAsync(someSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRetrieveSignedIfExceptionOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someSigningSessionId = Guid.NewGuid();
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

            this.providerRequestServiceMock.Setup(service =>
                service.RetrieveProviderRequestByIdAsync(someSigningSessionId, randomCancellationToken))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<Stream> retrieveSignedDocumentTask =
                this.providerRequestOrchestrationService.RetrieveSignedDocumentAsync(
                    someSigningSessionId, randomCancellationToken);

            ProviderRequestOrchestrationServiceException actualException =
                await Assert.ThrowsAsync<ProviderRequestOrchestrationServiceException>(
                    retrieveSignedDocumentTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.providerRequestServiceMock.Verify(service =>
                service.RetrieveProviderRequestByIdAsync(someSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRethrowOperationCanceledExceptionOnRetrieveSignedIfCanceledAsync()
        {
            // given
            using var cancellationTokenSource = new CancellationTokenSource();
            CancellationToken inputCancellationToken = cancellationTokenSource.Token;
            Guid someSigningSessionId = Guid.NewGuid();
            var operationCanceledException = new OperationCanceledException();
            OperationCanceledException expectedException = operationCanceledException;

            this.providerRequestServiceMock.Setup(service =>
                service.RetrieveProviderRequestByIdAsync(someSigningSessionId, inputCancellationToken))
                    .Callback(cancellationTokenSource.Cancel)
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<Stream> retrieveSignedDocumentTask =
                this.providerRequestOrchestrationService.RetrieveSignedDocumentAsync(
                    someSigningSessionId, inputCancellationToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    retrieveSignedDocumentTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);

            this.providerRequestServiceMock.Verify(service =>
                service.RetrieveProviderRequestByIdAsync(someSigningSessionId, inputCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnRetrieveSignedIfAlreadyCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);
            Guid someSigningSessionId = Guid.NewGuid();

            // when
            ValueTask<Stream> retrieveSignedDocumentTask =
                this.providerRequestOrchestrationService.RetrieveSignedDocumentAsync(
                    someSigningSessionId, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                retrieveSignedDocumentTask.AsTask);

            VerifyNoOtherCalls();
        }
    }
}
