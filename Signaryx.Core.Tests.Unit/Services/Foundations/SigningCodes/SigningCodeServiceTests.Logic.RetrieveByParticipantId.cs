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

namespace Signaryx.Core.Tests.Unit.Services.Foundations.SigningCodes
{
    public partial class SigningCodeServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveSigningCodesByParticipantIdAsync()

        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid inputParticipantId = Guid.NewGuid();

            List<SigningCode> randomSigningCodes =
            [
                CreateRandomSigningCode(GetRandomDateTimeOffset()),
                CreateRandomSigningCode(GetRandomDateTimeOffset())
            ];

            List<SigningCode> selectedSigningCodes = randomSigningCodes;
            List<SigningCode> expectedSigningCodes = selectedSigningCodes.DeepClone();

            this.storageBrokerMock.Setup(broker =>
                broker.SelectSigningCodesByParticipantIdAsync(inputParticipantId, randomCancellationToken))
                    .ReturnsAsync(selectedSigningCodes);

            // when
            List<SigningCode> actualSigningCodes =
                await this.signingCodeService.RetrieveSigningCodesByParticipantIdAsync(
                    inputParticipantId, randomCancellationToken);

            // then
            actualSigningCodes.Should().BeEquivalentTo(expectedSigningCodes);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectSigningCodesByParticipantIdAsync(inputParticipantId, randomCancellationToken),
                    Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
