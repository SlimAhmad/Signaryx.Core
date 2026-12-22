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
using Signaryx.Core.Models.Services.Foundations.SignatureFields;
using Signaryx.Core.Models.Services.Orchestrations.SignatureFields.Exceptions;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Services.Orchestrations.SignatureFields
{
    public partial class SignatureFieldOrchestrationServiceTests
    {
        [Theory]
        [MemberData(nameof(DependencyValidationExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyValidationExceptionOnStampIfDependencyIsInvalidAndLogItAsync(
            Xeption dependencyValidationException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            var someContent = new MemoryStream();
            List<SignatureField> someSignatureFields = CreateRandomSignatureFields();
            var sequence = new MockSequence();

            var expectedException =
                new SignatureFieldOrchestrationDependencyValidationException(
                    message: "Signature field orchestration dependency validation error occurred, "
                        + "fix the errors and try again.",
                    innerException: dependencyValidationException.InnerException as Xeption);

            this.pdfServiceMock.InSequence(sequence).Setup(service =>
                service.StampPdfAsync(
                    someContent, It.Is(SameStampAs(someSignatureFields[0])), randomCancellationToken))
                    .ThrowsAsync(dependencyValidationException);

            // when
            ValueTask<Stream> stampSignatureFieldsTask =
                this.signatureFieldOrchestrationService.StampSignatureFieldsAsync(
                    someContent, someSignatureFields, randomCancellationToken);

            SignatureFieldOrchestrationDependencyValidationException actualException =
                await Assert.ThrowsAsync<SignatureFieldOrchestrationDependencyValidationException>(
                    stampSignatureFieldsTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.pdfServiceMock.Verify(service =>
                service.StampPdfAsync(
                    someContent, It.Is(SameStampAs(someSignatureFields[0])), randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyExceptionOnStampIfDependencyErrorOccursAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            var someContent = new MemoryStream();
            List<SignatureField> someSignatureFields = CreateRandomSignatureFields();
            var sequence = new MockSequence();

            var expectedException =
                new SignatureFieldOrchestrationDependencyException(
                    message: "Signature field orchestration dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.pdfServiceMock.InSequence(sequence).Setup(service =>
                service.StampPdfAsync(
                    someContent, It.Is(SameStampAs(someSignatureFields[0])), randomCancellationToken))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<Stream> stampSignatureFieldsTask =
                this.signatureFieldOrchestrationService.StampSignatureFieldsAsync(
                    someContent, someSignatureFields, randomCancellationToken);

            SignatureFieldOrchestrationDependencyException actualException =
                await Assert.ThrowsAsync<SignatureFieldOrchestrationDependencyException>(
                    stampSignatureFieldsTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.pdfServiceMock.Verify(service =>
                service.StampPdfAsync(
                    someContent, It.Is(SameStampAs(someSignatureFields[0])), randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnStampIfExceptionOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            var someContent = new MemoryStream();
            List<SignatureField> someSignatureFields = CreateRandomSignatureFields();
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

            this.pdfServiceMock.InSequence(sequence).Setup(service =>
                service.StampPdfAsync(
                    someContent, It.Is(SameStampAs(someSignatureFields[0])), randomCancellationToken))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<Stream> stampSignatureFieldsTask =
                this.signatureFieldOrchestrationService.StampSignatureFieldsAsync(
                    someContent, someSignatureFields, randomCancellationToken);

            SignatureFieldOrchestrationServiceException actualException =
                await Assert.ThrowsAsync<SignatureFieldOrchestrationServiceException>(
                    stampSignatureFieldsTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.pdfServiceMock.Verify(service =>
                service.StampPdfAsync(
                    someContent, It.Is(SameStampAs(someSignatureFields[0])), randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRethrowOperationCanceledExceptionOnStampIfCanceledAsync()
        {
            // given
            using var cancellationTokenSource = new CancellationTokenSource();
            CancellationToken inputCancellationToken = cancellationTokenSource.Token;
            var someContent = new MemoryStream();
            List<SignatureField> someSignatureFields = CreateRandomSignatureFields();
            var sequence = new MockSequence();
            var operationCanceledException = new OperationCanceledException();
            OperationCanceledException expectedException = operationCanceledException;

            this.pdfServiceMock.InSequence(sequence).Setup(service =>
                service.StampPdfAsync(
                    someContent, It.Is(SameStampAs(someSignatureFields[0])), inputCancellationToken))
                    .Callback(cancellationTokenSource.Cancel)
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<Stream> stampSignatureFieldsTask =
                this.signatureFieldOrchestrationService.StampSignatureFieldsAsync(
                    someContent, someSignatureFields, inputCancellationToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    stampSignatureFieldsTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);

            this.pdfServiceMock.Verify(service =>
                service.StampPdfAsync(
                    someContent, It.Is(SameStampAs(someSignatureFields[0])), inputCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnStampIfAlreadyCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);
            var someContent = new MemoryStream();
            List<SignatureField> someSignatureFields = CreateRandomSignatureFields();
            var sequence = new MockSequence();

            // when
            ValueTask<Stream> stampSignatureFieldsTask =
                this.signatureFieldOrchestrationService.StampSignatureFieldsAsync(
                    someContent, someSignatureFields, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                stampSignatureFieldsTask.AsTask);

            VerifyNoOtherCalls();
        }
    }
}
