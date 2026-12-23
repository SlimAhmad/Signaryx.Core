// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.IO;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Samples.Api.Models.Services.Foundations.Documents.Exceptions;
using Xeptions;

namespace Signaryx.Samples.Api.Tests.Unit.Services.Foundations.Documents
{
    public partial class DocumentServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionIfInputIsNullAndLogItAsync()
        {
            // given . when . then
            await AssertValidationExceptionAsync(
                () => this.documentService.AddDocumentAsync(null, new MemoryStream(), TestToken).AsTask(),
                new NullDocumentException(message: "Document is null."));

            await AssertValidationExceptionAsync(
                () => this.documentService.AddDocumentAsync(new Document(), null, TestToken).AsTask(),
                new NullDocumentException(message: "Document content is null."));

            await AssertValidationExceptionAsync(
                () => this.documentService.RetrieveDocumentContentAsync(null, TestToken).AsTask(),
                new NullDocumentException(message: "Document is null."));

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionIfIdIsInvalidAndLogItAsync()
        {
            // given . when . then
            await AssertValidationExceptionAsync(
                () => this.documentService.AddSignedDocumentAsync(Guid.Empty, Guid.Empty, TestToken).AsTask(),
                CreateInvalidException(("tenantId", "Id is required"), ("signingSessionId", "Id is required")));

            VerifyNoOtherCalls();
        }

        private async Task AssertValidationExceptionAsync(Func<Task> action, Xeption expectedInnerException)
        {
            var expectedException =
                new DocumentValidationException(
                    message: "Document validation error occurred, fix the errors and try again.",
                    innerException: expectedInnerException);

            var actualException = await Assert.ThrowsAsync<DocumentValidationException>(action);
            actualException.SameExceptionAs(expectedException).Should().BeTrue();

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(actualException),
                    Times.Once);
        }

        private static InvalidDocumentException CreateInvalidException(params (string Key, string Value)[] errors)
        {
            var invalidException = new InvalidDocumentException(
                message: "Document request is invalid, fix the errors and try again.");

            foreach ((string key, string value) in errors)
            {
                invalidException.UpsertDataList(key, value);
            }

            return invalidException;
        }
    }
}
