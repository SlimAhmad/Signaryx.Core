// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Force.DeepCloner;
using Moq;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;

namespace Signaryx.Core.Tests.Unit.Services.Processings.SigningSessions
{
    public partial class SigningSessionProcessingServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveSigningSessionByIdAsync()
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            SigningSession retrievedSigningSession = CreateRandomSigningSession();
            Guid inputSigningSessionId = retrievedSigningSession.Id;
            SigningSession expectedSigningSession = retrievedSigningSession.DeepClone();

            this.signingSessionServiceMock.Setup(service =>
                service.RetrieveSigningSessionByIdAsync(inputSigningSessionId, randomCancellationToken))
                    .ReturnsAsync(retrievedSigningSession);

            // when
            SigningSession actualSigningSession =
                await this.signingSessionProcessingService.RetrieveSigningSessionByIdAsync(
                    inputSigningSessionId, randomCancellationToken);

            // then
            actualSigningSession.Should().BeEquivalentTo(expectedSigningSession);

            this.signingSessionServiceMock.Verify(service =>
                service.RetrieveSigningSessionByIdAsync(inputSigningSessionId, randomCancellationToken),
                    Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
