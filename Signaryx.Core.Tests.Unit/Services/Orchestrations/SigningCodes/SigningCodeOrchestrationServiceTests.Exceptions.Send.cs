// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Orchestrations.SigningCodes.Exceptions;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Services.Orchestrations.SigningCodes
{
    public partial class SigningCodeOrchestrationServiceTests
    {
        [Theory]
        [MemberData(nameof(DependencyValidationExceptions), DisableDiscoveryEnumeration = true)]
        public async Task ShouldThrowDependencyValidationExceptionOnSendIfDependencyIsInvalidAndLogItAsync(
            Xeption dependencyValidationException)
        {
            // given
            CancellationToken randomCancellationToken =
                TestContext.Current.CancellationToken;

            Participant someParticipant = CreateRandomParticipant();

            var expectedException =
                new SigningCodeOrchestrationDependencyValidationException(
                    message: "Signing code orchestration dependency validation error occurred, fix the errors and try again.",
                    innerException: dependencyValidationException.InnerException as Xeption);

            this.signingCodeServiceMock.Setup(service =>
                service.RetrieveSigningCodesByParticipantIdAsync(someParticipant.Id, randomCancellationToken))
                    .ThrowsAsync(dependencyValidationException);

            // when
            ValueTask<DateTimeOffset> sendSigningCodeTask =
                this.signingCodeOrchestrationService.SendSigningCodeAsync(
                    someParticipant, randomCancellationToken);

            SigningCodeOrchestrationDependencyValidationException actualException =
                await Assert.ThrowsAsync<SigningCodeOrchestrationDependencyValidationException>(
                    sendSigningCodeTask.AsTask);

            // then
            actualException.Should()
                .BeEquivalentTo(expectedException);

            this.signingCodeServiceMock.Verify(service =>
                service.RetrieveSigningCodesByParticipantIdAsync(someParticipant.Id, randomCancellationToken),
                    Times.Once);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.Is(SameExceptionAs(
                    expectedException))),
                        Times.Once);

            VerifyNoOtherCalls();
        }
    }
}
