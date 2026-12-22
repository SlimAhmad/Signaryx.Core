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
using Signaryx.Core.Models.Clients.SigningSessions.Exceptions;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SignatureFields;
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
            var someSignatureFields = new List<SignatureField>();

            var expectedException =
                new SigningSessionClientValidationException(
                    message: "Signing session client validation error occurred, fix the errors and try again.",
                    innerException: validationException.InnerException as Xeption);

            this.signingRequestCoordinationServiceMock.Setup(service =>
                service.CreateSigningSessionAsync(
                    someSigningSession, someParticipants, someSignatureFields, randomCancellationToken))
                        .ThrowsAsync(validationException);

            // when
            ValueTask<SigningSession> createSigningSessionTask =
                this.signingSessionsClient.CreateSigningSessionAsync(
                    someSigningSession, someParticipants, someSignatureFields, randomCancellationToken);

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
            var someSignatureFields = new List<SignatureField>();

            var expectedException =
                new SigningSessionClientDependencyException(
                    message: "Signing session client dependency error occurred, contact support.",
                    innerException: dependencyException.InnerException as Xeption);

            this.signingRequestCoordinationServiceMock.Setup(service =>
                service.CreateSigningSessionAsync(
                    someSigningSession, someParticipants, someSignatureFields, randomCancellationToken))
                        .ThrowsAsync(dependencyException);

            // when
            ValueTask<SigningSession> createSigningSessionTask =
                this.signingSessionsClient.CreateSigningSessionAsync(
                    someSigningSession, someParticipants, someSignatureFields, randomCancellationToken);

            SigningSessionClientDependencyException actualException =
                await Assert.ThrowsAsync<SigningSessionClientDependencyException>(
                    createSigningSessionTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedException);
        }

        [Fact]
        public async Task ShouldThrowServiceExceptionOnCreateIfExceptionOccursAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            var someSigningSession = new SigningSession();
            var someParticipants = new List<Participant>();
            var someSignatureFields = new List<SignatureField>();
            var serviceException = new Exception(message: GetRandomString());

            var failedSigningSessionClientServiceException =
                new FailedSigningSessionClientServiceException(
                    message: "Failed signing session client service error occurred, contact support.",
                    innerException: serviceException,
                    data: serviceException.Data);

            var expectedException =
                new SigningSessionClientServiceException(
                    message: "Signing session client service error occurred, contact support.",
                    innerException: failedSigningSessionClientServiceException);

            this.signingRequestCoordinationServiceMock.Setup(service =>
                service.CreateSigningSessionAsync(
                    someSigningSession, someParticipants, someSignatureFields, randomCancellationToken))
                        .ThrowsAsync(serviceException);

            // when
            ValueTask<SigningSession> createSigningSessionTask =
                this.signingSessionsClient.CreateSigningSessionAsync(
                    someSigningSession, someParticipants, someSignatureFields, randomCancellationToken);

            SigningSessionClientServiceException actualException =
                await Assert.ThrowsAsync<SigningSessionClientServiceException>(
                    createSigningSessionTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedException);
        }

        [Fact]
        public async Task ShouldRethrowOperationCanceledExceptionOnCreateIfCanceledAsync()
        {
            // given
            var canceledToken = new CancellationToken(canceled: true);
            var someSigningSession = new SigningSession();
            var someParticipants = new List<Participant>();
            var someSignatureFields = new List<SignatureField>();
            var expectedException = new OperationCanceledException();

            this.signingRequestCoordinationServiceMock.Setup(service =>
                service.CreateSigningSessionAsync(
                    someSigningSession, someParticipants, someSignatureFields, canceledToken))
                        .ThrowsAsync(expectedException);

            // when
            ValueTask<SigningSession> createSigningSessionTask =
                this.signingSessionsClient.CreateSigningSessionAsync(
                    someSigningSession, someParticipants, someSignatureFields, canceledToken);

            OperationCanceledException actualException =
                await Assert.ThrowsAsync<OperationCanceledException>(
                    createSigningSessionTask.AsTask);

            // then
            actualException.Should().BeSameAs(expectedException);
        }
    }
}
