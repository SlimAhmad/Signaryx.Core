// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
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
        public async Task ShouldThrowValidationExceptionOnRetrieveByDocumentIdIfDocumentIdIsInvalidAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid invalidDocumentId = Guid.Empty;

            var invalidApprovalException =
                new InvalidApprovalException(
                    message: "Approval is invalid, fix the errors and try again.");

            invalidApprovalException.AddData(
                key: nameof(Approval.DocumentId),
                values: "Required");

            var expectedApprovalValidationException =
                new ApprovalValidationException(
                    message: "Approval validation error occurred, fix the errors and try again.",
                    innerException: invalidApprovalException);

            // when
            ValueTask<List<Approval>> retrieveApprovalsByDocumentIdTask =
                this.approvalService.RetrieveApprovalsByDocumentIdAsync(
                    invalidDocumentId, randomCancellationToken);

            ApprovalValidationException actualApprovalValidationException =
                await Assert.ThrowsAsync<ApprovalValidationException>(
                    retrieveApprovalsByDocumentIdTask.AsTask);

            // then
            actualApprovalValidationException.Should()
                .BeEquivalentTo(expectedApprovalValidationException);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectApprovalsByDocumentIdAsync(
                    It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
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
