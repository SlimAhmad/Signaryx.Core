// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SigningCodes;
using Signaryx.Core.Models.Services.Orchestrations.SigningCodes.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Orchestrations.SigningCodes
{
    public partial class SigningCodeOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnSendIfParticipantIsNullAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Participant nullParticipant = null;

            var nullSigningCodeOrchestrationException =
                new NullSigningCodeOrchestrationException(
                    message: "Participant is null.");

            var expectedException =
                new SigningCodeOrchestrationValidationException(
                    message: "Signing code orchestration validation error occurred, fix the errors and try again.",
                    innerException: nullSigningCodeOrchestrationException);

            // when
            ValueTask<DateTimeOffset> sendSigningCodeTask =
                this.signingCodeOrchestrationService.SendSigningCodeAsync(
                    nullParticipant, randomCancellationToken);

            SigningCodeOrchestrationValidationException actualException =
                await Assert.ThrowsAsync<SigningCodeOrchestrationValidationException>(
                    sendSigningCodeTask.AsTask);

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
        public async Task ShouldThrowValidationExceptionOnSendIfLastCodeIsTooRecentAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            Participant someParticipant = CreateRandomParticipant();

            List<SigningCode> retrievedSigningCodes =
                [CreateSigningCode(randomDateTimeOffset.AddSeconds(-59))];

            var invalidSigningCodeOrchestrationException =
                new InvalidSigningCodeOrchestrationException(
                    message: "Signing code is invalid, fix the errors and try again.");

            invalidSigningCodeOrchestrationException.AddData(
                key: nameof(SigningCode.CreatedDate),
                values: "Wait a minute before asking for another code");

            var sequence = new MockSequence();

            var expectedException =
                new SigningCodeOrchestrationValidationException(
                    message: "Signing code orchestration validation error occurred, fix the errors and try again.",
                    innerException: invalidSigningCodeOrchestrationException);

            this.signingCodeServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSigningCodesByParticipantIdAsync(someParticipant.Id, randomCancellationToken))
                    .ReturnsAsync(retrievedSigningCodes);

            this.dateTimeBrokerMock.InSequence(sequence).Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            // when
            ValueTask<DateTimeOffset> sendSigningCodeTask =
                this.signingCodeOrchestrationService.SendSigningCodeAsync(
                    someParticipant, randomCancellationToken);

            SigningCodeOrchestrationValidationException actualException =
                await Assert.ThrowsAsync<SigningCodeOrchestrationValidationException>(
                    sendSigningCodeTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingCodeServiceMock.Verify(service =>
                service.RetrieveSigningCodesByParticipantIdAsync(someParticipant.Id, randomCancellationToken),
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
        public async Task ShouldThrowValidationExceptionOnSendIfTooManyCodesWereSentAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            Participant someParticipant = CreateRandomParticipant();

            List<SigningCode> retrievedSigningCodes =
                Enumerable.Range(start: 1, count: 10)
                    .Select(hours => CreateSigningCode(randomDateTimeOffset.AddHours(-hours)))
                        .ToList();

            var invalidSigningCodeOrchestrationException =
                new InvalidSigningCodeOrchestrationException(
                    message: "Signing code is invalid, fix the errors and try again.");

            invalidSigningCodeOrchestrationException.AddData(
                key: nameof(SigningCode.CreatedDate),
                values: "Too many codes were sent, try again tomorrow");

            var sequence = new MockSequence();

            var expectedException =
                new SigningCodeOrchestrationValidationException(
                    message: "Signing code orchestration validation error occurred, fix the errors and try again.",
                    innerException: invalidSigningCodeOrchestrationException);

            this.signingCodeServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSigningCodesByParticipantIdAsync(someParticipant.Id, randomCancellationToken))
                    .ReturnsAsync(retrievedSigningCodes);

            this.dateTimeBrokerMock.InSequence(sequence).Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            // when
            ValueTask<DateTimeOffset> sendSigningCodeTask =
                this.signingCodeOrchestrationService.SendSigningCodeAsync(
                    someParticipant, randomCancellationToken);

            SigningCodeOrchestrationValidationException actualException =
                await Assert.ThrowsAsync<SigningCodeOrchestrationValidationException>(
                    sendSigningCodeTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingCodeServiceMock.Verify(service =>
                service.RetrieveSigningCodesByParticipantIdAsync(someParticipant.Id, randomCancellationToken),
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
