// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Foundations.Documents.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.Documents
{
    public partial class DocumentServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnAddIfDocumentIsNullAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Document nullDocument = null;

            var nullDocumentException =
                new NullDocumentException(
                    message: "Document is null.");

            var expectedDocumentValidationException =
                new DocumentValidationException(
                    message: "Document validation error occurred, fix the errors and try again.",
                    innerException: nullDocumentException);

            // when
            ValueTask<Document> addDocumentTask =
                this.documentService.AddDocumentAsync(
                    nullDocument, randomCancellationToken);

            DocumentValidationException actualDocumentValidationException =
                await Assert.ThrowsAsync<DocumentValidationException>(
                    addDocumentTask.AsTask);

            // then
            actualDocumentValidationException.Should()
                .BeEquivalentTo(expectedDocumentValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedDocumentValidationException))),
                        Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertDocumentAsync(
                    It.IsAny<Document>(), It.IsAny<CancellationToken>()),
                        Times.Never);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public async Task ShouldThrowValidationExceptionOnAddIfDocumentIsInvalidAndLogItAsync(string invalidText)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            var invalidDocument = new Document
            {
                Name = invalidText,
                ContentType = invalidText,
                FileReference = invalidText,
                Hash = invalidText
            };

            var invalidDocumentException =
                new InvalidDocumentException(
                    message: "Document is invalid, fix the errors and try again.");

            invalidDocumentException.AddData(
                key: nameof(Document.Id),
                values: "Required");

            invalidDocumentException.AddData(
                key: nameof(Document.TenantId),
                values: "Required");

            invalidDocumentException.AddData(
                key: nameof(Document.OriginalDocumentId),
                values: "Required");

            invalidDocumentException.AddData(
                key: nameof(Document.Version),
                values: "Must be 1 or higher");

            invalidDocumentException.AddData(
                key: nameof(Document.Name),
                values: "Required");

            invalidDocumentException.AddData(
                key: nameof(Document.ContentType),
                values: "Required");

            invalidDocumentException.AddData(
                key: nameof(Document.FileReference),
                values: "Required");

            invalidDocumentException.AddData(
                key: nameof(Document.Hash),
                values: "Must be a lowercase SHA-256 hash");

            invalidDocumentException.AddData(
                key: nameof(Document.Size),
                values: "Must be greater than 0");

            invalidDocumentException.AddData(
                key: nameof(Document.CreatedDate),
                values: "Required");

            var expectedDocumentValidationException =
                new DocumentValidationException(
                    message: "Document validation error occurred, fix the errors and try again.",
                    innerException: invalidDocumentException);

            // when
            ValueTask<Document> addDocumentTask =
                this.documentService.AddDocumentAsync(
                    invalidDocument, randomCancellationToken);

            DocumentValidationException actualDocumentValidationException =
                await Assert.ThrowsAsync<DocumentValidationException>(
                    addDocumentTask.AsTask);

            // then
            actualDocumentValidationException.Should()
                .BeEquivalentTo(expectedDocumentValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedDocumentValidationException))),
                        Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertDocumentAsync(
                    It.IsAny<Document>(), It.IsAny<CancellationToken>()),
                        Times.Never);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnAddIfDocumentTextIsTooLongAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Document invalidDocument = CreateRandomDocument(GetRandomDateTimeOffset());
            invalidDocument.Name = GetRandomStringWithLengthOf(256);
            invalidDocument.ContentType = GetRandomStringWithLengthOf(256);
            invalidDocument.FileReference = GetRandomStringWithLengthOf(1025);

            var invalidDocumentException =
                new InvalidDocumentException(
                    message: "Document is invalid, fix the errors and try again.");

            invalidDocumentException.AddData(
                key: nameof(Document.Name),
                values: "Must be 255 characters or fewer");

            invalidDocumentException.AddData(
                key: nameof(Document.ContentType),
                values: "Must be 255 characters or fewer");

            invalidDocumentException.AddData(
                key: nameof(Document.FileReference),
                values: "Must be 1024 characters or fewer");

            var expectedDocumentValidationException =
                new DocumentValidationException(
                    message: "Document validation error occurred, fix the errors and try again.",
                    innerException: invalidDocumentException);

            // when
            ValueTask<Document> addDocumentTask =
                this.documentService.AddDocumentAsync(
                    invalidDocument, randomCancellationToken);

            DocumentValidationException actualDocumentValidationException =
                await Assert.ThrowsAsync<DocumentValidationException>(
                    addDocumentTask.AsTask);

            // then
            actualDocumentValidationException.Should()
                .BeEquivalentTo(expectedDocumentValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedDocumentValidationException))),
                        Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertDocumentAsync(
                    It.IsAny<Document>(), It.IsAny<CancellationToken>()),
                        Times.Never);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(1, false)]
        [InlineData(2, true)]
        public async Task ShouldThrowValidationExceptionOnAddIfVersionDoesNotMatchOriginalAndLogItAsync(
            int invalidVersion,
            bool isOriginal)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Document invalidDocument = CreateRandomDocument(GetRandomDateTimeOffset());
            invalidDocument.Version = invalidVersion;

            invalidDocument.OriginalDocumentId =
                isOriginal ? invalidDocument.Id : Guid.NewGuid();

            var invalidDocumentException =
                new InvalidDocumentException(
                    message: "Document is invalid, fix the errors and try again.");

            invalidDocumentException.AddData(
                key: nameof(Document.OriginalDocumentId),
                values: "Must match Id for version 1 only");

            var expectedDocumentValidationException =
                new DocumentValidationException(
                    message: "Document validation error occurred, fix the errors and try again.",
                    innerException: invalidDocumentException);

            // when
            ValueTask<Document> addDocumentTask =
                this.documentService.AddDocumentAsync(
                    invalidDocument, randomCancellationToken);

            DocumentValidationException actualDocumentValidationException =
                await Assert.ThrowsAsync<DocumentValidationException>(
                    addDocumentTask.AsTask);

            // then
            actualDocumentValidationException.Should()
                .BeEquivalentTo(expectedDocumentValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedDocumentValidationException))),
                        Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertDocumentAsync(
                    It.IsAny<Document>(), It.IsAny<CancellationToken>()),
                        Times.Never);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(-61)]
        [InlineData(61)]
        public async Task ShouldThrowValidationExceptionOnAddIfCreatedDateIsNotRecentAndLogItAsync(int secondsFromNow)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            DateTimeOffset invalidDate = randomDateTimeOffset.AddSeconds(secondsFromNow);
            Document invalidDocument = CreateRandomDocument(invalidDate);

            var invalidDocumentException =
                new InvalidDocumentException(
                    message: "Document is invalid, fix the errors and try again.");

            invalidDocumentException.AddData(
                key: nameof(Document.CreatedDate),
                values: "Date is not recent");

            var expectedDocumentValidationException =
                new DocumentValidationException(
                    message: "Document validation error occurred, fix the errors and try again.",
                    innerException: invalidDocumentException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            // when
            ValueTask<Document> addDocumentTask =
                this.documentService.AddDocumentAsync(
                    invalidDocument, randomCancellationToken);

            DocumentValidationException actualDocumentValidationException =
                await Assert.ThrowsAsync<DocumentValidationException>(
                    addDocumentTask.AsTask);

            // then
            actualDocumentValidationException.Should()
                .BeEquivalentTo(expectedDocumentValidationException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedDocumentValidationException))),
                        Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertDocumentAsync(
                    It.IsAny<Document>(), It.IsAny<CancellationToken>()),
                        Times.Never);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
        }
    }
}
