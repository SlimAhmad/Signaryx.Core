// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using FluentAssertions;
using Signaryx.Abstractions.SigningProviders;
using Signaryx.Abstractions.SigningProviders.Exceptions;
using Signaryx.DocuSeal.Models.Exceptions;
using Xeptions;

namespace Signaryx.Core.Tests.Acceptance.DocuSeals
{
    public partial class DocuSealProviderTests
    {
        [Theory]
        [InlineData("[]", "DocuSeal did not return exactly one document.")]
        [InlineData(
            """[{"name":"a","url":"http://files.example.com/a.pdf"}]""",
            "DocuSeal returned an address that is not secure.")]
        public async Task ShouldThrowDependencyExceptionOnRetrieveSignedDocumentIfDocumentsAreInvalidAsync(
            string documents,
            string expectedMessage)
        {
            // given
            SigningRequest signingRequest = CreateSigningRequest(signingOrders: 1);
            string reference = await SendAsync(signingRequest);
            this.docuSealServerBroker.SignAs(reference, signingRequest.Signers[0].ParticipantId);
            this.docuSealServerBroker.SetDocuments(reference, documents);

            var expectedException = CreateDependencyException(
                new FailedDocuSealException(expectedMessage));

            // when
            Func<Task> action = async () =>
                await this.signingProvider.RetrieveSignedDocumentAsync(Guid.NewGuid(), reference, TestToken);

            // then
            var actualException = await Assert.ThrowsAsync<SigningProviderDependencyException>(action);
            actualException.SameExceptionAs(expectedException).Should().BeTrue();
        }
    }
}
