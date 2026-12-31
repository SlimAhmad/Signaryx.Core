// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Core.Models.Clients.SigningInvitations.Exceptions;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Managements.SigningInvitations;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Clients.SigningInvitations
{
    public partial class SigningInvitationsClientTests
    {
        [Theory]
        [MemberData(nameof(ValidationExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowValidationExceptionOnSendIfRequestIsInvalidAsync(
            Xeption validationException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            var someSigningInvitation = new SigningInvitation();

            var expectedException =
                new SigningInvitationClientValidationException(
                    message: "Signing invitation client validation error occurred, fix the errors and try again.",
                    innerException: validationException.InnerException as Xeption);

            this.signingInvitationManagementServiceMock.Setup(service =>
                service.SendDocumentAsync(
                    someSigningInvitation, randomCancellationToken))
                        .ThrowsAsync(validationException);

            // when
            ValueTask<SigningSession> sendDocumentTask =
                this.signingInvitationsClient.SendDocumentAsync(
                    someSigningInvitation, randomCancellationToken);

            SigningInvitationClientValidationException actualException =
                await Assert.ThrowsAsync<SigningInvitationClientValidationException>(
                    sendDocumentTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedException);
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyExceptionOnSendIfDependencyErrorOccursAsync(
            Xeption dependencyException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            var someSigningInvitation = new SigningInvitation();

            var expectedException =
                new SigningInvitationClientDependencyException(
                    message: "Signing invitation client dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.signingInvitationManagementServiceMock.Setup(service =>
                service.SendDocumentAsync(
                    someSigningInvitation, randomCancellationToken))
                        .ThrowsAsync(dependencyException);

            // when
            ValueTask<SigningSession> sendDocumentTask =
                this.signingInvitationsClient.SendDocumentAsync(
                    someSigningInvitation, randomCancellationToken);

            SigningInvitationClientDependencyException actualException =
                await Assert.ThrowsAsync<SigningInvitationClientDependencyException>(
                    sendDocumentTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedException);
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnSendIfExceptionOccursAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            var someSigningInvitation = new SigningInvitation();
            var serviceException = new Exception(message: GetRandomString());

            var failedSigningInvitationClientServiceException =
                new FailedSigningInvitationClientServiceException(
                    message: "Failed signing invitation client service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedException =
                new SigningInvitationClientServiceException(
                    message: "Signing invitation client service error occurred, contact support.",
                    innerException: failedSigningInvitationClientServiceException);

            this.signingInvitationManagementServiceMock.Setup(service =>
                service.SendDocumentAsync(
                    someSigningInvitation, randomCancellationToken))
                        .ThrowsAsync(serviceException);

            // when
            ValueTask<SigningSession> sendDocumentTask =
                this.signingInvitationsClient.SendDocumentAsync(
                    someSigningInvitation, randomCancellationToken);

            SigningInvitationClientServiceException actualException =
                await Assert.ThrowsAsync<SigningInvitationClientServiceException>(
                    sendDocumentTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedException);
        }

        [Fact]
        public async Task ShouldRethrowOperationCanceledExceptionOnSendIfCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);
            var someSigningInvitation = new SigningInvitation();
            var expectedException = new OperationCanceledException();

            this.signingInvitationManagementServiceMock.Setup(service =>
                service.SendDocumentAsync(
                    someSigningInvitation, canceledToken))
                        .ThrowsAsync(expectedException);

            // when
            ValueTask<SigningSession> sendDocumentTask =
                this.signingInvitationsClient.SendDocumentAsync(
                    someSigningInvitation, canceledToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    sendDocumentTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);
        }
    }
}
