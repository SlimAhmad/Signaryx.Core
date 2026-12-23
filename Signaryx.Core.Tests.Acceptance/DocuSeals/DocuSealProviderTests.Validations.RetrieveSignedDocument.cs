// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using FluentAssertions;
using Signaryx.Abstractions.SigningProviders.Exceptions;
using Signaryx.DocuSeal.Models.Exceptions;
using Xeptions;

namespace Signaryx.Core.Tests.Acceptance.DocuSeals
{
    public partial class DocuSealProviderTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveSignedDocumentIfNotCompletedAsync()
        {
            // given
            string reference = await SendAsync(CreateSigningRequest(signingOrders: 1));

            var expectedException = CreateValidationException(
                new InvalidDocuSealRequestException(
                    message: "Submission is not completed yet."));

            // when
            Func<Task> action = async () =>
                await this.signingProvider.RetrieveSignedDocumentAsync(Guid.NewGuid(), reference, TestToken);

            // then
            var actualException = await Assert.ThrowsAsync<SigningProviderValidationException>(action);
            actualException.SameExceptionAs(expectedException).Should().BeTrue();
        }
    }
}
