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
using Signaryx.Abstractions.Pdfs;
using Signaryx.Core.Models.Services.Coordinations.SigningCompletions.Exceptions;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Services.Coordinations.SigningCompletions
{
    public partial class SigningCompletionCoordinationServiceTests
    {
        [Theory]
        [MemberData(nameof(DependencyValidationExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyValidationExceptionOnCheckIfDependencyIsInvalidAndLogItAsync(
            Xeption dependencyValidationException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someTenantId = Guid.NewGuid();
            Guid someDocumentId = Guid.NewGuid();
            var sequence = new MockSequence();

            var expectedException =
                new SigningCompletionCoordinationDependencyValidationException(
                    message: "Signing completion coordination dependency validation error occurred, "
                        + "fix the errors and try again.",
                    innerException: dependencyValidationException.InnerException as Xeption);

            this.documentOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveDocumentByIdAsync(someDocumentId, randomCancellationToken))
                    .ThrowsAsync(dependencyValidationException);

            // when
            ValueTask<List<PdfSignature>> checkDocumentSignaturesTask =
                this.signingCompletionCoordinationService.CheckDocumentSignaturesAsync(
                    someTenantId, someDocumentId, randomCancellationToken);

            SigningCompletionCoordinationDependencyValidationException actualException =
                await Assert.ThrowsAsync<SigningCompletionCoordinationDependencyValidationException>(
                    checkDocumentSignaturesTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.documentOrchestrationServiceMock.Verify(service =>
                service.RetrieveDocumentByIdAsync(someDocumentId, randomCancellationToken),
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

            Guid someTenantId = Guid.NewGuid();
            Guid someDocumentId = Guid.NewGuid();
            var sequence = new MockSequence();

            var expectedException =
                new SigningCompletionCoordinationDependencyException(
                    message: "Signing completion coordination dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.documentOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveDocumentByIdAsync(someDocumentId, randomCancellationToken))
                    .ThrowsAsync(dependencyException);

            // when
            ValueTask<List<PdfSignature>> checkDocumentSignaturesTask =
                this.signingCompletionCoordinationService.CheckDocumentSignaturesAsync(
                    someTenantId, someDocumentId, randomCancellationToken);

            SigningCompletionCoordinationDependencyException actualException =
                await Assert.ThrowsAsync<SigningCompletionCoordinationDependencyException>(
                    checkDocumentSignaturesTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.documentOrchestrationServiceMock.Verify(service =>
                service.RetrieveDocumentByIdAsync(someDocumentId, randomCancellationToken),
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

            Guid someTenantId = Guid.NewGuid();
            Guid someDocumentId = Guid.NewGuid();
            var sequence = new MockSequence();
            var serviceException = new Exception(message: GetRandomString());
            serviceException.Data.Add("ErrorCode", new List<string> { "ServiceException" });

            var failedSigningCompletionCoordinationServiceException =
                new FailedSigningCompletionCoordinationServiceException(
                    message: "Failed signing completion coordination service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedException =
                new SigningCompletionCoordinationServiceException(
                    message: "Signing completion coordination service error occurred, contact support.",
                    innerException: failedSigningCompletionCoordinationServiceException);

            this.documentOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveDocumentByIdAsync(someDocumentId, randomCancellationToken))
                    .ThrowsAsync(serviceException);

            // when
            ValueTask<List<PdfSignature>> checkDocumentSignaturesTask =
                this.signingCompletionCoordinationService.CheckDocumentSignaturesAsync(
                    someTenantId, someDocumentId, randomCancellationToken);

            SigningCompletionCoordinationServiceException actualException =
                await Assert.ThrowsAsync<SigningCompletionCoordinationServiceException>(
                    checkDocumentSignaturesTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.documentOrchestrationServiceMock.Verify(service =>
                service.RetrieveDocumentByIdAsync(someDocumentId, randomCancellationToken),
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
            Guid someTenantId = Guid.NewGuid();
            Guid someDocumentId = Guid.NewGuid();
            var sequence = new MockSequence();
            var operationCanceledException = new OperationCanceledException();
            OperationCanceledException expectedException = operationCanceledException;

            this.documentOrchestrationServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveDocumentByIdAsync(someDocumentId, inputCancellationToken))
                    .Callback(cancellationTokenSource.Cancel)
                    .ThrowsAsync(operationCanceledException);

            // when
            ValueTask<List<PdfSignature>> checkDocumentSignaturesTask =
                this.signingCompletionCoordinationService.CheckDocumentSignaturesAsync(
                    someTenantId, someDocumentId, inputCancellationToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    checkDocumentSignaturesTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);

            this.documentOrchestrationServiceMock.Verify(service =>
                service.RetrieveDocumentByIdAsync(someDocumentId, inputCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnCheckIfAlreadyCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);
            Guid someTenantId = Guid.NewGuid();
            Guid someDocumentId = Guid.NewGuid();
            var sequence = new MockSequence();

            // when
            ValueTask<List<PdfSignature>> checkDocumentSignaturesTask =
                this.signingCompletionCoordinationService.CheckDocumentSignaturesAsync(
                    someTenantId, someDocumentId, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                checkDocumentSignaturesTask.AsTask);

            VerifyNoOtherCalls();
        }
    }
}
