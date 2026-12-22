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
using Signaryx.Core.Models.Services.Foundations.SignatureFields;
using Signaryx.Core.Models.Services.Orchestrations.SignatureFields.Exceptions;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Services.Orchestrations.SignatureFields
{
    public partial class SignatureFieldOrchestrationServiceTests
    {
        [Theory]
        [MemberData(nameof(DependencyValidationExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyValidationExceptionOnRetrieveIfDependencyIsInvalidAndLogItAsync(
            Xeption dependencyValidationException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someTenantId = Guid.NewGuid();
            Guid someSigningSessionId = Guid.NewGuid();
            var sequence = new MockSequence();

            var expectedException =
                new SignatureFieldOrchestrationDependencyValidationException(
                    message: "Signature field orchestration dependency validation error occurred, "
                        + "fix the errors and try again.",
                    innerException: dependencyValidationException.InnerException as Xeption);

            this.signatureFieldServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSignatureFieldsBySigningSessionIdAsync(someSigningSessionId, randomCancellationToken))
                    .ThrowsAsync(dependencyValidationException);

            // when
            ValueTask<List<SignatureField>> retrieveSignatureFieldsTask =
                this.signatureFieldOrchestrationService.RetrieveSignatureFieldsAsync(
                    someTenantId, someSigningSessionId, randomCancellationToken);

            SignatureFieldOrchestrationDependencyValidationException actualException =
                await Assert.ThrowsAsync<SignatureFieldOrchestrationDependencyValidationException>(
                    retrieveSignatureFieldsTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signatureFieldServiceMock.Verify(service =>
                service.RetrieveSignatureFieldsBySigningSessionIdAsync(someSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfDependencyErrorOccursAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someTenantId = Guid.NewGuid();
            Guid someSigningSessionId = Guid.NewGuid();
            var sequence = new MockSequence();

            var expectedException =
                new SignatureFieldOrchestrationDependencyException(
                    message: "Signature field orchestration dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.signatureFieldServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSignatureFieldsBySigningSessionIdAsync(someSigningSessionId, randomCancellationToken))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<List<SignatureField>> retrieveSignatureFieldsTask =
                this.signatureFieldOrchestrationService.RetrieveSignatureFieldsAsync(
                    someTenantId, someSigningSessionId, randomCancellationToken);

            SignatureFieldOrchestrationDependencyException actualException =
                await Assert.ThrowsAsync<SignatureFieldOrchestrationDependencyException>(
                    retrieveSignatureFieldsTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signatureFieldServiceMock.Verify(service =>
                service.RetrieveSignatureFieldsBySigningSessionIdAsync(someSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRetrieveIfExceptionOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someTenantId = Guid.NewGuid();
            Guid someSigningSessionId = Guid.NewGuid();
            var sequence = new MockSequence();
            var serviceException = new Exception(message: GetRandomString());
            serviceException.Data.Add("ErrorCode", new List<string> { "ServiceException" });

            var failedSignatureFieldOrchestrationServiceException =
                new FailedSignatureFieldOrchestrationServiceException(
                    message: "Failed signature field orchestration service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedException =
                new SignatureFieldOrchestrationServiceException(
                    message: "Signature field orchestration service error occurred, contact support.",
                    innerException: failedSignatureFieldOrchestrationServiceException);

            this.signatureFieldServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSignatureFieldsBySigningSessionIdAsync(someSigningSessionId, randomCancellationToken))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<List<SignatureField>> retrieveSignatureFieldsTask =
                this.signatureFieldOrchestrationService.RetrieveSignatureFieldsAsync(
                    someTenantId, someSigningSessionId, randomCancellationToken);

            SignatureFieldOrchestrationServiceException actualException =
                await Assert.ThrowsAsync<SignatureFieldOrchestrationServiceException>(
                    retrieveSignatureFieldsTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signatureFieldServiceMock.Verify(service =>
                service.RetrieveSignatureFieldsBySigningSessionIdAsync(someSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRethrowOperationCanceledExceptionOnRetrieveIfCanceledAsync()
        {
            // given
            using var cancellationTokenSource = new CancellationTokenSource();
            CancellationToken inputCancellationToken = cancellationTokenSource.Token;
            Guid someTenantId = Guid.NewGuid();
            Guid someSigningSessionId = Guid.NewGuid();
            var sequence = new MockSequence();
            var operationCanceledException = new OperationCanceledException();
            OperationCanceledException expectedException = operationCanceledException;

            this.signatureFieldServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSignatureFieldsBySigningSessionIdAsync(someSigningSessionId, inputCancellationToken))
                    .Callback(cancellationTokenSource.Cancel)
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<List<SignatureField>> retrieveSignatureFieldsTask =
                this.signatureFieldOrchestrationService.RetrieveSignatureFieldsAsync(
                    someTenantId, someSigningSessionId, inputCancellationToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    retrieveSignatureFieldsTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);

            this.signatureFieldServiceMock.Verify(service =>
                service.RetrieveSignatureFieldsBySigningSessionIdAsync(someSigningSessionId, inputCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnRetrieveIfAlreadyCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);
            Guid someTenantId = Guid.NewGuid();
            Guid someSigningSessionId = Guid.NewGuid();
            var sequence = new MockSequence();

            // when
            ValueTask<List<SignatureField>> retrieveSignatureFieldsTask =
                this.signatureFieldOrchestrationService.RetrieveSignatureFieldsAsync(
                    someTenantId, someSigningSessionId, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                retrieveSignatureFieldsTask.AsTask);

            VerifyNoOtherCalls();
        }
    }
}
