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
using Signaryx.Core.Models.Services.Foundations.SignatureFields;
using Signaryx.Core.Models.Services.Foundations.SignatureFields.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.SignatureFields
{
    public partial class SignatureFieldServiceTests
    {
        [Fact]
        public async Task ShouldThrowDependencyValidationExceptionOnModifyIfConcurrencyErrorOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            SignatureField someSignatureField = CreateRandomModifiedSignatureField(randomDateTimeOffset);
            SignatureField storageSignatureField = CreateStorageSignatureField(someSignatureField);
            var dbUpdateConcurrencyException = new DbUpdateConcurrencyException();
            dbUpdateConcurrencyException.Data.Add("ErrorCode", new List<string> { "DbUpdateConcurrencyException" });

            var lockedSignatureFieldException =
                new LockedSignatureFieldException(
                    message: "Signature field was changed by another request, try again.",
                    innerException: dbUpdateConcurrencyException,
                    data: dbUpdateConcurrencyException.Data);

            var expectedSignatureFieldDependencyValidationException =
                new SignatureFieldDependencyValidationException(
                    message: "Signature field dependency validation error occurred, fix the errors and try again.",
                    innerException: lockedSignatureFieldException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.SelectSignatureFieldByIdAsync(someSignatureField.Id, randomCancellationToken))
                    .ReturnsAsync(storageSignatureField);

            this.storageBrokerMock.Setup(broker =>
                broker.UpdateSignatureFieldAsync(someSignatureField, storageSignatureField, randomCancellationToken))
                    .ThrowsAsync(dbUpdateConcurrencyException);

            // when
            ValueTask<SignatureField> modifySignatureFieldTask =
                this.signatureFieldService.ModifySignatureFieldAsync(
                    someSignatureField, randomCancellationToken);

            SignatureFieldDependencyValidationException actualSignatureFieldDependencyValidationException =
                await Assert.ThrowsAsync<SignatureFieldDependencyValidationException>(
                    modifySignatureFieldTask.AsTask);

            // then
            actualSignatureFieldDependencyValidationException.Should()
                .BeEquivalentTo(expectedSignatureFieldDependencyValidationException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectSignatureFieldByIdAsync(someSignatureField.Id, randomCancellationToken),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.UpdateSignatureFieldAsync(someSignatureField, storageSignatureField, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedSignatureFieldDependencyValidationException))),
                        Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
