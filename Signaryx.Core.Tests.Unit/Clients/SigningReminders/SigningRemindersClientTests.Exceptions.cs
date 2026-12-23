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
using Signaryx.Core.Models.Clients.SigningReminders.Exceptions;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Clients.SigningReminders
{
    public partial class SigningRemindersClientTests
    {
        [Theory]
        [MemberData(nameof(ValidationExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowValidationExceptionOnRemindIfRequestIsInvalidAsync(
            Xeption validationException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someTenantId = Guid.NewGuid();
            Guid someSigningSessionId = Guid.NewGuid();

            var expectedException =
                new SigningReminderClientValidationException(
                    message: "Signing reminder client validation error occurred, fix the errors and try again.",
                    innerException: validationException.InnerException as Xeption);

            this.signingReminderOrchestrationServiceMock.Setup(service =>
                service.RemindSignersAsync(
                    someTenantId, someSigningSessionId, randomCancellationToken))
                        .ThrowsAsync(validationException);

            // when
            ValueTask<List<Participant>> remindSignersTask =
                this.signingRemindersClient.RemindSignersAsync(
                    someTenantId, someSigningSessionId, randomCancellationToken);

            SigningReminderClientValidationException actualException =
                await Assert.ThrowsAsync<SigningReminderClientValidationException>(
                    remindSignersTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedException);
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyExceptionOnRemindIfDependencyErrorOccursAsync(
            Xeption dependencyException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someTenantId = Guid.NewGuid();
            Guid someSigningSessionId = Guid.NewGuid();

            var expectedException =
                new SigningReminderClientDependencyException(
                    message: "Signing reminder client dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.signingReminderOrchestrationServiceMock.Setup(service =>
                service.RemindSignersAsync(
                    someTenantId, someSigningSessionId, randomCancellationToken))
                        .ThrowsAsync(dependencyException);

            // when
            ValueTask<List<Participant>> remindSignersTask =
                this.signingRemindersClient.RemindSignersAsync(
                    someTenantId, someSigningSessionId, randomCancellationToken);

            SigningReminderClientDependencyException actualException =
                await Assert.ThrowsAsync<SigningReminderClientDependencyException>(
                    remindSignersTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedException);
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnRemindIfExceptionOccursAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Guid someTenantId = Guid.NewGuid();
            Guid someSigningSessionId = Guid.NewGuid();
            var serviceException = new Exception(message: GetRandomString());

            var failedSigningReminderClientServiceException =
                new FailedSigningReminderClientServiceException(
                    message: "Failed signing reminder client service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedException =
                new SigningReminderClientServiceException(
                    message: "Signing reminder client service error occurred, contact support.",
                    innerException: failedSigningReminderClientServiceException);

            this.signingReminderOrchestrationServiceMock.Setup(service =>
                service.RemindSignersAsync(
                    someTenantId, someSigningSessionId, randomCancellationToken))
                        .ThrowsAsync(serviceException);

            // when
            ValueTask<List<Participant>> remindSignersTask =
                this.signingRemindersClient.RemindSignersAsync(
                    someTenantId, someSigningSessionId, randomCancellationToken);

            SigningReminderClientServiceException actualException =
                await Assert.ThrowsAsync<SigningReminderClientServiceException>(
                    remindSignersTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedException);
        }

        [Fact]
        public async Task ShouldRethrowOperationCanceledExceptionOnRemindIfCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);
            Guid someTenantId = Guid.NewGuid();
            Guid someSigningSessionId = Guid.NewGuid();
            var expectedException = new OperationCanceledException();

            this.signingReminderOrchestrationServiceMock.Setup(service =>
                service.RemindSignersAsync(
                    someTenantId, someSigningSessionId, canceledToken))
                        .ThrowsAsync(expectedException);

            // when
            ValueTask<List<Participant>> remindSignersTask =
                this.signingRemindersClient.RemindSignersAsync(
                    someTenantId, someSigningSessionId, canceledToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    remindSignersTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);
        }
    }
}
