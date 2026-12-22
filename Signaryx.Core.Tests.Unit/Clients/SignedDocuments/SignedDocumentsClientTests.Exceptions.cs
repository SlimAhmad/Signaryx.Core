// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Core.Models.Clients.SignedDocuments.Exceptions;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Clients.SignedDocuments
{
    public partial class SignedDocumentsClientTests
    {
        [Theory]
        [MemberData(nameof(ValidationExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowValidationExceptionOnCreateIfRequestIsInvalidAsync(
            Xeption validationException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someTenantId = Guid.NewGuid();
            Guid someSigningSessionId = Guid.NewGuid();

            var expectedException =
                new SignedDocumentClientValidationException(
                    message: "Signed document client validation error occurred, fix the errors and try again.",
                    innerException: validationException.InnerException as Xeption);

            this.signingCompletionCoordinationServiceMock.Setup(service =>
                service.CreateSignedDocumentAsync(
                    someTenantId, someSigningSessionId, randomCancellationToken))
                        .ThrowsAsync(validationException);

            // when
            ValueTask<Document> createSignedDocumentTask =
                this.signedDocumentsClient.CreateSignedDocumentAsync(
                    someTenantId, someSigningSessionId, randomCancellationToken);

            SignedDocumentClientValidationException actualException =
                await Assert.ThrowsAsync<SignedDocumentClientValidationException>(
                    createSignedDocumentTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedException);
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyExceptionOnCreateIfDependencyErrorOccursAsync(
            Xeption dependencyException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someTenantId = Guid.NewGuid();
            Guid someSigningSessionId = Guid.NewGuid();

            var expectedException =
                new SignedDocumentClientDependencyException(
                    message: "Signed document client dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.signingCompletionCoordinationServiceMock.Setup(service =>
                service.CreateSignedDocumentAsync(
                    someTenantId, someSigningSessionId, randomCancellationToken))
                        .ThrowsAsync(dependencyException);

            // when
            ValueTask<Document> createSignedDocumentTask =
                this.signedDocumentsClient.CreateSignedDocumentAsync(
                    someTenantId, someSigningSessionId, randomCancellationToken);

            SignedDocumentClientDependencyException actualException =
                await Assert.ThrowsAsync<SignedDocumentClientDependencyException>(
                    createSignedDocumentTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedException);
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnCreateIfExceptionOccursAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someTenantId = Guid.NewGuid();
            Guid someSigningSessionId = Guid.NewGuid();
            var serviceException = new Exception(message: GetRandomString());

            var failedSignedDocumentClientServiceException =
                new FailedSignedDocumentClientServiceException(
                    message: "Failed signed document client service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedException =
                new SignedDocumentClientServiceException(
                    message: "Signed document client service error occurred, contact support.",
                    innerException: failedSignedDocumentClientServiceException);

            this.signingCompletionCoordinationServiceMock.Setup(service =>
                service.CreateSignedDocumentAsync(
                    someTenantId, someSigningSessionId, randomCancellationToken))
                        .ThrowsAsync(serviceException);

            // when
            ValueTask<Document> createSignedDocumentTask =
                this.signedDocumentsClient.CreateSignedDocumentAsync(
                    someTenantId, someSigningSessionId, randomCancellationToken);

            SignedDocumentClientServiceException actualException =
                await Assert.ThrowsAsync<SignedDocumentClientServiceException>(
                    createSignedDocumentTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedException);
        }

        [Fact]
        public async Task ShouldRethrowOperationCanceledExceptionOnCreateIfCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);
            Guid someTenantId = Guid.NewGuid();
            Guid someSigningSessionId = Guid.NewGuid();
            var expectedException = new OperationCanceledException();

            this.signingCompletionCoordinationServiceMock.Setup(service =>
                service.CreateSignedDocumentAsync(
                    someTenantId, someSigningSessionId, canceledToken))
                        .ThrowsAsync(expectedException);

            // when
            ValueTask<Document> createSignedDocumentTask =
                this.signedDocumentsClient.CreateSignedDocumentAsync(
                    someTenantId, someSigningSessionId, canceledToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    createSignedDocumentTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);
        }
    }
}
