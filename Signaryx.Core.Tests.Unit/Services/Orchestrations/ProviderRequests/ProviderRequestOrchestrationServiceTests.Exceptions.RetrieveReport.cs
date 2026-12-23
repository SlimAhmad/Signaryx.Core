// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Abstractions.SigningProviders;
using Signaryx.Core.Models.Services.Orchestrations.ProviderRequests.Exceptions;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Services.Orchestrations.ProviderRequests
{
    public partial class ProviderRequestOrchestrationServiceTests
    {
        [Theory]
        [MemberData(nameof(DependencyValidationExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyValidationExceptionOnRetrieveReportIfDependencyIsInvalidAndLogItAsync(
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
            ValueTask<SigningReport> retrieveSigningReportTask =
                this.providerRequestOrchestrationService.RetrieveSigningReportAsync(
                    someSigningSessionId, randomCancellationToken);

            ProviderRequestOrchestrationDependencyValidationException actualException =
                await Assert.ThrowsAsync<ProviderRequestOrchestrationDependencyValidationException>(
                    retrieveSigningReportTask.AsTask);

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
        public async Task ShouldThrowDependencyExceptionOnRetrieveReportIfDependencyErrorOccursAndLogItAsync(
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
            ValueTask<SigningReport> retrieveSigningReportTask =
                this.providerRequestOrchestrationService.RetrieveSigningReportAsync(
                    someSigningSessionId, randomCancellationToken);

            ProviderRequestOrchestrationDependencyException actualException =
                await Assert.ThrowsAsync<ProviderRequestOrchestrationDependencyException>(
                    retrieveSigningReportTask.AsTask);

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
        public async Task ShouldThrowServiceExceptionOnRetrieveReportIfExceptionOccursAndLogItAsync()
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
            ValueTask<SigningReport> retrieveSigningReportTask =
                this.providerRequestOrchestrationService.RetrieveSigningReportAsync(
                    someSigningSessionId, randomCancellationToken);

            ProviderRequestOrchestrationServiceException actualException =
                await Assert.ThrowsAsync<ProviderRequestOrchestrationServiceException>(
                    retrieveSigningReportTask.AsTask);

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
        public async Task ShouldRethrowOperationCanceledExceptionOnRetrieveReportIfCanceledAsync()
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
            ValueTask<SigningReport> retrieveSigningReportTask =
                this.providerRequestOrchestrationService.RetrieveSigningReportAsync(
                    someSigningSessionId, inputCancellationToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    retrieveSigningReportTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);

            this.providerRequestServiceMock.Verify(service =>
                service.RetrieveProviderRequestByIdAsync(someSigningSessionId, inputCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnRetrieveReportIfAlreadyCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);
            Guid someSigningSessionId = Guid.NewGuid();

            // when
            ValueTask<SigningReport> retrieveSigningReportTask =
                this.providerRequestOrchestrationService.RetrieveSigningReportAsync(
                    someSigningSessionId, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                retrieveSigningReportTask.AsTask);

            VerifyNoOtherCalls();
        }
    }
}
