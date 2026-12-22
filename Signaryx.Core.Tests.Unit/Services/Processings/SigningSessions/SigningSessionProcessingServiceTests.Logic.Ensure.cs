// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Foundations.SigningSessions.Exceptions;

namespace Signaryx.Core.Tests.Unit.Services.Processings.SigningSessions
{
    public partial class SigningSessionProcessingServiceTests
    {
        [Fact]
        public async Task ShouldAddSigningSessionOnEnsureAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningSession inputSigningSession = CreateRandomSigningSession();
            SigningSession addedSigningSession = inputSigningSession.DeepClone();
            SigningSession expectedSigningSession = addedSigningSession.DeepClone();

            this.signingSessionServiceMock.Setup(service =>
                service.AddSigningSessionAsync(inputSigningSession, randomCancellationToken))
                    .ReturnsAsync(addedSigningSession);

            // when
            SigningSession actualSigningSession =
                await this.signingSessionProcessingService.EnsureSigningSessionAsync(
                    inputSigningSession, randomCancellationToken);

            // then
            actualSigningSession.Should().BeEquivalentTo(expectedSigningSession);

            this.signingSessionServiceMock.Verify(service =>
                service.AddSigningSessionAsync(inputSigningSession, randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldReturnExistingSigningSessionOnEnsureAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningSession inputSigningSession = CreateRandomSigningSession();
            SigningSession retrievedSigningSession = inputSigningSession.DeepClone();
            retrievedSigningSession.Status = SigningSessionStatus.InProgress;
            retrievedSigningSession.CreatedDate = GetRandomDateTimeOffset();
            SigningSession expectedSigningSession = retrievedSigningSession.DeepClone();

            var alreadyExistsSigningSessionException =
                new AlreadyExistsSigningSessionException(
                    message: GetRandomString(),
                    innerException: new Exception(),
                    data: new Dictionary<string, object>());

            var signingSessionDependencyValidationException =
                new SigningSessionDependencyValidationException(
                    message: GetRandomString(),
                    innerException: alreadyExistsSigningSessionException);

            this.signingSessionServiceMock.Setup(service =>
                service.AddSigningSessionAsync(inputSigningSession, randomCancellationToken))
                    .ThrowsAsync(signingSessionDependencyValidationException);

            this.signingSessionServiceMock.Setup(service =>
                service.RetrieveSigningSessionByIdAsync(inputSigningSession.Id, randomCancellationToken))
                    .ReturnsAsync(retrievedSigningSession);

            // when
            SigningSession actualSigningSession =
                await this.signingSessionProcessingService.EnsureSigningSessionAsync(
                    inputSigningSession, randomCancellationToken);

            // then
            actualSigningSession.Should().BeEquivalentTo(expectedSigningSession);

            this.signingSessionServiceMock.Verify(service =>
                service.AddSigningSessionAsync(inputSigningSession, randomCancellationToken),
                    Times.Once);

            this.signingSessionServiceMock.Verify(service =>
                service.RetrieveSigningSessionByIdAsync(inputSigningSession.Id, randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
