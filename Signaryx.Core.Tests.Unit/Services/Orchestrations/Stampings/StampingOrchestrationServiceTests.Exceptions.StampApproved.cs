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
using Signaryx.Core.Models.Services.Foundations.Approvals;
using Signaryx.Core.Models.Services.Orchestrations.Stampings.Exceptions;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Services.Orchestrations.Stampings
{
    public partial class StampingOrchestrationServiceTests
    {
        [Theory]
        [MemberData(nameof(DependencyValidationExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyValidationExceptionOnStampApprovedIfDependencyIsInvalidAndLogItAsync(
            Xeption dependencyValidationException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Approval someApproval = CreateRandomApproval();
            Stream someContent = CreateRandomStream();
            PdfStamp someStamp = CreateRandomStamp();

            var expectedStampingOrchestrationDependencyValidationException =
                new StampingOrchestrationDependencyValidationException(
                    message: "Stamping orchestration dependency validation error occurred, "
                        + "fix the errors and try again.",
                    innerException: dependencyValidationException.InnerException as Xeption);

            this.signatureIdentityServiceMock.Setup(service =>
                service.RetrieveSignatureIdentityByIdAsync(
                    someApproval.SignatureIdentityId, randomCancellationToken))
                        .ThrowsAsync(dependencyValidationException);

            // when
            ValueTask<Stream> stampApprovedPdfTask =
                this.stampingOrchestrationService.StampApprovedPdfAsync(
                    someApproval, someContent, someStamp, randomCancellationToken);

            StampingOrchestrationDependencyValidationException
                actualStampingOrchestrationDependencyValidationException =
                    await Assert.ThrowsAsync<StampingOrchestrationDependencyValidationException>(
                        stampApprovedPdfTask.AsTask);

            // then
            actualStampingOrchestrationDependencyValidationException.Should()
                .BeEquivalentTo(expectedStampingOrchestrationDependencyValidationException);

            this.signatureIdentityServiceMock.Verify(service =>
                service.RetrieveSignatureIdentityByIdAsync(
                    someApproval.SignatureIdentityId, randomCancellationToken),
                        Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedStampingOrchestrationDependencyValidationException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyExceptionOnStampApprovedIfDependencyErrorOccursAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Approval someApproval = CreateRandomApproval();
            Stream someContent = CreateRandomStream();
            PdfStamp someStamp = CreateRandomStamp();

            var expectedStampingOrchestrationDependencyException =
                new StampingOrchestrationDependencyException(
                    message: "Stamping orchestration dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.signatureIdentityServiceMock.Setup(service =>
                service.RetrieveSignatureIdentityByIdAsync(
                    someApproval.SignatureIdentityId, randomCancellationToken))
                        .ThrowsAsync(dependencyException);

            // when
            ValueTask<Stream> stampApprovedPdfTask =
                this.stampingOrchestrationService.StampApprovedPdfAsync(
                    someApproval, someContent, someStamp, randomCancellationToken);

            StampingOrchestrationDependencyException actualStampingOrchestrationDependencyException =
                await Assert.ThrowsAsync<StampingOrchestrationDependencyException>(
                    stampApprovedPdfTask.AsTask);

            // then
            actualStampingOrchestrationDependencyException.Should()
                .BeEquivalentTo(expectedStampingOrchestrationDependencyException);

            this.signatureIdentityServiceMock.Verify(service =>
                service.RetrieveSignatureIdentityByIdAsync(
                    someApproval.SignatureIdentityId, randomCancellationToken),
                        Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedStampingOrchestrationDependencyException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnStampApprovedIfExceptionOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Approval someApproval = CreateRandomApproval();
            Stream someContent = CreateRandomStream();
            PdfStamp someStamp = CreateRandomStamp();
            var serviceException = new Exception(message: GetRandomString());
            serviceException.Data.Add("ErrorCode", new List<string> { "ServiceError" });

            var failedStampingOrchestrationServiceException =
                new FailedStampingOrchestrationServiceException(
                    message: "Failed stamping orchestration service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedStampingOrchestrationServiceException =
                new StampingOrchestrationServiceException(
                    message: "Stamping orchestration service error occurred, contact support.",
                    innerException: failedStampingOrchestrationServiceException);

            this.signatureIdentityServiceMock.Setup(service =>
                service.RetrieveSignatureIdentityByIdAsync(
                    someApproval.SignatureIdentityId, randomCancellationToken))
                        .ThrowsAsync(serviceException);

            // when
            ValueTask<Stream> stampApprovedPdfTask =
                this.stampingOrchestrationService.StampApprovedPdfAsync(
                    someApproval, someContent, someStamp, randomCancellationToken);

            StampingOrchestrationServiceException actualStampingOrchestrationServiceException =
                await Assert.ThrowsAsync<StampingOrchestrationServiceException>(
                    stampApprovedPdfTask.AsTask);

            // then
            actualStampingOrchestrationServiceException.Should()
                .BeEquivalentTo(expectedStampingOrchestrationServiceException);

            this.signatureIdentityServiceMock.Verify(service =>
                service.RetrieveSignatureIdentityByIdAsync(
                    someApproval.SignatureIdentityId, randomCancellationToken),
                        Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedStampingOrchestrationServiceException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRethrowOperationCanceledExceptionOnStampApprovedIfCanceledAsync()
        {
            // given
            using var cancellationTokenSource = new CancellationTokenSource();
            CancellationToken inputCancellationToken = cancellationTokenSource.Token;
            Approval someApproval = CreateRandomApproval();
            Stream someContent = CreateRandomStream();
            PdfStamp someStamp = CreateRandomStamp();
            var operationCanceledException = new OperationCanceledException();
            OperationCanceledException expectedException = operationCanceledException;

            this.signatureIdentityServiceMock.Setup(service =>
                service.RetrieveSignatureIdentityByIdAsync(
                    someApproval.SignatureIdentityId, inputCancellationToken))
                        .Callback(cancellationTokenSource.Cancel)
                        .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<Stream> stampApprovedPdfTask =
                this.stampingOrchestrationService.StampApprovedPdfAsync(
                    someApproval, someContent, someStamp, inputCancellationToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    stampApprovedPdfTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);

            this.signatureIdentityServiceMock.Verify(service =>
                service.RetrieveSignatureIdentityByIdAsync(
                    someApproval.SignatureIdentityId, inputCancellationToken),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnStampApprovedIfAlreadyCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);
            Approval someApproval = CreateRandomApproval();
            Stream someContent = CreateRandomStream();
            PdfStamp someStamp = CreateRandomStamp();

            // when
            ValueTask<Stream> stampApprovedPdfTask =
                this.stampingOrchestrationService.StampApprovedPdfAsync(
                    someApproval, someContent, someStamp, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                stampApprovedPdfTask.AsTask);

            VerifyNoOtherCalls();
        }
    }
}
