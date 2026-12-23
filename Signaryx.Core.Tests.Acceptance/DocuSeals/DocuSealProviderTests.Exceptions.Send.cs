// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Signaryx.Abstractions.SigningProviders.Exceptions;
using Signaryx.DocuSeal;
using Signaryx.DocuSeal.Models.Accounts;
using Signaryx.DocuSeal.Models.Exceptions;
using Xeptions;

namespace Signaryx.Core.Tests.Acceptance.DocuSeals
{
    public partial class DocuSealProviderTests
    {
        [Theory]
        [InlineData(HttpStatusCode.Unauthorized, 401)]
        [InlineData(HttpStatusCode.Redirect, 302)]
        [InlineData(HttpStatusCode.TooManyRequests, 429)]
        [InlineData(HttpStatusCode.InternalServerError, 500)]
        public async Task ShouldThrowDependencyExceptionOnSendIfDocuSealFailsAsync(
            HttpStatusCode statusCode,
            int expectedCode)
        {
            // given
            this.docuSealServerBroker.NextFailure = (statusCode, "secret details");

            var expectedException = CreateDependencyException(
                new FailedDocuSealException(
                    message: $"DocuSeal failed with status code {expectedCode}."));

            // when
            var actualException = await Assert.ThrowsAsync<SigningProviderDependencyException>(
                () => SendAsync(CreateSigningRequest(signingOrders: 1)));

            // then
            actualException.SameExceptionAs(expectedException).Should().BeTrue();
        }
    }
}
