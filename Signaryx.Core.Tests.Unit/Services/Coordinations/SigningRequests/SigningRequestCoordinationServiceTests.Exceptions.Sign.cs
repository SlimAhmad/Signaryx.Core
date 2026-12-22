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
using Signaryx.Core.Models.Services.Coordinations.SigningRequests.Exceptions;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Services.Coordinations.SigningRequests
{
    public partial class SigningRequestCoordinationServiceTests
    {
        [Theory]
        [MemberData(nameof(DependencyValidationExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyValidationExceptionOnSignIfDependencyIsInvalidAndLogItAsync(
            Xeption dependencyValidationException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningAction someAction = CreateRandomSigningAction();
            byte[] someImage = GetRandomImage();
            var sequence = new MockSequence();

            var expectedException =
                new SigningRequestCoordinationDependencyValidationException(
                    message: "Signing request coordination dependency validation error occurred, "
                        + "fix the errors and try again.",
                    innerException: dependencyValidationException.InnerException as Xeption);

            this.signatureFieldOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSignatureFieldsAsync(
                    someAction.TenantId, someAction.SigningSessionId, randomCancellationToken))
                    .ReturnsAsync([]);

            this.signingSessionOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.SignDocumentAsync(someAction, randomCancellationToken))
                    .ThrowsAsync(dependencyValidationException);

            // when
            ValueTask<SigningSession> signDocumentTask =
                this.signingRequestCoordinationService.SignDocumentAsync(
                    someAction, someImage, randomCancellationToken);

            SigningRequestCoordinationDependencyValidationException actualException =
                await Assert.ThrowsAsync<SigningRequestCoordinationDependencyValidationException>(
                    signDocumentTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signatureFieldOrchestrationServiceMock.Verify(service =>
                service.RetrieveSignatureFieldsAsync(
                    someAction.TenantId, someAction.SigningSessionId, randomCancellationToken),
                    Times.Once);

            this.signingSessionOrchestrationServiceMock.Verify(service =>
                service.SignDocumentAsync(someAction, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyExceptionOnSignIfDependencyErrorOccursAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningAction someAction = CreateRandomSigningAction();
            byte[] someImage = GetRandomImage();
            var sequence = new MockSequence();

            var expectedException =
                new SigningRequestCoordinationDependencyException(
                    message: "Signing request coordination dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.signatureFieldOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSignatureFieldsAsync(
                    someAction.TenantId, someAction.SigningSessionId, randomCancellationToken))
                    .ReturnsAsync([]);

            this.signingSessionOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.SignDocumentAsync(someAction, randomCancellationToken))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<SigningSession> signDocumentTask =
                this.signingRequestCoordinationService.SignDocumentAsync(
                    someAction, someImage, randomCancellationToken);

            SigningRequestCoordinationDependencyException actualException =
                await Assert.ThrowsAsync<SigningRequestCoordinationDependencyException>(
                    signDocumentTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signatureFieldOrchestrationServiceMock.Verify(service =>
                service.RetrieveSignatureFieldsAsync(
                    someAction.TenantId, someAction.SigningSessionId, randomCancellationToken),
                    Times.Once);

            this.signingSessionOrchestrationServiceMock.Verify(service =>
                service.SignDocumentAsync(someAction, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnSignIfExceptionOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningAction someAction = CreateRandomSigningAction();
            byte[] someImage = GetRandomImage();
            var sequence = new MockSequence();
            var serviceException = new Exception(message: GetRandomString());
            serviceException.Data.Add("ErrorCode", new List<string> { "ServiceException" });

            var failedSigningRequestCoordinationServiceException =
                new FailedSigningRequestCoordinationServiceException(
                    message: "Failed signing request coordination service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedException =
                new SigningRequestCoordinationServiceException(
                    message: "Signing request coordination service error occurred, contact support.",
                    innerException: failedSigningRequestCoordinationServiceException);

            this.signatureFieldOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSignatureFieldsAsync(
                    someAction.TenantId, someAction.SigningSessionId, randomCancellationToken))
                    .ReturnsAsync([]);

            this.signingSessionOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.SignDocumentAsync(someAction, randomCancellationToken))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<SigningSession> signDocumentTask =
                this.signingRequestCoordinationService.SignDocumentAsync(
                    someAction, someImage, randomCancellationToken);

            SigningRequestCoordinationServiceException actualException =
                await Assert.ThrowsAsync<SigningRequestCoordinationServiceException>(
                    signDocumentTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signatureFieldOrchestrationServiceMock.Verify(service =>
                service.RetrieveSignatureFieldsAsync(
                    someAction.TenantId, someAction.SigningSessionId, randomCancellationToken),
                    Times.Once);

            this.signingSessionOrchestrationServiceMock.Verify(service =>
                service.SignDocumentAsync(someAction, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRethrowOperationCanceledExceptionOnSignIfCanceledAsync()
        {
            // given
            using var cancellationTokenSource = new CancellationTokenSource();
            CancellationToken inputCancellationToken = cancellationTokenSource.Token;
            SigningAction someAction = CreateRandomSigningAction();
            byte[] someImage = GetRandomImage();
            var sequence = new MockSequence();
            var operationCanceledException = new OperationCanceledException();
            OperationCanceledException expectedException = operationCanceledException;

            this.signatureFieldOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSignatureFieldsAsync(
                    someAction.TenantId, someAction.SigningSessionId, inputCancellationToken))
                    .ReturnsAsync([]);

            this.signingSessionOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.SignDocumentAsync(someAction, inputCancellationToken))
                    .Callback(cancellationTokenSource.Cancel)
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<SigningSession> signDocumentTask =
                this.signingRequestCoordinationService.SignDocumentAsync(
                    someAction, someImage, inputCancellationToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    signDocumentTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);

            this.signatureFieldOrchestrationServiceMock.Verify(service =>
                service.RetrieveSignatureFieldsAsync(
                    someAction.TenantId, someAction.SigningSessionId, inputCancellationToken),
                    Times.Once);

            this.signingSessionOrchestrationServiceMock.Verify(service =>
                service.SignDocumentAsync(someAction, inputCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnSignIfAlreadyCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);
            SigningAction someAction = CreateRandomSigningAction();
            byte[] someImage = GetRandomImage();
            var sequence = new MockSequence();

            // when
            ValueTask<SigningSession> signDocumentTask =
                this.signingRequestCoordinationService.SignDocumentAsync(
                    someAction, someImage, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                signDocumentTask.AsTask);

            VerifyNoOtherCalls();
        }
    }
}
