// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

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
    }
}
