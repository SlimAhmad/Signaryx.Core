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
using Signaryx.Core.Models.Services.Foundations.Approvals;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.Approvals
{
    public partial class ApprovalServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveApprovalsByDocumentIdAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid inputDocumentId = Guid.NewGuid();

            List<Approval> randomApprovals =
            [
                CreateRandomApproval(GetRandomDateTimeOffset()),
                CreateRandomApproval(GetRandomDateTimeOffset())
            ];

            List<Approval> selectedApprovals = randomApprovals;
            List<Approval> expectedApprovals = selectedApprovals.DeepClone();

            this.storageBrokerMock.Setup(broker =>
                broker.SelectApprovalsByDocumentIdAsync(inputDocumentId, randomCancellationToken))
                    .ReturnsAsync(selectedApprovals);

            // when
            List<Approval> actualApprovals =
                await this.approvalService.RetrieveApprovalsByDocumentIdAsync(
                    inputDocumentId, randomCancellationToken);

            // then
            actualApprovals.Should().BeEquivalentTo(expectedApprovals);

            this.storageBrokerMock.Verify(broker =>
                broker.SelectApprovalsByDocumentIdAsync(inputDocumentId, randomCancellationToken),
                    Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
