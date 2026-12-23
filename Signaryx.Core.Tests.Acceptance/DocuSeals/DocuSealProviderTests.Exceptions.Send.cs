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

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnSendIfTenantHasNoAccountAsync()
        {
            // given
            var provider = new DocuSealProvider((_, _) => ValueTask.FromResult<DocuSealAccount>(null));
            using var content = new MemoryStream(CreateRandomContent());

            var expectedException = CreateDependencyException(
                new InvalidDocuSealAccountException(
                    message: "DocuSeal API key is required."));

            // when
            var actualException = await Assert.ThrowsAsync<SigningProviderDependencyException>(
                () => provider.SendSigningRequestAsync(
                    CreateSigningRequest(signingOrders: 1), content, TestToken).AsTask());

            // then
            actualException.SameExceptionAs(expectedException).Should().BeTrue();
        }

        [Fact]
        public async Task ShouldThrowDependencyExceptionOnSendIfDocuSealCanNotBeReachedAsync()
        {
            // given
            var account = new DocuSealAccount { ApiKey = "key", ApiAddress = "http://127.0.0.1:1" };
            var provider = new DocuSealProvider(account);
            using var content = new MemoryStream(CreateRandomContent());

            // when
            var actualException = await Assert.ThrowsAsync<SigningProviderDependencyException>(
                () => provider.SendSigningRequestAsync(
                    CreateSigningRequest(signingOrders: 1), content, TestToken).AsTask());

            // then
            actualException.InnerException.Should().BeOfType<FailedDocuSealException>()
                .Which.InnerException.Should().BeOfType<HttpRequestException>();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnSendIfAlreadyCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);
            bool isAccountRetrieved = false;

            var provider = new DocuSealProvider((_, _) =>
            {
                isAccountRetrieved = true;

                return ValueTask.FromResult(this.docuSealServerBroker.Account);
            });

            using var content = new MemoryStream(CreateRandomContent());

            // when
            await Assert.ThrowsAnyAsync<OperationCanceledException>(
                () => provider.SendSigningRequestAsync(
                    CreateSigningRequest(signingOrders: 1), content, canceledToken).AsTask());

            // then
            isAccountRetrieved.Should().BeFalse();
        }
    }
}
