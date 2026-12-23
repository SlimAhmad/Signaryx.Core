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
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Foundations.SigningSessions.Exceptions;
using Signaryx.Core.Models.Services.Processings.SigningSessions.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Processings.SigningSessions
{
    public partial class SigningSessionProcessingServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnEnsureIfSigningSessionIsNullAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningSession nullSigningSession = null;

            var nullSigningSessionProcessingException =
                new NullSigningSessionProcessingException(
                    message: "Signing session is null.");

            var expectedException =
                new SigningSessionProcessingValidationException(
                    message: "Signing session processing validation error occurred, fix the errors and try again.",
                    innerException: nullSigningSessionProcessingException);

            // when
            ValueTask<SigningSession> ensureSigningSessionTask =
                this.signingSessionProcessingService.EnsureSigningSessionAsync(
                    nullSigningSession, randomCancellationToken);

            SigningSessionProcessingValidationException actualException =
                await Assert.ThrowsAsync<SigningSessionProcessingValidationException>(
                    ensureSigningSessionTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowValidationExceptionOnEnsureIfExistingSigningSessionDiffersAndLogItAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningSession someSigningSession = CreateRandomSigningSession();
            SigningSession differentSigningSession = CreateRandomSigningSession();
            differentSigningSession.Id = someSigningSession.Id;

            var alreadyExistsSigningSessionException =
                new AlreadyExistsSigningSessionException(
                    message: GetRandomString(),
                    innerException: new Exception(),
                    data: new Dictionary<string, object>());

            var signingSessionDependencyValidationException =
                new SigningSessionDependencyValidationException(
                    message: GetRandomString(),
                    innerException: alreadyExistsSigningSessionException);

            var invalidSigningSessionProcessingException =
                new InvalidSigningSessionProcessingException(
                    message: "Signing session is invalid, fix the errors and try again.");

            invalidSigningSessionProcessingException.AddData(
                key: nameof(SigningSession.TenantId),
                values: "Does not match the existing signing session");

            invalidSigningSessionProcessingException.AddData(
                key: nameof(SigningSession.DocumentId),
                values: "Does not match the existing signing session");

            invalidSigningSessionProcessingException.AddData(
                key: nameof(SigningSession.DocumentHash),
                values: "Does not match the existing signing session");

            invalidSigningSessionProcessingException.AddData(
                key: nameof(SigningSession.ExpirationDate),
                values: "Does not match the existing signing session");

            invalidSigningSessionProcessingException.AddData(
                key: nameof(SigningSession.ProviderName),
                values: "Does not match the existing signing session");

            invalidSigningSessionProcessingException.AddData(
                key: nameof(SigningSession.CreatedBy),
                values: "Does not match the existing signing session");

            var expectedException =
                new SigningSessionProcessingValidationException(
                    message: "Signing session processing validation error occurred, fix the errors and try again.",
                    innerException: invalidSigningSessionProcessingException);

            this.signingSessionServiceMock.Setup(service =>
                service.AddSigningSessionAsync(someSigningSession, randomCancellationToken))
                    .ThrowsAsync(signingSessionDependencyValidationException);

            this.signingSessionServiceMock.Setup(service =>
                service.RetrieveSigningSessionByIdAsync(someSigningSession.Id, randomCancellationToken))
                    .ReturnsAsync(differentSigningSession);

            // when
            ValueTask<SigningSession> ensureSigningSessionTask =
                this.signingSessionProcessingService.EnsureSigningSessionAsync(
                    someSigningSession, randomCancellationToken);

            SigningSessionProcessingValidationException actualException =
                await Assert.ThrowsAsync<SigningSessionProcessingValidationException>(
                    ensureSigningSessionTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingSessionServiceMock.Verify(service =>
                service.AddSigningSessionAsync(someSigningSession, randomCancellationToken),
                    Times.Once);

            this.signingSessionServiceMock.Verify(service =>
                service.RetrieveSigningSessionByIdAsync(someSigningSession.Id, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
