// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Core.Models.Clients.ProviderSignings.Exceptions;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Clients.ProviderSignings
{
    public partial class ProviderSigningsClientTests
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
                new ProviderSigningClientValidationException(
                    message: "Provider signing client validation error occurred, fix the errors and try again.",
                    innerException: validationException.InnerException as Xeption);

            this.providerSigningCoordinationServiceMock.Setup(service =>
                service.SendSigningSessionAsync(
                    someSigningAction, randomCancellationToken))
                        .ThrowsAsync(validationException);

            // when
            ValueTask<SigningSession> sendSigningSessionTask =
                this.providerSigningsClient.SendSigningSessionAsync(
                    someSigningAction, randomCancellationToken);

            ProviderSigningClientValidationException actualException =
                await Assert.ThrowsAsync<ProviderSigningClientValidationException>(
                    sendSigningSessionTask.AsTask);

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
                new ProviderSigningClientDependencyException(
                    message: "Provider signing client dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.providerSigningCoordinationServiceMock.Setup(service =>
                service.SendSigningSessionAsync(
                    someSigningAction, randomCancellationToken))
                        .ThrowsAsync(dependencyException);

            // when
            ValueTask<SigningSession> sendSigningSessionTask =
                this.providerSigningsClient.SendSigningSessionAsync(
                    someSigningAction, randomCancellationToken);

            ProviderSigningClientDependencyException actualException =
                await Assert.ThrowsAsync<ProviderSigningClientDependencyException>(
                    sendSigningSessionTask.AsTask);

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

            var failedProviderSigningClientServiceException =
                new FailedProviderSigningClientServiceException(
                    message: "Failed provider signing client service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedException =
                new ProviderSigningClientServiceException(
                    message: "Provider signing client service error occurred, contact support.",
                    innerException: failedProviderSigningClientServiceException);

            this.providerSigningCoordinationServiceMock.Setup(service =>
                service.SendSigningSessionAsync(
                    someSigningAction, randomCancellationToken))
                        .ThrowsAsync(serviceException);

            // when
            ValueTask<SigningSession> sendSigningSessionTask =
                this.providerSigningsClient.SendSigningSessionAsync(
                    someSigningAction, randomCancellationToken);

            ProviderSigningClientServiceException actualException =
                await Assert.ThrowsAsync<ProviderSigningClientServiceException>(
                    sendSigningSessionTask.AsTask);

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

            this.providerSigningCoordinationServiceMock.Setup(service =>
                service.SendSigningSessionAsync(
                    someSigningAction, canceledToken))
                        .ThrowsAsync(expectedException);

            // when
            ValueTask<SigningSession> sendSigningSessionTask =
                this.providerSigningsClient.SendSigningSessionAsync(
                    someSigningAction, canceledToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    sendSigningSessionTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);
        }
    }
}
