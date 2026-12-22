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
using Signaryx.Core.Models.Services.Foundations.AuditEvents;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.AuditEvents
{
    public partial class AuditEventServiceTests
    {
        [Fact]
        public async Task ShouldAddAuditEventAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            AuditEvent randomAuditEvent = CreateRandomAuditEvent(randomDateTimeOffset);
            AuditEvent inputAuditEvent = randomAuditEvent;
            AuditEvent insertedAuditEvent = inputAuditEvent.DeepClone();
            AuditEvent expectedAuditEvent = insertedAuditEvent.DeepClone();

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.InsertAuditEventAsync(inputAuditEvent, randomCancellationToken))
                    .ReturnsAsync(insertedAuditEvent);

            // when
            AuditEvent actualAuditEvent =
                await this.auditEventService.AddAuditEventAsync(
                    inputAuditEvent, randomCancellationToken);

            // then
            actualAuditEvent.Should().BeEquivalentTo(expectedAuditEvent);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertAuditEventAsync(inputAuditEvent, randomCancellationToken),
                    Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
