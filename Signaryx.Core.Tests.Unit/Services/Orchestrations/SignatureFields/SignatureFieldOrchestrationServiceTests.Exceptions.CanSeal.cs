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
using Signaryx.Core.Models.Services.Orchestrations.SignatureFields.Exceptions;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Services.Orchestrations.SignatureFields
{
    public partial class SignatureFieldOrchestrationServiceTests
    {
        [Theory]
        [MemberData(nameof(DependencyValidationExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyValidationExceptionOnCanSealIfDependencyIsInvalidAndLogItAsync(
            Xeption dependencyValidationException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;


            var expectedException =
                new SignatureFieldOrchestrationDependencyValidationException(
                    message: "Signature field orchestration dependency validation error occurred, "
                        + "fix the errors and try again.",
                    innerException: dependencyValidationException.InnerException as Xeption);

            this.pdfServiceMock.Setup(service =>
                service.CanSealPdfsAsync(randomCancellationToken))
                    .ThrowsAsync(dependencyValidationException);

            // when
            ValueTask<bool> canSealPdfsTask =
                this.signatureFieldOrchestrationService.CanSealPdfsAsync(randomCancellationToken);

            SignatureFieldOrchestrationDependencyValidationException actualException =
                await Assert.ThrowsAsync<SignatureFieldOrchestrationDependencyValidationException>(
                    canSealPdfsTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.pdfServiceMock.Verify(service =>
                service.CanSealPdfsAsync(randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyExceptionOnCanSealIfDependencyErrorOccursAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;


            var expectedException =
                new SignatureFieldOrchestrationDependencyException(
                    message: "Signature field orchestration dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.pdfServiceMock.Setup(service =>
                service.CanSealPdfsAsync(randomCancellationToken))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<bool> canSealPdfsTask =
                this.signatureFieldOrchestrationService.CanSealPdfsAsync(randomCancellationToken);

            SignatureFieldOrchestrationDependencyException actualException =
                await Assert.ThrowsAsync<SignatureFieldOrchestrationDependencyException>(
                    canSealPdfsTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.pdfServiceMock.Verify(service =>
                service.CanSealPdfsAsync(randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnCanSealIfExceptionOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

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

            this.pdfServiceMock.Setup(service =>
                service.CanSealPdfsAsync(randomCancellationToken))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<bool> canSealPdfsTask =
                this.signatureFieldOrchestrationService.CanSealPdfsAsync(randomCancellationToken);

            SignatureFieldOrchestrationServiceException actualException =
                await Assert.ThrowsAsync<SignatureFieldOrchestrationServiceException>(
                    canSealPdfsTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.pdfServiceMock.Verify(service =>
                service.CanSealPdfsAsync(randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRethrowOperationCanceledExceptionOnCanSealIfCanceledAsync()
        {
            // given
            using var cancellationTokenSource = new CancellationTokenSource();
            CancellationToken inputCancellationToken = cancellationTokenSource.Token;
            var operationCanceledException = new OperationCanceledException();
            OperationCanceledException expectedException = operationCanceledException;

            this.pdfServiceMock.Setup(service =>
                service.CanSealPdfsAsync(inputCancellationToken))
                    .Callback(cancellationTokenSource.Cancel)
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<bool> canSealPdfsTask =
                this.signatureFieldOrchestrationService.CanSealPdfsAsync(inputCancellationToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    canSealPdfsTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);

            this.pdfServiceMock.Verify(service =>
                service.CanSealPdfsAsync(inputCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnCanSealIfAlreadyCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);

            // when
            ValueTask<bool> canSealPdfsTask =
                this.signatureFieldOrchestrationService.CanSealPdfsAsync(canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                canSealPdfsTask.AsTask);

            VerifyNoOtherCalls();
        }
    }
}
