// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Microsoft.EntityFrameworkCore;
using Signaryx.Core.Models.Services.Foundations.SigningCodes;
using Signaryx.Core.Models.Services.Foundations.SigningCodes.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.SigningCodes
{
    public partial class SigningCodeServiceTests
    {
        [Fact]
        public async Task ShouldThrowDependencyValidationExceptionOnModifyIfConcurrencyErrorOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            SigningCode someSigningCode = CreateRandomModifiedSigningCode(randomDateTimeOffset);
            SigningCode storageSigningCode = CreateStorageSigningCode(someSigningCode);
            var dbUpdateConcurrencyException = new DbUpdateConcurrencyException();
            dbUpdateConcurrencyException.Data.Add("ErrorCode", new List<string> { "DbUpdateConcurrencyException" });

            var lockedSigningCodeException =
                new LockedSigningCodeException(
                    message: "Signing code was changed by another request, try again.",
                    innerException: dbUpdateConcurrencyException,
                    data: dbUpdateConcurrencyException.Data);

            var expectedSigningCodeDependencyValidationException =
                new SigningCodeDependencyValidationException(
                    message: "Signing code dependency validation error occurred, fix the errors and try again.",
                    innerException: lockedSigningCodeException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectSigningCodeByIdAsync(someSigningCode.Id, randomCancellationToken))
                    .ReturnsAsync(storageSigningCode);

            this.storageBrokerMock.Setup(broker =>
                broker.UpdateSigningCodeAsync(someSigningCode, storageSigningCode, randomCancellationToken))
                    .ThrowsAsync(dbUpdateConcurrencyException);

            // when
            ValueTask<SigningCode> modifySigningCodeTask =
                this.signingCodeService.ModifySigningCodeAsync(
                    someSigningCode, randomCancellationToken);

            SigningCodeDependencyValidationException actualSigningCodeDependencyValidationException =
                await Assert.ThrowsAsync<SigningCodeDependencyValidationException>(
                    modifySigningCodeTask.AsTask);

            // then
            actualSigningCodeDependencyValidationException.Should()
                .BeEquivalentTo(expectedSigningCodeDependencyValidationException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectSigningCodeByIdAsync(someSigningCode.Id, randomCancellationToken),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateSigningCodeAsync(someSigningCode, storageSigningCode, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSigningCodeDependencyValidationException))),
                        Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
