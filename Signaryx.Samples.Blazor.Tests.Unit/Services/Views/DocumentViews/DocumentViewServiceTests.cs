// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Samples.Blazor.Brokers.Signaryxes;
using Signaryx.Samples.Blazor.Models.Documents;
using Signaryx.Samples.Blazor.Models.Tenants;
using Signaryx.Samples.Blazor.Services.Views.DocumentViews;

namespace Signaryx.Samples.Blazor.Tests.Unit.Services.Views.DocumentViews
{
    public class DocumentViewServiceTests
    {
        [Fact]
        public async Task ShouldAddSampleDocumentAsync()
        {
            // given
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;
            var signaryxBrokerMock = new Mock<ISignaryxBroker>();
            var documentViewService = new DocumentViewService(signaryxBrokerMock.Object);

            var inputSampleDocument = new SampleDocument
            {
                Name = "Offer letter.pdf",
                Content = Guid.NewGuid().ToByteArray()
            };

            Document storedDocument = null;

            signaryxBrokerMock.Setup(broker =>
                broker.AddDocumentAsync(It.IsAny<Document>(), It.IsAny<Stream>(), cancellationToken))
                    .Returns((Document document, Stream _, CancellationToken _) =>
                    {
                        storedDocument = document;

                        return ValueTask.FromResult(document);
                    });

            // when
            Guid actualDocumentId =
                await documentViewService.AddSampleDocumentAsync(inputSampleDocument, cancellationToken);

            // then
            actualDocumentId.Should().Be(storedDocument.Id);
            storedDocument.OriginalDocumentId.Should().Be(storedDocument.Id);
            storedDocument.TenantId.Should().Be(SampleTenant.Id);
            storedDocument.Name.Should().Be(inputSampleDocument.Name);

            signaryxBrokerMock.Verify(broker =>
                broker.AddDocumentAsync(It.IsAny<Document>(), It.IsAny<Stream>(), cancellationToken),
                    Times.Once);

            signaryxBrokerMock.VerifyNoOtherCalls();
        }
    }
}
