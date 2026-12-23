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
        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("../submitters")]
        [InlineData("-1")]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfReferenceIsInvalidAsync(string invalidReference)
        {
            // given
            var expectedException = CreateValidationException(
                new InvalidDocuSealRequestException(
                    message: "Reference is not a DocuSeal submission."));

            // when
            Func<Task> action = async () =>
                await this.signingProvider.RetrieveSigningReportAsync(Guid.NewGuid(), invalidReference, TestToken);

            // then
            var actualException = await Assert.ThrowsAsync<SigningProviderValidationException>(action);
            actualException.SameExceptionAs(expectedException).Should().BeTrue();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnRetrieveIfSigningRequestIsUnknownAsync()
        {
            // given
            var expectedException = CreateValidationException(
                new InvalidDocuSealRequestException(
                    message: "DocuSeal refused the request: {\"error\":\"Not found\"}"));

            // when
            Func<Task> action = async () =>
                await this.signingProvider.RetrieveSigningReportAsync(Guid.NewGuid(), reference: "1", TestToken);

            // then
            var actualException = await Assert.ThrowsAsync<SigningProviderValidationException>(action);
            actualException.SameExceptionAs(expectedException).Should().BeTrue();
        }
    }
}
