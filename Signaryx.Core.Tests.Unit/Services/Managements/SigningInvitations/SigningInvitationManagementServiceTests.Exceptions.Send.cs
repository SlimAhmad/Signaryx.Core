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
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Managements.SigningInvitations;
using Signaryx.Core.Models.Services.Managements.SigningInvitations.Exceptions;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Services.Managements.SigningInvitations
{
    public partial class SigningInvitationManagementServiceTests
    {
        [Theory]
        [MemberData(nameof(DependencyValidationExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyValidationExceptionOnSendIfDependencyIsInvalidAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningInvitation someSigningInvitation = CreateRandomSigningInvitation();

            var expectedException =
                new SigningInvitationManagementDependencyValidationException(
                    message: "Signing invitation management dependency validation error occurred, "
                        + "fix the errors and try again.",
                    innerException: dependencyException.InnerException as Xeption);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(GetRandomDateTimeOffset());

            this.signingRequestCoordinationServiceMock.Setup(service =>
                service.EnsureDocumentAsync(
                    It.IsAny<Document>(),
                    someSigningInvitation.Content,
                    randomCancellationToken))
                        .ThrowsAsync(dependencyException);

            // when
            ValueTask<SigningSession> sendDocumentTask =
                this.signingInvitationManagementService.SendDocumentAsync(
                    someSigningInvitation, randomCancellationToken);

            SigningInvitationManagementDependencyValidationException actualException =
                await Assert.ThrowsAsync<SigningInvitationManagementDependencyValidationException>(
                    sendDocumentTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.signingRequestCoordinationServiceMock.Verify(service =>
                service.EnsureDocumentAsync(
                    It.IsAny<Document>(),
                    someSigningInvitation.Content,
                    randomCancellationToken),
                        Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(expectedException))),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyExceptionOnSendIfDependencyErrorOccursAndLogItAsync(
            Xeption dependencyException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningInvitation someSigningInvitation = CreateRandomSigningInvitation();

            var expectedException =
                new SigningInvitationManagementDependencyException(
                    message: "Signing invitation management dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(GetRandomDateTimeOffset());

            this.signingRequestCoordinationServiceMock.Setup(service =>
                service.EnsureDocumentAsync(
                    It.IsAny<Document>(),
                    someSigningInvitation.Content,
                    randomCancellationToken))
                        .ThrowsAsync(dependencyException);

            // when
            ValueTask<SigningSession> sendDocumentTask =
                this.signingInvitationManagementService.SendDocumentAsync(
                    someSigningInvitation, randomCancellationToken);

            SigningInvitationManagementDependencyException actualException =
                await Assert.ThrowsAsync<SigningInvitationManagementDependencyException>(
                    sendDocumentTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.signingRequestCoordinationServiceMock.Verify(service =>
                service.EnsureDocumentAsync(
                    It.IsAny<Document>(),
                    someSigningInvitation.Content,
                    randomCancellationToken),
                        Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(expectedException))),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnSendIfExceptionOccursAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningInvitation someSigningInvitation = CreateRandomSigningInvitation();
            var serviceException = new Exception(message: GetRandomString());
            serviceException.Data.Add("ErrorCode", new List<string> { "ServiceException" });

            var failedSigningInvitationManagementServiceException =
                new FailedSigningInvitationManagementServiceException(
                    message: "Failed signing invitation management service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedException =
                new SigningInvitationManagementServiceException(
                    message: "Signing invitation management service error occurred, contact support.",
                    innerException: failedSigningInvitationManagementServiceException);

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(GetRandomDateTimeOffset());

            this.signingRequestCoordinationServiceMock.Setup(service =>
                service.EnsureDocumentAsync(
                    It.IsAny<Document>(),
                    someSigningInvitation.Content,
                    randomCancellationToken))
                        .ThrowsAsync(serviceException);

            // when
            ValueTask<SigningSession> sendDocumentTask =
                this.signingInvitationManagementService.SendDocumentAsync(
                    someSigningInvitation, randomCancellationToken);

            SigningInvitationManagementServiceException actualException =
                await Assert.ThrowsAsync<SigningInvitationManagementServiceException>(
                    sendDocumentTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.signingRequestCoordinationServiceMock.Verify(service =>
                service.EnsureDocumentAsync(
                    It.IsAny<Document>(),
                    someSigningInvitation.Content,
                    randomCancellationToken),
                        Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(expectedException))),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRethrowOperationCanceledExceptionOnSendIfCanceledAsync()
        {
            // given
            using var cancellationTokenSource = new CancellationTokenSource();
            CancellationToken inputCancellationToken = cancellationTokenSource.Token;
            SigningInvitation someSigningInvitation = CreateRandomSigningInvitation();
            var expectedException = new OperationCanceledException();

            this.dateTimeBrokerMock.Setup(broker =>
                broker.GetCurrentDateTimeOffsetAsync())
                    .ReturnsAsync(GetRandomDateTimeOffset());

            this.signingRequestCoordinationServiceMock.Setup(service =>
                service.EnsureDocumentAsync(
                    It.IsAny<Document>(),
                    someSigningInvitation.Content,
                    inputCancellationToken))
                        .Callback(cancellationTokenSource.Cancel)
                        .ThrowsAsync(expectedException);

            // when
            ValueTask<SigningSession> sendDocumentTask =
                this.signingInvitationManagementService.SendDocumentAsync(
                    someSigningInvitation, inputCancellationToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    sendDocumentTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);

            this.dateTimeBrokerMock.Verify(broker =>
                broker.GetCurrentDateTimeOffsetAsync(),
                    Times.Once);

            this.signingRequestCoordinationServiceMock.Verify(service =>
                service.EnsureDocumentAsync(
                    It.IsAny<Document>(),
                    someSigningInvitation.Content,
                    inputCancellationToken),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowOperationCanceledExceptionOnSendIfAlreadyCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);
            SigningInvitation someSigningInvitation = CreateRandomSigningInvitation();

            // when
            ValueTask<SigningSession> sendDocumentTask =
                this.signingInvitationManagementService.SendDocumentAsync(
                    someSigningInvitation, canceledToken);

            // then
            await Assert.ThrowsAsync<OperationCanceledException>(
                sendDocumentTask.AsTask);

            VerifyNoOtherCalls();
        }
    }
}
