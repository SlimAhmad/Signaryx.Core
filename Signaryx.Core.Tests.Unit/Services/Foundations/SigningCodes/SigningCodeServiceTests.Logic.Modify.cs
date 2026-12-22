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
        public async Task ShouldModifySigningCodeAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            SigningCode randomSigningCode = CreateRandomModifiedSigningCode(randomDateTimeOffset);
            SigningCode inputSigningCode = randomSigningCode;
            SigningCode storageSigningCode = CreateStorageSigningCode(inputSigningCode);
            SigningCode updatedSigningCode = inputSigningCode.DeepClone();
            SigningCode expectedSigningCode = updatedSigningCode.DeepClone();

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectSigningCodeByIdAsync(inputSigningCode.Id, randomCancellationToken))
                    .ReturnsAsync(storageSigningCode);

            this.storageBrokerMock.Setup(broker =>
                broker.UpdateSigningCodeAsync(inputSigningCode, storageSigningCode, randomCancellationToken))
                    .ReturnsAsync(updatedSigningCode);

            // when
            SigningCode actualSigningCode =
                await this.signingCodeService.ModifySigningCodeAsync(
                    inputSigningCode, randomCancellationToken);

            // then
            actualSigningCode.Should().BeEquivalentTo(expectedSigningCode);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateSigningCodeAsync(inputSigningCode, storageSigningCode, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldCountFailedAttemptOnModifyAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            SigningCode randomSigningCode = CreateRandomModifiedSigningCode(randomDateTimeOffset);
            SigningCode inputSigningCode = randomSigningCode;
            inputSigningCode.Status = SigningCodeStatus.Pending;
            SigningCode storageSigningCode = CreateStorageSigningCode(inputSigningCode);
            inputSigningCode.FailedAttempts = storageSigningCode.FailedAttempts + 1;
            SigningCode updatedSigningCode = inputSigningCode.DeepClone();
            SigningCode expectedSigningCode = updatedSigningCode.DeepClone();

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectSigningCodeByIdAsync(inputSigningCode.Id, randomCancellationToken))
                    .ReturnsAsync(storageSigningCode);

            this.storageBrokerMock.Setup(broker =>
                broker.UpdateSigningCodeAsync(inputSigningCode, storageSigningCode, randomCancellationToken))
                    .ReturnsAsync(updatedSigningCode);

            // when
            SigningCode actualSigningCode =
                await this.signingCodeService.ModifySigningCodeAsync(
                    inputSigningCode, randomCancellationToken);

            // then
            actualSigningCode.Should().BeEquivalentTo(expectedSigningCode);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateSigningCodeAsync(inputSigningCode, storageSigningCode, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
