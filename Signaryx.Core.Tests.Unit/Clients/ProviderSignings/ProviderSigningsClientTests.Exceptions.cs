// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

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
    }
}
