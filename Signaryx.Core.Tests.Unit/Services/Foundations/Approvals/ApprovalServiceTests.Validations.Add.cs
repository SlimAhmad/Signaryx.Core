// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Core.Models.Services.Foundations.Approvals;
using Signaryx.Core.Models.Services.Foundations.Approvals.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.Approvals
{
    public partial class ApprovalServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnAddIfApprovalIsNullAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Approval nullApproval = null;

            var nullApprovalException =
                new NullApprovalException(
                    message: "Approval is null.");

            var expectedApprovalValidationException =
                new ApprovalValidationException(
                    message: "Approval validation error occurred, fix the errors and try again.",
                    innerException: nullApprovalException);

            // when
            ValueTask<Approval> addApprovalTask =
                this.approvalService.AddApprovalAsync(
                    nullApproval, randomCancellationToken);

            ApprovalValidationException actualApprovalValidationException =
                await Assert.ThrowsAsync<ApprovalValidationException>(
                    addApprovalTask.AsTask);

            // then
            actualApprovalValidationException.Should()
                .BeEquivalentTo(expectedApprovalValidationException);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertApprovalAsync(
                    It.IsAny<Approval>(), It.IsAny<CancellationToken>()),
                        Times.Never);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedApprovalValidationException))),
                        Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public async Task ShouldThrowValidationExceptionOnAddIfApprovalIsInvalidAndLogItAsync(string invalidText)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            var invalidApproval = new Approval
            {
                DocumentHash = invalidText,
                ApproverId = invalidText
            };

            var invalidApprovalException =
                new InvalidApprovalException(
                    message: "Approval is invalid, fix the errors and try again.");

            invalidApprovalException.AddData(
                key: nameof(Approval.Id),
                values: "Required");

            invalidApprovalException.AddData(
                key: nameof(Approval.TenantId),
                values: "Required");

            invalidApprovalException.AddData(
                key: nameof(Approval.DocumentId),
                values: "Required");

            invalidApprovalException.AddData(
                key: nameof(Approval.DocumentHash),
                values: "Must be a lowercase SHA-256 hash");

            invalidApprovalException.AddData(
                key: nameof(Approval.SignatureIdentityId),
                values: "Required");

            invalidApprovalException.AddData(
                key: nameof(Approval.ApproverId),
                values: "Required");

            invalidApprovalException.AddData(
                key: nameof(Approval.CreatedDate),
                values: "Required");

            var expectedApprovalValidationException =
                new ApprovalValidationException(
                    message: "Approval validation error occurred, fix the errors and try again.",
                    innerException: invalidApprovalException);

            // when
            ValueTask<Approval> addApprovalTask =
                this.approvalService.AddApprovalAsync(
                    invalidApproval, randomCancellationToken);

            ApprovalValidationException actualApprovalValidationException =
                await Assert.ThrowsAsync<ApprovalValidationException>(
                    addApprovalTask.AsTask);

            // then
            actualApprovalValidationException.Should()
                .BeEquivalentTo(expectedApprovalValidationException);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertApprovalAsync(
                    It.IsAny<Approval>(), It.IsAny<CancellationToken>()),
                        Times.Never);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedApprovalValidationException))),
                        Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnAddIfApproverIdIsTooLongAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Approval invalidApproval = CreateRandomApproval(GetRandomDateTimeOffset());
            invalidApproval.ApproverId = GetRandomStringWithLengthOf(256);

            var invalidApprovalException =
                new InvalidApprovalException(
                    message: "Approval is invalid, fix the errors and try again.");

            invalidApprovalException.AddData(
                key: nameof(Approval.ApproverId),
                values: "Must be 255 characters or fewer");

            var expectedApprovalValidationException =
                new ApprovalValidationException(
                    message: "Approval validation error occurred, fix the errors and try again.",
                    innerException: invalidApprovalException);

            // when
            ValueTask<Approval> addApprovalTask =
                this.approvalService.AddApprovalAsync(
                    invalidApproval, randomCancellationToken);

            ApprovalValidationException actualApprovalValidationException =
                await Assert.ThrowsAsync<ApprovalValidationException>(
                    addApprovalTask.AsTask);

            // then
            actualApprovalValidationException.Should()
                .BeEquivalentTo(expectedApprovalValidationException);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertApprovalAsync(
                    It.IsAny<Approval>(), It.IsAny<CancellationToken>()),
                        Times.Never);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedApprovalValidationException))),
                        Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(-61)]
        [InlineData(61)]
        public async Task ShouldThrowValidationExceptionOnAddIfCreatedDateIsNotRecentAndLogItAsync(int secondsFromNow)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            DateTimeOffset invalidDate = randomDateTimeOffset.AddSeconds(secondsFromNow);
            Approval invalidApproval = CreateRandomApproval(invalidDate);

            var invalidApprovalException =
                new InvalidApprovalException(
                    message: "Approval is invalid, fix the errors and try again.");

            invalidApprovalException.AddData(
                key: nameof(Approval.CreatedDate),
                values: "Date is not recent");

            var expectedApprovalValidationException =
                new ApprovalValidationException(
                    message: "Approval validation error occurred, fix the errors and try again.",
                    innerException: invalidApprovalException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            // when
            ValueTask<Approval> addApprovalTask =
                this.approvalService.AddApprovalAsync(
                    invalidApproval, randomCancellationToken);

            ApprovalValidationException actualApprovalValidationException =
                await Assert.ThrowsAsync<ApprovalValidationException>(
                    addApprovalTask.AsTask);

            // then
            actualApprovalValidationException.Should()
                .BeEquivalentTo(expectedApprovalValidationException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertApprovalAsync(
                    It.IsAny<Approval>(), It.IsAny<CancellationToken>()),
                        Times.Never);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedApprovalValidationException))),
                        Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
