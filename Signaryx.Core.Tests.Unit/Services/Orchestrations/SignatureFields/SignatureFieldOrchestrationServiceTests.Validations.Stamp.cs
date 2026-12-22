// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.IO;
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
        public async Task ShouldThrowValidationExceptionOnStampIfContentIsNullAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            List<SignatureField> someSignatureFields = CreateRandomSignatureFields();
            Stream nullContent = null;

            var nullSignatureFieldOrchestrationException =
                new NullSignatureFieldOrchestrationException(
                    message: "PDF content is null.");

            var expectedException =
                new SignatureFieldOrchestrationValidationException(
                    message: "Signature field orchestration validation error occurred, fix the errors and try again.",
                    innerException: nullSignatureFieldOrchestrationException);

            // when
            ValueTask<Stream> stampSignatureFieldsTask =
                this.signatureFieldOrchestrationService.StampSignatureFieldsAsync(
                    nullContent, someSignatureFields, randomCancellationToken);

            SignatureFieldOrchestrationValidationException actualException =
                await Assert.ThrowsAsync<SignatureFieldOrchestrationValidationException>(
                    stampSignatureFieldsTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnStampIfSignatureFieldsAreNullAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            var someContent = new MemoryStream();
            List<SignatureField> nullSignatureFields = null;

            var nullSignatureFieldOrchestrationException =
                new NullSignatureFieldOrchestrationException(
                    message: "Signature fields are null.");

            var expectedException =
                new SignatureFieldOrchestrationValidationException(
                    message: "Signature field orchestration validation error occurred, fix the errors and try again.",
                    innerException: nullSignatureFieldOrchestrationException);

            // when
            ValueTask<Stream> stampSignatureFieldsTask =
                this.signatureFieldOrchestrationService.StampSignatureFieldsAsync(
                    someContent, nullSignatureFields, randomCancellationToken);

            SignatureFieldOrchestrationValidationException actualException =
                await Assert.ThrowsAsync<SignatureFieldOrchestrationValidationException>(
                    stampSignatureFieldsTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnStampIfThereAreNoSignatureFieldsAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            var someContent = new MemoryStream();
            List<SignatureField> noSignatureFields = [];

            var invalidSignatureFieldOrchestrationException =
                new InvalidSignatureFieldOrchestrationException(
                    message: "Signature fields are invalid, fix the errors and try again.");

            invalidSignatureFieldOrchestrationException.AddData(
                key: "signatureFields",
                values: "At least one is required");

            var expectedException =
                new SignatureFieldOrchestrationValidationException(
                    message: "Signature field orchestration validation error occurred, fix the errors and try again.",
                    innerException: invalidSignatureFieldOrchestrationException);

            // when
            ValueTask<Stream> stampSignatureFieldsTask =
                this.signatureFieldOrchestrationService.StampSignatureFieldsAsync(
                    someContent, noSignatureFields, randomCancellationToken);

            SignatureFieldOrchestrationValidationException actualException =
                await Assert.ThrowsAsync<SignatureFieldOrchestrationValidationException>(
                    stampSignatureFieldsTask.AsTask);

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
