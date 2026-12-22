// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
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
        public async Task ShouldThrowValidationExceptionOnRetrieveIfTenantDoesNotMatchAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid otherTenantId = Guid.NewGuid();
            List<SignatureField> retrievedSignatureFields = CreateRandomSignatureFields();
            Guid someSigningSessionId = retrievedSignatureFields[0].SigningSessionId;

            var invalidSignatureFieldOrchestrationException =
                new InvalidSignatureFieldOrchestrationException(
                    message: "Signature fields are invalid, fix the errors and try again.");

            invalidSignatureFieldOrchestrationException.AddData(
                key: nameof(SignatureField.TenantId),
                values: "Does not match the signature fields");

            var sequence = new MockSequence();

            var expectedException =
                new SignatureFieldOrchestrationValidationException(
                    message: "Signature field orchestration validation error occurred, fix the errors and try again.",
                    innerException: invalidSignatureFieldOrchestrationException);

            this.signatureFieldServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSignatureFieldsBySigningSessionIdAsync(someSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedSignatureFields);

            // when
            ValueTask<List<SignatureField>> retrieveSignatureFieldsTask =
                this.signatureFieldOrchestrationService.RetrieveSignatureFieldsAsync(
                    otherTenantId, someSigningSessionId, randomCancellationToken);

            SignatureFieldOrchestrationValidationException actualException =
                await Assert.ThrowsAsync<SignatureFieldOrchestrationValidationException>(
                    retrieveSignatureFieldsTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signatureFieldServiceMock.Verify(service =>
                service.RetrieveSignatureFieldsBySigningSessionIdAsync(someSigningSessionId, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
