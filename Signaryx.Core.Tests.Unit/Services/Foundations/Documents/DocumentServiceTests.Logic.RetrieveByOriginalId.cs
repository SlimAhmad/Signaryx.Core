// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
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
        public async Task ShouldRetrieveDocumentsByOriginalDocumentIdAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid inputOriginalDocumentId = Guid.NewGuid();

            List<Document> randomDocuments =
            [
                CreateRandomDocument(GetRandomDateTimeOffset()),
                CreateRandomDocument(GetRandomDateTimeOffset())
            ];

            List<Document> selectedDocuments = randomDocuments;
            List<Document> expectedDocuments = selectedDocuments.DeepClone();

            this.storageBrokerMock.Setup(broker =>
                broker.SelectDocumentsByOriginalDocumentIdAsync(inputOriginalDocumentId, randomCancellationToken))
                    .ReturnsAsync(selectedDocuments);

            // when
            List<Document> actualDocuments =
                await this.documentService.RetrieveDocumentsByOriginalDocumentIdAsync(
                    inputOriginalDocumentId, randomCancellationToken);

            // then
            actualDocuments.Should().BeEquivalentTo(expectedDocuments);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectDocumentsByOriginalDocumentIdAsync(inputOriginalDocumentId, randomCancellationToken),
                    Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
