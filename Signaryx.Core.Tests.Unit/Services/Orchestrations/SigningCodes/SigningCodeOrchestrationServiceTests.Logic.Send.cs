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
using Signaryx.Abstractions.SigningCodes;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SigningCodes;

namespace Signaryx.Core.Tests.Unit.Services.Orchestrations.SigningCodes
{
    public partial class SigningCodeOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldSendSigningCodeAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            DateTimeOffset expirationDate = randomDateTimeOffset.AddMinutes(10);
            Participant inputParticipant = CreateRandomParticipant();
            string generatedCode = GetRandomString();
            string computedHash = GetRandomString();

            List<SigningCode> retrievedSigningCodes =
                [CreateSigningCode(randomDateTimeOffset.AddSeconds(-60))];

            var newSigningCode = new SigningCode
            {
                TenantId = inputParticipant.TenantId,
                SigningSessionId = inputParticipant.SigningSessionId,
                ParticipantId = inputParticipant.Id,
                SendNumber = retrievedSigningCodes.Count + 1,
                Hash = computedHash,
                FailedAttempts = 0,
                Status = SigningCodeStatus.Pending,
                AttemptedDate = null,
                ExpirationDate = expirationDate,
                CreatedDate = randomDateTimeOffset
            };

            var newMessage = new SigningCodeMessage
            {
                TenantId = inputParticipant.TenantId,
                SigningSessionId = inputParticipant.SigningSessionId,
                ParticipantId = inputParticipant.Id,
                Name = inputParticipant.Name,
                Email = inputParticipant.Email,
                Code = generatedCode,
                ExpirationDate = expirationDate
            };

            DateTimeOffset expectedExpirationDate = expirationDate;

            var sequence = new MockSequence();

            this.signingCodeServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSigningCodesByParticipantIdAsync(inputParticipant.Id, randomCancellationToken))
                    .ReturnsAsync(retrievedSigningCodes);

            this.dateTimeBrokerMock.InSequence(sequence).Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.codeServiceMock.InSequence(sequence).Setup(service =>
                service.GenerateCodeAsync(randomCancellationToken))
                    .ReturnsAsync(generatedCode);

            this.codeServiceMock.InSequence(sequence).Setup(service =>
                service.HashCodeAsync(generatedCode, randomCancellationToken))
                    .ReturnsAsync(computedHash);

            this.signingCodeServiceMock.InSequence(sequence).Setup(service =>
                service.AddSigningCodeAsync(
                    It.Is(SameSigningCodeAs(newSigningCode)), randomCancellationToken))
                    .ReturnsAsync(newSigningCode);

            this.signingCodeMessageServiceMock.InSequence(sequence).Setup(service =>
                service.SendSigningCodeMessageAsync(
                    It.Is(SameMessageAs(newMessage)), randomCancellationToken))
                    .ReturnsAsync(newMessage);

            // when
            DateTimeOffset actualExpirationDate =
                await this.signingCodeOrchestrationService.SendSigningCodeAsync(
                    inputParticipant, randomCancellationToken);

            // then
            actualExpirationDate.Should().Be(expectedExpirationDate);

            this.signingCodeServiceMock.Verify(service =>
                service.RetrieveSigningCodesByParticipantIdAsync(inputParticipant.Id, randomCancellationToken),
                    Times.Once);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.codeServiceMock.Verify(service =>
                service.GenerateCodeAsync(randomCancellationToken),
                    Times.Once);

            this.codeServiceMock.Verify(service =>
                service.HashCodeAsync(generatedCode, randomCancellationToken),
                    Times.Once);

            this.signingCodeServiceMock.Verify(service =>
                service.AddSigningCodeAsync(
                    It.Is(SameSigningCodeAs(newSigningCode)), randomCancellationToken),
                    Times.Once);

            this.signingCodeMessageServiceMock.Verify(service =>
                service.SendSigningCodeMessageAsync(
                    It.Is(SameMessageAs(newMessage)), randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldSendSigningCodeIfOlderCodesAreFromAnotherDayAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            DateTimeOffset expirationDate = randomDateTimeOffset.AddMinutes(10);
            Participant inputParticipant = CreateRandomParticipant();
            string generatedCode = GetRandomString();
            string computedHash = GetRandomString();

            List<SigningCode> retrievedSigningCodes =
                Enumerable.Range(start: 0, count: 10)
                    .Select(hours => CreateSigningCode(randomDateTimeOffset.AddHours(-15 - hours)))
                        .ToList();

            var newSigningCode = new SigningCode
            {
                TenantId = inputParticipant.TenantId,
                SigningSessionId = inputParticipant.SigningSessionId,
                ParticipantId = inputParticipant.Id,
                SendNumber = retrievedSigningCodes.Count + 1,
                Hash = computedHash,
                FailedAttempts = 0,
                Status = SigningCodeStatus.Pending,
                AttemptedDate = null,
                ExpirationDate = expirationDate,
                CreatedDate = randomDateTimeOffset
            };

            var newMessage = new SigningCodeMessage
            {
                TenantId = inputParticipant.TenantId,
                SigningSessionId = inputParticipant.SigningSessionId,
                ParticipantId = inputParticipant.Id,
                Name = inputParticipant.Name,
                Email = inputParticipant.Email,
                Code = generatedCode,
                ExpirationDate = expirationDate
            };

            DateTimeOffset expectedExpirationDate = expirationDate;

            var sequence = new MockSequence();

            this.signingCodeServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSigningCodesByParticipantIdAsync(inputParticipant.Id, randomCancellationToken))
                    .ReturnsAsync(retrievedSigningCodes);

            this.dateTimeBrokerMock.InSequence(sequence).Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.codeServiceMock.InSequence(sequence).Setup(service =>
                service.GenerateCodeAsync(randomCancellationToken))
                    .ReturnsAsync(generatedCode);

            this.codeServiceMock.InSequence(sequence).Setup(service =>
                service.HashCodeAsync(generatedCode, randomCancellationToken))
                    .ReturnsAsync(computedHash);

            this.signingCodeServiceMock.InSequence(sequence).Setup(service =>
                service.AddSigningCodeAsync(
                    It.Is(SameSigningCodeAs(newSigningCode)), randomCancellationToken))
                    .ReturnsAsync(newSigningCode);

            this.signingCodeMessageServiceMock.InSequence(sequence).Setup(service =>
                service.SendSigningCodeMessageAsync(
                    It.Is(SameMessageAs(newMessage)), randomCancellationToken))
                    .ReturnsAsync(newMessage);

            // when
            DateTimeOffset actualExpirationDate =
                await this.signingCodeOrchestrationService.SendSigningCodeAsync(
                    inputParticipant, randomCancellationToken);

            // then
            actualExpirationDate.Should().Be(expectedExpirationDate);

            this.signingCodeServiceMock.Verify(service =>
                service.RetrieveSigningCodesByParticipantIdAsync(inputParticipant.Id, randomCancellationToken),
                    Times.Once);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.codeServiceMock.Verify(service =>
                service.GenerateCodeAsync(randomCancellationToken),
                    Times.Once);

            this.codeServiceMock.Verify(service =>
                service.HashCodeAsync(generatedCode, randomCancellationToken),
                    Times.Once);

            this.signingCodeServiceMock.Verify(service =>
                service.AddSigningCodeAsync(
                    It.Is(SameSigningCodeAs(newSigningCode)), randomCancellationToken),
                    Times.Once);

            this.signingCodeMessageServiceMock.Verify(service =>
                service.SendSigningCodeMessageAsync(
                    It.Is(SameMessageAs(newMessage)), randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
