// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using FluentAssertions;
using Signaryx.DocuSeal;
using Signaryx.DocuSeal.Models.Accounts;
using Signaryx.DocuSeal.Models.Exceptions;

namespace Signaryx.Core.Tests.Acceptance.DocuSeals
{
    public partial class DocuSealProviderTests
    {
        [Theory]
        [InlineData(null, "https://api.docuseal.com", "DocuSeal API key is required.")]
        [InlineData(" ", "https://api.docuseal.com", "DocuSeal API key is required.")]
        [InlineData("key", null, "DocuSeal API address must start with https.")]
        [InlineData("key", "api.docuseal.com", "DocuSeal API address must start with https.")]
        [InlineData("key", "http://sign.example.com/api", "DocuSeal API address must start with https.")]
        public void ShouldThrowInvalidDocuSealAccountExceptionIfAccountIsInvalid(
            string invalidApiKey,
            string invalidApiAddress,
            string expectedMessage)
        {
            // given
            var invalidAccount = new DocuSealAccount
            {
                ApiKey = invalidApiKey,
                ApiAddress = invalidApiAddress
            };

            // when
            Action action = () => _ = new DocuSealProvider(invalidAccount);

            // then
            action.Should().Throw<InvalidDocuSealAccountException>().WithMessage(expectedMessage);
        }
    }
}
