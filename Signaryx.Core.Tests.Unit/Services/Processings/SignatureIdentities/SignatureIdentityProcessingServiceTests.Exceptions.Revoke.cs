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
using Signaryx.Core.Models.Services.Foundations.SignatureIdentities;
using Signaryx.Core.Models.Services.Processings.SignatureIdentities.Exceptions;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Services.Processings.SignatureIdentities
{
    public partial class SignatureIdentityProcessingServiceTests
    {
        [Theory]
        [MemberData(nameof(DependencyValidationExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyValidationExceptionOnRevokeIfDependencyIsInvalidAndLogItAsync(
            Xeption dependencyValidationException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someTenantId = Guid.NewGuid();
            Guid someSignatureIdentityId = Guid.NewGuid();

            var expectedSignatureIdentityProcessingDependencyValidationException =
                new SignatureIdentityProcessingDependencyValidationException(
                    message: "Signature identity processing dependency validation error occurred, "
                        + "fix the errors and try again.",
                    innerException: dependencyValidationException.InnerException as Xeption);

            this.signatureIdentityServiceMock.Setup(service =>
                service.RetrieveSignatureIdentityByIdAsync(
                    someSignatureIdentityId, randomCancellationToken))
                        .ThrowsAsync(dependencyValidationException);

            // when
            ValueTask<SignatureIdentity> revokeSignatureIdentityTask =
                this.signatureIdentityProcessingService.RevokeSignatureIdentityAsync(
                    someTenantId, someSignatureIdentityId, randomCancellationToken);

            SignatureIdentityProcessingDependencyValidationException actualException =
                await Assert.ThrowsAsync<SignatureIdentityProcessingDependencyValidationException>(
                    revokeSignatureIdentityTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedSignatureIdentityProcessingDependencyValidationException);

            this.signatureIdentityServiceMock.Verify(service =>
                service.RetrieveSignatureIdentityByIdAsync(
                    someSignatureIdentityId, randomCancellationToken),
                        Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSignatureIdentityProcessingDependencyValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyExceptionOnRevokeIfDependencyErrorOccursAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someTenantId = Guid.NewGuid();
            Guid someSignatureIdentityId = Guid.NewGuid();

            var expectedSignatureIdentityProcessingDependencyException =
                new SignatureIdentityProcessingDependencyException(
                    message: "Signature identity processing dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.signatureIdentityServiceMock.Setup(service =>
                service.RetrieveSignatureIdentityByIdAsync(
                    someSignatureIdentityId, randomCancellationToken))
                        .ThrowsAsync(dependencyException);

            // when
            ValueTask<SignatureIdentity> revokeSignatureIdentityTask =
                this.signatureIdentityProcessingService.RevokeSignatureIdentityAsync(
                    someTenantId, someSignatureIdentityId, randomCancellationToken);

            SignatureIdentityProcessingDependencyException actualException =
                await Assert.ThrowsAsync<SignatureIdentityProcessingDependencyException>(
                    revokeSignatureIdentityTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedSignatureIdentityProcessingDependencyException);

            this.signatureIdentityServiceMock.Verify(service =>
                service.RetrieveSignatureIdentityByIdAsync(
                    someSignatureIdentityId, randomCancellationToken),
                        Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSignatureIdentityProcessingDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRevokeIfExceptionOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someTenantId = Guid.NewGuid();
            Guid someSignatureIdentityId = Guid.NewGuid();
            var serviceException = new Exception(message: GetRandomString());
            serviceException.Data.Add("ErrorCode", new List<string> { "ServiceException" });

            var failedSignatureIdentityProcessingServiceException =
                new FailedSignatureIdentityProcessingServiceException(
                    message: "Failed signature identity processing service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedSignatureIdentityProcessingServiceException =
                new SignatureIdentityProcessingServiceException(
                    message: "Signature identity processing service error occurred, contact support.",
                    innerException: failedSignatureIdentityProcessingServiceException);

            this.signatureIdentityServiceMock.Setup(service =>
                service.RetrieveSignatureIdentityByIdAsync(
                    someSignatureIdentityId, randomCancellationToken))
                        .ThrowsAsync(serviceException);

            // when
            ValueTask<SignatureIdentity> revokeSignatureIdentityTask =
                this.signatureIdentityProcessingService.RevokeSignatureIdentityAsync(
                    someTenantId, someSignatureIdentityId, randomCancellationToken);

            SignatureIdentityProcessingServiceException actualException =
                await Assert.ThrowsAsync<SignatureIdentityProcessingServiceException>(
                    revokeSignatureIdentityTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedSignatureIdentityProcessingServiceException);

            this.signatureIdentityServiceMock.Verify(service =>
                service.RetrieveSignatureIdentityByIdAsync(
                    someSignatureIdentityId, randomCancellationToken),
                        Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSignatureIdentityProcessingServiceException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRethrowOperationCanceledExceptionOnRevokeIfCanceledAsync()
        {
            // given
            using var cancellationTokenSource = new CancellationTokenSource();
            CancellationToken inputCancellationToken = cancellationTokenSource.Token;
            Guid someTenantId = Guid.NewGuid();
            Guid someSignatureIdentityId = Guid.NewGuid();
            var operationCanceledException = new OperationCanceledException();
            OperationCanceledException expectedException = operationCanceledException;

            this.signatureIdentityServiceMock.Setup(service =>
                service.RetrieveSignatureIdentityByIdAsync(
                    someSignatureIdentityId, inputCancellationToken))
                        .Callback(cancellationTokenSource.Cancel)
                        .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<SignatureIdentity> revokeSignatureIdentityTask =
                this.signatureIdentityProcessingService.RevokeSignatureIdentityAsync(
                    someTenantId, someSignatureIdentityId, inputCancellationToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    revokeSignatureIdentityTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);

            this.signatureIdentityServiceMock.Verify(service =>
                service.RetrieveSignatureIdentityByIdAsync(
                    someSignatureIdentityId, inputCancellationToken),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnRevokeIfAlreadyCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);
            Guid someTenantId = Guid.NewGuid();
            Guid someSignatureIdentityId = Guid.NewGuid();

            // when
            ValueTask<SignatureIdentity> revokeSignatureIdentityTask =
                this.signatureIdentityProcessingService.RevokeSignatureIdentityAsync(
                    someTenantId, someSignatureIdentityId, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                revokeSignatureIdentityTask.AsTask);

            VerifyNoOtherCalls();
        }
    }
}
