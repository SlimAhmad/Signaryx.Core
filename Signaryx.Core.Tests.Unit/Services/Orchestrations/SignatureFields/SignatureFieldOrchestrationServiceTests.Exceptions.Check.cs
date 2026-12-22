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
using Signaryx.Abstractions.Pdfs;
using Signaryx.Core.Models.Services.Orchestrations.SignatureFields.Exceptions;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Services.Orchestrations.SignatureFields
{
    public partial class SignatureFieldOrchestrationServiceTests
    {
        [Theory]
        [MemberData(nameof(DependencyValidationExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyValidationExceptionOnCheckIfDependencyIsInvalidAndLogItAsync(
            Xeption dependencyValidationException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            var someContent = new MemoryStream();

            var expectedException =
                new SignatureFieldOrchestrationDependencyValidationException(
                    message: "Signature field orchestration dependency validation error occurred, "
                        + "fix the errors and try again.",
                    innerException: dependencyValidationException.InnerException as Xeption);

            this.pdfServiceMock.Setup(service =>
                service.CheckPdfSignaturesAsync(someContent, randomCancellationToken))
                    .ThrowsAsync(dependencyValidationException);

            // when
            ValueTask<List<PdfSignature>> checkPdfSignaturesTask =
                this.signatureFieldOrchestrationService.CheckPdfSignaturesAsync(
                    someContent, randomCancellationToken);

            SignatureFieldOrchestrationDependencyValidationException actualException =
                await Assert.ThrowsAsync<SignatureFieldOrchestrationDependencyValidationException>(
                    checkPdfSignaturesTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.pdfServiceMock.Verify(service =>
                service.CheckPdfSignaturesAsync(someContent, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyExceptionOnCheckIfDependencyErrorOccursAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            var someContent = new MemoryStream();

            var expectedException =
                new SignatureFieldOrchestrationDependencyException(
                    message: "Signature field orchestration dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.pdfServiceMock.Setup(service =>
                service.CheckPdfSignaturesAsync(someContent, randomCancellationToken))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<List<PdfSignature>> checkPdfSignaturesTask =
                this.signatureFieldOrchestrationService.CheckPdfSignaturesAsync(
                    someContent, randomCancellationToken);

            SignatureFieldOrchestrationDependencyException actualException =
                await Assert.ThrowsAsync<SignatureFieldOrchestrationDependencyException>(
                    checkPdfSignaturesTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.pdfServiceMock.Verify(service =>
                service.CheckPdfSignaturesAsync(someContent, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnCheckIfExceptionOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            var someContent = new MemoryStream();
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
                service.CheckPdfSignaturesAsync(someContent, randomCancellationToken))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<List<PdfSignature>> checkPdfSignaturesTask =
                this.signatureFieldOrchestrationService.CheckPdfSignaturesAsync(
                    someContent, randomCancellationToken);

            SignatureFieldOrchestrationServiceException actualException =
                await Assert.ThrowsAsync<SignatureFieldOrchestrationServiceException>(
                    checkPdfSignaturesTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.pdfServiceMock.Verify(service =>
                service.CheckPdfSignaturesAsync(someContent, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRethrowOperationCanceledExceptionOnCheckIfCanceledAsync()
        {
            // given
            using var cancellationTokenSource = new CancellationTokenSource();
            CancellationToken inputCancellationToken = cancellationTokenSource.Token;
            var someContent = new MemoryStream();
            var operationCanceledException = new OperationCanceledException();
            OperationCanceledException expectedException = operationCanceledException;

            this.pdfServiceMock.Setup(service =>
                service.CheckPdfSignaturesAsync(someContent, inputCancellationToken))
                    .Callback(cancellationTokenSource.Cancel)
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<List<PdfSignature>> checkPdfSignaturesTask =
                this.signatureFieldOrchestrationService.CheckPdfSignaturesAsync(
                    someContent, inputCancellationToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    checkPdfSignaturesTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);

            this.pdfServiceMock.Verify(service =>
                service.CheckPdfSignaturesAsync(someContent, inputCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnCheckIfAlreadyCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);
            var someContent = new MemoryStream();

            // when
            ValueTask<List<PdfSignature>> checkPdfSignaturesTask =
                this.signatureFieldOrchestrationService.CheckPdfSignaturesAsync(
                    someContent, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                checkPdfSignaturesTask.AsTask);

            VerifyNoOtherCalls();
        }
    }
}
