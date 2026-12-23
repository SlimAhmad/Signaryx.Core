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
        [Fact]
        public async Task ShouldThrowValidationExceptionOnCancelIfEveryoneSignedAsync()
        {
            // given
            SigningRequest signingRequest = CreateSigningRequest(signingOrders: 1);
            string reference = await SendAsync(signingRequest);
            this.docuSealServerBroker.SignAs(reference, signingRequest.Signers[0].ParticipantId);

            var expectedException = CreateValidationException(
                new InvalidDocuSealRequestException(
                    message: "Everyone already signed this submission."));

            // when
            Func<Task> action = async () =>
                await this.signingProvider.CancelSigningRequestAsync(Guid.NewGuid(), reference, TestToken);

            // then
            var actualException = await Assert.ThrowsAsync<SigningProviderValidationException>(action);
            actualException.SameExceptionAs(expectedException).Should().BeTrue();
        }
    }
}
