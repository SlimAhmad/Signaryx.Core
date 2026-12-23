// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.IO;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Core.Models.Clients.Documents.Exceptions;
using Signaryx.Core.Models.Clients.ProviderSignings.Exceptions;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Samples.Api.Models.Services.Foundations.Documents.Exceptions;
using Xeptions;

namespace Signaryx.Samples.Api.Tests.Unit.Services.Foundations.Documents
{
    public partial class DocumentServiceTests
    {
        public static TheoryData<Xeption> DependencyValidationExceptions()
        {
            string exceptionMessage = Guid.NewGuid().ToString();
            var innerException = new Xeption(exceptionMessage);

            return new TheoryData<Xeption>
            {
                new DocumentClientValidationException(
                    message: exceptionMessage,
                    innerException: innerException),
                new ProviderSigningClientValidationException(
                    message: exceptionMessage,
                    innerException: innerException)
            };
        }

        public static TheoryData<Xeption> DependencyExceptions()
        {
            string exceptionMessage = Guid.NewGuid().ToString();
            var innerException = new Xeption(exceptionMessage);

            return new TheoryData<Xeption>
            {
                new DocumentClientDependencyException(
                    message: exceptionMessage,
                    innerException: innerException),
                new DocumentClientServiceException(
                    message: exceptionMessage,
                    innerException: innerException),
                new ProviderSigningClientDependencyException(
                    message: exceptionMessage,
                    innerException: innerException),
                new ProviderSigningClientServiceException(
                    message: exceptionMessage,
                    innerException: innerException)
            };
        }

        [Theory]
        [MemberData(nameof(DependencyValidationExceptions))]
        public async Task ShouldThrowDependencyValidationExceptionIfDependencyValidationErrorOccursAndLogItAsync(
            Xeption thrownException)
        {
            // given
            var expectedException =
                new DocumentDependencyValidationException(
                    message: "Document dependency validation error occurred, fix the errors and try again.",
                    innerException: thrownException.InnerException as Xeption);

            this.signaryxBrokerMock.Setup(broker =>
                broker.AddDocumentAsync(It.IsAny<Document>(), It.IsAny<Stream>(), TestToken))
                .ThrowsAsync(thrownException);

            // when
            var actualException = await Assert.ThrowsAsync<DocumentDependencyValidationException>(
                () => this.documentService.AddDocumentAsync(new Document(), new MemoryStream(), TestToken).AsTask());

            // then
            actualException.SameExceptionAs(expectedException).Should().BeTrue();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(actualException),
                    Times.Once);

            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions))]
        public async Task ShouldThrowDependencyExceptionIfDependencyErrorOccursAndLogItAsync(
            Xeption thrownException)
        {
            // given
            var expectedException =
                new DocumentDependencyException(
                    message: "Document dependency error occurred, contact support.",
                    innerException: thrownException.InnerException as Xeption);

            this.signaryxBrokerMock.Setup(broker =>
                broker.AddDocumentAsync(It.IsAny<Document>(), It.IsAny<Stream>(), TestToken))
                .ThrowsAsync(thrownException);

            // when
            var actualException = await Assert.ThrowsAsync<DocumentDependencyException>(
                () => this.documentService.AddDocumentAsync(new Document(), new MemoryStream(), TestToken).AsTask());

            // then
            actualException.SameExceptionAs(expectedException).Should().BeTrue();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(actualException),
                    Times.Once);

            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionIfServiceErrorOccursAndLogItAsync()
        {
            // given
            var thrownException = new Exception(Guid.NewGuid().ToString());

            var failedDocumentServiceException =
                new FailedDocumentServiceException(
                    message: "Failed document service error occurred, contact support.",
                    innerException: thrownException,
                    data: thrownException.Data);

            var expectedException =
                new DocumentServiceException(
                    message: "Document service error occurred, contact support.",
                    innerException: failedDocumentServiceException);

            this.signaryxBrokerMock.Setup(broker =>
                broker.AddDocumentAsync(It.IsAny<Document>(), It.IsAny<Stream>(), TestToken))
                .ThrowsAsync(thrownException);

            // when
            var actualException = await Assert.ThrowsAsync<DocumentServiceException>(
                () => this.documentService.AddDocumentAsync(new Document(), new MemoryStream(), TestToken).AsTask());

            // then
            actualException.SameExceptionAs(expectedException).Should().BeTrue();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(actualException),
                    Times.Once);

            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
