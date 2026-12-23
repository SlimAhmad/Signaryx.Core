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
using Signaryx.Core.Models.Services.Foundations.SigningCodes;
using Signaryx.Core.Models.Services.Orchestrations.SigningCodes.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Orchestrations.SigningCodes
{
    public partial class SigningCodeOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnConfirmIfCodeIsWrongAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            Guid someParticipantId = Guid.NewGuid();
            string wrongCode = GetRandomString();
            SigningCode olderSigningCode = CreateSigningCode(randomDateTimeOffset.AddMinutes(-9));
            SigningCode latestSigningCode = CreateSigningCode(randomDateTimeOffset.AddMinutes(-5));
            latestSigningCode.FailedAttempts = 4;
            List<SigningCode> retrievedSigningCodes = [latestSigningCode, olderSigningCode];
            SigningCode attemptedSigningCode = latestSigningCode.DeepClone();
            attemptedSigningCode.FailedAttempts = 5;
            attemptedSigningCode.AttemptedDate = randomDateTimeOffset;

            var invalidSigningCodeOrchestrationException =
                new InvalidSigningCodeOrchestrationException(
                    message: "Signing code is invalid, fix the errors and try again.");

            invalidSigningCodeOrchestrationException.AddData(
                key: "code",
                values: "Code is wrong");

            var sequence = new MockSequence();

            var expectedException =
                new SigningCodeOrchestrationValidationException(
                    message: "Signing code orchestration validation error occurred, fix the errors and try again.",
                    innerException: invalidSigningCodeOrchestrationException);

            this.signingCodeServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSigningCodesByParticipantIdAsync(someParticipantId, randomCancellationToken))
                    .ReturnsAsync(retrievedSigningCodes);

            this.dateTimeBrokerMock.InSequence(sequence).Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.codeServiceMock.InSequence(sequence).Setup(service =>
                service.VerifyCodeAsync(wrongCode, latestSigningCode.Hash, randomCancellationToken))
                    .ReturnsAsync(false);

            this.signingCodeServiceMock.InSequence(sequence).Setup(service =>
                service.ModifySigningCodeAsync(
                    It.Is(SameSigningCodeAs(attemptedSigningCode)), randomCancellationToken))
                    .ReturnsAsync(attemptedSigningCode);

            // when
            ValueTask<SigningCode> confirmSigningCodeTask =
                this.signingCodeOrchestrationService.ConfirmSigningCodeAsync(
                    someParticipantId, wrongCode, randomCancellationToken);

            SigningCodeOrchestrationValidationException actualException =
                await Assert.ThrowsAsync<SigningCodeOrchestrationValidationException>(
                    confirmSigningCodeTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingCodeServiceMock.Verify(service =>
                service.RetrieveSigningCodesByParticipantIdAsync(someParticipantId, randomCancellationToken),
                    Times.Once);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.codeServiceMock.Verify(service =>
                service.VerifyCodeAsync(wrongCode, latestSigningCode.Hash, randomCancellationToken),
                    Times.Once);

            this.signingCodeServiceMock.Verify(service =>
                service.ModifySigningCodeAsync(
                    It.Is(SameSigningCodeAs(attemptedSigningCode)), randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public async Task ShouldThrowValidationExceptionOnConfirmIfInputIsInvalidAndLogItAsync(string invalidCode)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid invalidParticipantId = Guid.Empty;

            var invalidSigningCodeOrchestrationException =
                new InvalidSigningCodeOrchestrationException(
                    message: "Signing code is invalid, fix the errors and try again.");

            invalidSigningCodeOrchestrationException.AddData(
                key: nameof(SigningCode.ParticipantId),
                values: "Required");

            invalidSigningCodeOrchestrationException.AddData(
                key: "code",
                values: "Required");

            var expectedException =
                new SigningCodeOrchestrationValidationException(
                    message: "Signing code orchestration validation error occurred, fix the errors and try again.",
                    innerException: invalidSigningCodeOrchestrationException);

            // when
            ValueTask<SigningCode> confirmSigningCodeTask =
                this.signingCodeOrchestrationService.ConfirmSigningCodeAsync(
                    invalidParticipantId, invalidCode, randomCancellationToken);

            SigningCodeOrchestrationValidationException actualException =
                await Assert.ThrowsAsync<SigningCodeOrchestrationValidationException>(
                    confirmSigningCodeTask.AsTask);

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
        public async Task ShouldThrowValidationExceptionOnConfirmIfNoCodeWasSentAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            Guid someParticipantId = Guid.NewGuid();
            string someCode = GetRandomString();
            List<SigningCode> retrievedSigningCodes = [];

            var invalidSigningCodeOrchestrationException =
                new InvalidSigningCodeOrchestrationException(
                    message: "Signing code is invalid, fix the errors and try again.");

            invalidSigningCodeOrchestrationException.AddData(
                key: "code",
                values: "Ask for a new code");

            var sequence = new MockSequence();

            var expectedException =
                new SigningCodeOrchestrationValidationException(
                    message: "Signing code orchestration validation error occurred, fix the errors and try again.",
                    innerException: invalidSigningCodeOrchestrationException);

            this.signingCodeServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSigningCodesByParticipantIdAsync(someParticipantId, randomCancellationToken))
                    .ReturnsAsync(retrievedSigningCodes);

            this.dateTimeBrokerMock.InSequence(sequence).Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            // when
            ValueTask<SigningCode> confirmSigningCodeTask =
                this.signingCodeOrchestrationService.ConfirmSigningCodeAsync(
                    someParticipantId, someCode, randomCancellationToken);

            SigningCodeOrchestrationValidationException actualException =
                await Assert.ThrowsAsync<SigningCodeOrchestrationValidationException>(
                    confirmSigningCodeTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingCodeServiceMock.Verify(service =>
                service.RetrieveSigningCodesByParticipantIdAsync(someParticipantId, randomCancellationToken),
                    Times.Once);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnConfirmIfCodeIsAlreadyUsedAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            Guid someParticipantId = Guid.NewGuid();
            string someCode = GetRandomString();
            SigningCode invalidSigningCode = CreateSigningCode(randomDateTimeOffset.AddMinutes(-5));
            invalidSigningCode.Status = SigningCodeStatus.Used;
            SigningCode olderSigningCode = CreateSigningCode(randomDateTimeOffset.AddMinutes(-9));
            List<SigningCode> retrievedSigningCodes = [olderSigningCode, invalidSigningCode];

            var invalidSigningCodeOrchestrationException =
                new InvalidSigningCodeOrchestrationException(
                    message: "Signing code is invalid, fix the errors and try again.");

            invalidSigningCodeOrchestrationException.AddData(
                key: "code",
                values: "Ask for a new code");

            var sequence = new MockSequence();

            var expectedException =
                new SigningCodeOrchestrationValidationException(
                    message: "Signing code orchestration validation error occurred, fix the errors and try again.",
                    innerException: invalidSigningCodeOrchestrationException);

            this.signingCodeServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSigningCodesByParticipantIdAsync(someParticipantId, randomCancellationToken))
                    .ReturnsAsync(retrievedSigningCodes);

            this.dateTimeBrokerMock.InSequence(sequence).Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            // when
            ValueTask<SigningCode> confirmSigningCodeTask =
                this.signingCodeOrchestrationService.ConfirmSigningCodeAsync(
                    someParticipantId, someCode, randomCancellationToken);

            SigningCodeOrchestrationValidationException actualException =
                await Assert.ThrowsAsync<SigningCodeOrchestrationValidationException>(
                    confirmSigningCodeTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingCodeServiceMock.Verify(service =>
                service.RetrieveSigningCodesByParticipantIdAsync(someParticipantId, randomCancellationToken),
                    Times.Once);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnConfirmIfCodeIsExpiredAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            Guid someParticipantId = Guid.NewGuid();
            string someCode = GetRandomString();
            SigningCode invalidSigningCode = CreateSigningCode(randomDateTimeOffset.AddMinutes(-5));
            invalidSigningCode.ExpirationDate = randomDateTimeOffset;
            SigningCode olderSigningCode = CreateSigningCode(randomDateTimeOffset.AddMinutes(-9));
            List<SigningCode> retrievedSigningCodes = [olderSigningCode, invalidSigningCode];

            var invalidSigningCodeOrchestrationException =
                new InvalidSigningCodeOrchestrationException(
                    message: "Signing code is invalid, fix the errors and try again.");

            invalidSigningCodeOrchestrationException.AddData(
                key: "code",
                values: "Ask for a new code");

            var sequence = new MockSequence();

            var expectedException =
                new SigningCodeOrchestrationValidationException(
                    message: "Signing code orchestration validation error occurred, fix the errors and try again.",
                    innerException: invalidSigningCodeOrchestrationException);

            this.signingCodeServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSigningCodesByParticipantIdAsync(someParticipantId, randomCancellationToken))
                    .ReturnsAsync(retrievedSigningCodes);

            this.dateTimeBrokerMock.InSequence(sequence).Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            // when
            ValueTask<SigningCode> confirmSigningCodeTask =
                this.signingCodeOrchestrationService.ConfirmSigningCodeAsync(
                    someParticipantId, someCode, randomCancellationToken);

            SigningCodeOrchestrationValidationException actualException =
                await Assert.ThrowsAsync<SigningCodeOrchestrationValidationException>(
                    confirmSigningCodeTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingCodeServiceMock.Verify(service =>
                service.RetrieveSigningCodesByParticipantIdAsync(someParticipantId, randomCancellationToken),
                    Times.Once);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnConfirmIfCodeHasTooManyAttemptsAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            Guid someParticipantId = Guid.NewGuid();
            string someCode = GetRandomString();
            SigningCode invalidSigningCode = CreateSigningCode(randomDateTimeOffset.AddMinutes(-5));
            invalidSigningCode.FailedAttempts = 5;
            SigningCode olderSigningCode = CreateSigningCode(randomDateTimeOffset.AddMinutes(-9));
            List<SigningCode> retrievedSigningCodes = [olderSigningCode, invalidSigningCode];

            var invalidSigningCodeOrchestrationException =
                new InvalidSigningCodeOrchestrationException(
                    message: "Signing code is invalid, fix the errors and try again.");

            invalidSigningCodeOrchestrationException.AddData(
                key: "code",
                values: "Ask for a new code");

            var sequence = new MockSequence();

            var expectedException =
                new SigningCodeOrchestrationValidationException(
                    message: "Signing code orchestration validation error occurred, fix the errors and try again.",
                    innerException: invalidSigningCodeOrchestrationException);

            this.signingCodeServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSigningCodesByParticipantIdAsync(someParticipantId, randomCancellationToken))
                    .ReturnsAsync(retrievedSigningCodes);

            this.dateTimeBrokerMock.InSequence(sequence).Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            // when
            ValueTask<SigningCode> confirmSigningCodeTask =
                this.signingCodeOrchestrationService.ConfirmSigningCodeAsync(
                    someParticipantId, someCode, randomCancellationToken);

            SigningCodeOrchestrationValidationException actualException =
                await Assert.ThrowsAsync<SigningCodeOrchestrationValidationException>(
                    confirmSigningCodeTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingCodeServiceMock.Verify(service =>
                service.RetrieveSigningCodesByParticipantIdAsync(someParticipantId, randomCancellationToken),
                    Times.Once);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
