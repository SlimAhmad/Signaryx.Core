// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Core.Models.Clients.SigningCodes.Exceptions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Clients.SigningCodes
{
    public partial class SigningCodesClientTests
    {
        [Theory]
        [MemberData(nameof(ValidationExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowValidationExceptionOnSendIfRequestIsInvalidAsync(
            Xeption validationException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            var someSigningAction = new SigningAction();

            var expectedException =
                new SigningCodeClientValidationException(
                    message: "Signing code client validation error occurred, fix the errors and try again.",
                    innerException: validationException.InnerException as Xeption);

            this.signingCodeCoordinationServiceMock.Setup(service =>
                service.SendSigningCodeAsync(
                    someSigningAction, randomCancellationToken))
                        .ThrowsAsync(validationException);

            // when
            ValueTask<DateTimeOffset> sendSigningCodeTask =
                this.signingCodesClient.SendSigningCodeAsync(
                    someSigningAction, randomCancellationToken);

            SigningCodeClientValidationException actualException =
                await Assert.ThrowsAsync<SigningCodeClientValidationException>(
                    sendSigningCodeTask.AsTask);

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

            var someSigningAction = new SigningAction();

            var expectedException =
                new SigningCodeClientDependencyException(
                    message: "Signing code client dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.signingCodeCoordinationServiceMock.Setup(service =>
                service.SendSigningCodeAsync(
                    someSigningAction, randomCancellationToken))
                        .ThrowsAsync(dependencyException);

            // when
            ValueTask<DateTimeOffset> sendSigningCodeTask =
                this.signingCodesClient.SendSigningCodeAsync(
                    someSigningAction, randomCancellationToken);

            SigningCodeClientDependencyException actualException =
                await Assert.ThrowsAsync<SigningCodeClientDependencyException>(
                    sendSigningCodeTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedException);
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnSendIfExceptionOccursAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            var someSigningAction = new SigningAction();
            var serviceException = new Exception(message: GetRandomString());

            var failedSigningCodeClientServiceException =
                new FailedSigningCodeClientServiceException(
                    message: "Failed signing code client service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedException =
                new SigningCodeClientServiceException(
                    message: "Signing code client service error occurred, contact support.",
                    innerException: failedSigningCodeClientServiceException);

            this.signingCodeCoordinationServiceMock.Setup(service =>
                service.SendSigningCodeAsync(
                    someSigningAction, randomCancellationToken))
                        .ThrowsAsync(serviceException);

            // when
            ValueTask<DateTimeOffset> sendSigningCodeTask =
                this.signingCodesClient.SendSigningCodeAsync(
                    someSigningAction, randomCancellationToken);

            SigningCodeClientServiceException actualException =
                await Assert.ThrowsAsync<SigningCodeClientServiceException>(
                    sendSigningCodeTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedException);
        }

        [Fact]
        public async Task ShouldRethrowOperationCanceledExceptionOnSendIfCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);
            var someSigningAction = new SigningAction();
            var expectedException = new OperationCanceledException();

            this.signingCodeCoordinationServiceMock.Setup(service =>
                service.SendSigningCodeAsync(
                    someSigningAction, canceledToken))
                        .ThrowsAsync(expectedException);

            // when
            ValueTask<DateTimeOffset> sendSigningCodeTask =
                this.signingCodesClient.SendSigningCodeAsync(
                    someSigningAction, canceledToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    sendSigningCodeTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);
        }
    }
}
