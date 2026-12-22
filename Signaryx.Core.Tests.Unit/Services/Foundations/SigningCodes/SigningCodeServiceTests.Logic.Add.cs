// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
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
        public async Task ShouldAddSigningCodeAsync()

        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            SigningCode randomSigningCode = CreateRandomSigningCode(randomDateTimeOffset);
            SigningCode inputSigningCode = randomSigningCode;
            SigningCode insertedSigningCode = inputSigningCode.DeepClone();
            SigningCode expectedSigningCode = insertedSigningCode.DeepClone();

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.InsertSigningCodeAsync(inputSigningCode, randomCancellationToken))
                    .ReturnsAsync(insertedSigningCode);

            // when
            SigningCode actualSigningCode =
                await this.signingCodeService.AddSigningCodeAsync(
                    inputSigningCode, randomCancellationToken);

            // then
            actualSigningCode.Should().BeEquivalentTo(expectedSigningCode);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertSigningCodeAsync(inputSigningCode, randomCancellationToken),
                    Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
