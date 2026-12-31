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
using Signaryx.Core.Models.Services.Foundations.Approvals;

namespace Signaryx.Core.Tests.Unit.Services.Orchestrations.Stampings
{
    public partial class StampingOrchestrationServiceTests
    {
        [Fact]
        public async Task ShouldVerifyApprovalAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Approval inputApproval = CreateRandomApproval();
            Approval recordedApproval = inputApproval.DeepClone();
            recordedApproval.Id = Guid.NewGuid();
            Approval expectedApproval = recordedApproval.DeepClone();

            this.approvalServiceMock.Setup(service =>
                service.RetrieveApprovalsByDocumentIdAsync(
                    inputApproval.DocumentId, randomCancellationToken))
                        .ReturnsAsync([recordedApproval]);

            // when
            Approval actualApproval =
                await this.stampingOrchestrationService.VerifyApprovalAsync(
                    inputApproval, randomCancellationToken);

            // then
            actualApproval.Should().BeEquivalentTo(expectedApproval);

            this.approvalServiceMock.Verify(service =>
                service.RetrieveApprovalsByDocumentIdAsync(
                    inputApproval.DocumentId, randomCancellationToken),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
