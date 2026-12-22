// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using Signaryx.Core.Models.Services.Foundations.Documents;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.Documents
{
    public partial class DocumentServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveDocumentByIdAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            Document randomDocument = CreateRandomDocument(randomDateTimeOffset);
            Guid inputDocumentId = randomDocument.Id;
            Document selectedDocument = randomDocument;
            Document expectedDocument = selectedDocument.DeepClone();

            this.storageBrokerMock.Setup(broker =>
                broker.SelectDocumentByIdAsync(inputDocumentId, randomCancellationToken))
                    .ReturnsAsync(selectedDocument);

            // when
            Document actualDocument =
                await this.documentService.RetrieveDocumentByIdAsync(
                    inputDocumentId, randomCancellationToken);

            // then
            actualDocument.Should().BeEquivalentTo(expectedDocument);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectDocumentByIdAsync(inputDocumentId, randomCancellationToken),
                    Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
