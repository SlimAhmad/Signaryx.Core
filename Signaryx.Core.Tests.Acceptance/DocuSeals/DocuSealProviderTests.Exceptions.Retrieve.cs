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
        public async Task ShouldThrowDependencyExceptionOnRetrieveIfStatusIsUnknownAsync()
        {
            // given
            string reference = await SendAsync(CreateSigningRequest(signingOrders: 1));
            this.docuSealServerBroker.SetStatus(reference, status: "something new");

            var expectedException = CreateDependencyException(
                new FailedDocuSealException(
                    message: "DocuSeal returned an unknown status."));

            // when
            Func<Task> action = async () =>
                await this.signingProvider.RetrieveSigningReportAsync(Guid.NewGuid(), reference, TestToken);

            // then
            var actualException = await Assert.ThrowsAsync<SigningProviderDependencyException>(action);
            actualException.SameExceptionAs(expectedException).Should().BeTrue();
        }
    }
}
