// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Threading;
using System.Threading.Tasks;
using EFxceptions.Models.Exceptions;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Signaryx.Core.Models.Services.Foundations.AuditEvents;
using Signaryx.Core.Models.Services.Foundations.AuditEvents.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.AuditEvents
{
    public partial class AuditEventServiceTests
    {
        [Fact]
        public async Task ShouldThrowCriticalDependencyExceptionOnAddIfDatabaseErrorOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            DateTimeOffset randomDateTimeOffset = GetRandomDateTimeOffset();
            AuditEvent someAuditEvent = CreateRandomAuditEvent(randomDateTimeOffset);
            DbException dbException = CreateDbException();
            dbException.Data.Add("ErrorCode", new List<string> { "DbException" });

            var failedStorageAuditEventException =
                new FailedStorageAuditEventException(
                    message: "Failed audit event storage error occurred, contact support.",
                    innerException: dbException,
                    data: dbException.Data);

            var expectedAuditEventDependencyException =
                new AuditEventDependencyException(
                    message: "Audit event dependency error occurred, contact support.",
                    innerException: failedStorageAuditEventException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(randomDateTimeOffset);

            this.storageBrokerMock.Setup(broker =>
                broker.InsertAuditEventAsync(someAuditEvent, randomCancellationToken))
                    .ThrowsAsync(dbException);

            // when
            ValueTask<AuditEvent> addAuditEventTask =
                this.auditEventService.AddAuditEventAsync(
                    someAuditEvent, randomCancellationToken);

            AuditEventDependencyException actualAuditEventDependencyException =
                await Assert.ThrowsAsync<AuditEventDependencyException>(
                    addAuditEventTask.AsTask);

            // then
            actualAuditEventDependencyException.Should()
                .BeEquivalentTo(expectedAuditEventDependencyException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.storageBrokerMock.Verify(broker =>
                broker.InsertAuditEventAsync(someAuditEvent, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogCriticalAsync(It.Is(SameExceptionAs(
                    expectedAuditEventDependencyException))),
                        Times.Once);

            this.dateTimeBrokerMock.VerifyNoOtherCalls();
            this.storageBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
