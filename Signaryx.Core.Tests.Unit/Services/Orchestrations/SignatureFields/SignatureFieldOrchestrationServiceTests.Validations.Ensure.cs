// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using Signaryx.Core.Models.Services.Foundations.SignatureFields;
using Signaryx.Core.Models.Services.Orchestrations.SignatureFields.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Orchestrations.SignatureFields
{
    public partial class SignatureFieldOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnEnsureIfSignatureFieldsAreNullAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someSigningSessionId = Guid.NewGuid();
            List<SignatureField> nullSignatureFields = null;

            var nullSignatureFieldOrchestrationException =
                new NullSignatureFieldOrchestrationException(
                    message: "Signature fields are null.");

            var expectedException =
                new SignatureFieldOrchestrationValidationException(
                    message: "Signature field orchestration validation error occurred, fix the errors and try again.",
                    innerException: nullSignatureFieldOrchestrationException);

            // when
            ValueTask<List<SignatureField>> ensureSignatureFieldsTask =
                this.signatureFieldOrchestrationService.EnsureSignatureFieldsAsync(
                    someSigningSessionId, nullSignatureFields, randomCancellationToken);

            SignatureFieldOrchestrationValidationException actualException =
                await Assert.ThrowsAsync<SignatureFieldOrchestrationValidationException>(
                    ensureSignatureFieldsTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DifferentSignatureFields), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowValidationExceptionOnEnsureIfSignatureFieldsDifferFromExistingAndLogItAsync(
            Action<List<SignatureField>> changeSignatureFields)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            List<SignatureField> someSignatureFields = CreateRandomSignatureFields();
            Guid someSigningSessionId = someSignatureFields[0].SigningSessionId;
            List<SignatureField> existingSignatureFields = someSignatureFields.DeepClone();
            changeSignatureFields(someSignatureFields);

            var invalidSignatureFieldOrchestrationException =
                new InvalidSignatureFieldOrchestrationException(
                    message: "Signature fields are invalid, fix the errors and try again.");

            invalidSignatureFieldOrchestrationException.AddData(
                key: "signatureFields",
                values: "Do not match the ones the session already has");

            var sequence = new MockSequence();

            var expectedException =
                new SignatureFieldOrchestrationValidationException(
                    message: "Signature field orchestration validation error occurred, fix the errors and try again.",
                    innerException: invalidSignatureFieldOrchestrationException);

            this.signatureFieldServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSignatureFieldsBySigningSessionIdAsync(someSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(existingSignatureFields);

            // when
            ValueTask<List<SignatureField>> ensureSignatureFieldsTask =
                this.signatureFieldOrchestrationService.EnsureSignatureFieldsAsync(
                    someSigningSessionId, someSignatureFields, randomCancellationToken);

            SignatureFieldOrchestrationValidationException actualException =
                await Assert.ThrowsAsync<SignatureFieldOrchestrationValidationException>(
                    ensureSignatureFieldsTask.AsTask);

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
