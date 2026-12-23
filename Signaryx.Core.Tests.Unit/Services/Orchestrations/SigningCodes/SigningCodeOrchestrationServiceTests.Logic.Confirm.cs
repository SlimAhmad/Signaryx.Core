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

namespace Signaryx.Core.Tests.Unit.Services.Orchestrations.SigningCodes
{
    public partial class SigningCodeOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldConfirmSigningCodeAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            Guid inputParticipantId = Guid.NewGuid();
            string inputCode = GetRandomString();
            SigningCode olderSigningCode = CreateSigningCode(randomDateTimeOffset.AddMinutes(-9));
            SigningCode latestSigningCode = CreateSigningCode(randomDateTimeOffset.AddMinutes(-5));
            latestSigningCode.FailedAttempts = 4;
            List<SigningCode> retrievedSigningCodes = [latestSigningCode, olderSigningCode];
            SigningCode attemptedSigningCode = latestSigningCode.DeepClone();
            attemptedSigningCode.Status = SigningCodeStatus.Used;
            attemptedSigningCode.AttemptedDate = randomDateTimeOffset;
            SigningCode modifiedSigningCode = attemptedSigningCode.DeepClone();
            SigningCode expectedSigningCode = modifiedSigningCode.DeepClone();

            var sequence = new MockSequence();

            this.signingCodeServiceMock.InSequence(sequence).Setup(service =>
                service.RetrieveSigningCodesByParticipantIdAsync(inputParticipantId, randomCancellationToken))
                    .ReturnsAsync(retrievedSigningCodes);

            this.dateTimeBrokerMock.InSequence(sequence).Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.codeServiceMock.InSequence(sequence).Setup(service =>
                service.VerifyCodeAsync(inputCode, latestSigningCode.Hash, randomCancellationToken))
                    .ReturnsAsync(true);

            this.signingCodeServiceMock.InSequence(sequence).Setup(service =>
                service.ModifySigningCodeAsync(
                    It.Is(SameSigningCodeAs(attemptedSigningCode)), randomCancellationToken))
                    .ReturnsAsync(modifiedSigningCode);

            // when
            SigningCode actualSigningCode =
                await this.signingCodeOrchestrationService.ConfirmSigningCodeAsync(
                    inputParticipantId, inputCode, randomCancellationToken);

            // then
            actualSigningCode.Should().BeEquivalentTo(expectedSigningCode);

            this.signingCodeServiceMock.Verify(service =>
                service.RetrieveSigningCodesByParticipantIdAsync(inputParticipantId, randomCancellationToken),
                    Times.Once);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.codeServiceMock.Verify(service =>
                service.VerifyCodeAsync(inputCode, latestSigningCode.Hash, randomCancellationToken),
                    Times.Once);

            this.signingCodeServiceMock.Verify(service =>
                service.ModifySigningCodeAsync(
                    It.Is(SameSigningCodeAs(attemptedSigningCode)), randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
