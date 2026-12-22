// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Core.Models.Clients.SigningSessions.Exceptions;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Clients.SigningSessions
{
    public partial class SigningSessionsClientTests
    {
        [Theory]
        [MemberData(nameof(ValidationExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowValidationExceptionOnCreateIfRequestIsInvalidAsync(
            Xeption validationException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            var someSigningSession = new SigningSession();
            var someParticipants = new List<Participant>();

            var expectedException =
                new SigningSessionClientValidationException(
                    message: "Signing session client validation error occurred, fix the errors and try again.",
                    innerException: validationException.InnerException as Xeption);

            this.signingRequestCoordinationServiceMock.Setup(service =>
                service.CreateSigningSessionAsync(
                    someSigningSession, someParticipants, randomCancellationToken))
                        .ThrowsAsync(validationException);

            // when
            ValueTask<SigningSession> createSigningSessionTask =
                this.signingSessionsClient.CreateSigningSessionAsync(
                    someSigningSession, someParticipants, randomCancellationToken);

            SigningSessionClientValidationException actualException =
                await Assert.ThrowsAsync<SigningSessionClientValidationException>(
                    createSigningSessionTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedException);
        }

        [Theory]
        [MemberData(nameof(DependencyExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyExceptionOnCreateIfDependencyErrorOccursAsync(
            Xeption dependencyException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            var someSigningSession = new SigningSession();
            var someParticipants = new List<Participant>();

            var expectedException =
                new SigningSessionClientDependencyException(
                    message: "Signing session client dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.signingRequestCoordinationServiceMock.Setup(service =>
                service.CreateSigningSessionAsync(
                    someSigningSession, someParticipants, randomCancellationToken))
                        .ThrowsAsync(dependencyException);

            // when
            ValueTask<SigningSession> createSigningSessionTask =
                this.signingSessionsClient.CreateSigningSessionAsync(
                    someSigningSession, someParticipants, randomCancellationToken);

            SigningSessionClientDependencyException actualException =
                await Assert.ThrowsAsync<SigningSessionClientDependencyException>(
                    createSigningSessionTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedException);
        }
    }
}
