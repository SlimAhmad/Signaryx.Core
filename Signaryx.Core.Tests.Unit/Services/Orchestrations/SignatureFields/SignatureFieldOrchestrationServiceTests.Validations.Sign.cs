// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Core.Models.Services.Foundations.SignatureFields;
using Signaryx.Core.Models.Services.Orchestrations.SignatureFields.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Orchestrations.SignatureFields
{
    public partial class SignatureFieldOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnSignIfSignatureFieldsAreNullAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            List<SignatureField> nullSignatureFields = null;

            var nullSignatureFieldOrchestrationException =
                new NullSignatureFieldOrchestrationException(
                    message: "Signature fields are null.");

            var expectedException =
                new SignatureFieldOrchestrationValidationException(
                    message: "Signature field orchestration validation error occurred, fix the errors and try again.",
                    innerException: nullSignatureFieldOrchestrationException);

            // when
            ValueTask<List<SignatureField>> signSignatureFieldsTask =
                this.signatureFieldOrchestrationService.SignSignatureFieldsAsync(
                    nullSignatureFields, randomCancellationToken);

            SignatureFieldOrchestrationValidationException actualException =
                await Assert.ThrowsAsync<SignatureFieldOrchestrationValidationException>(
                    signSignatureFieldsTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
