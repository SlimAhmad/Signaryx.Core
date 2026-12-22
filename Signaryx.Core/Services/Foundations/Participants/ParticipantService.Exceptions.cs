// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Foundations.Participants.Exceptions;
using Xeptions;

namespace Signaryx.Core.Services.Foundations.Participants
{
    internal partial class ParticipantService
    {
        private delegate ValueTask<T> ReturningFunction<T>();

        private async ValueTask<T> TryCatch<T>(
            ReturningFunction<T> returningFunction,
            CancellationToken cancellationToken)
        {
            try
            {
                return await returningFunction();
            }
            catch (NullParticipantException nullParticipantException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullParticipantException);
            }
            catch (InvalidParticipantException invalidParticipantException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidParticipantException);
            }
        }

        private async ValueTask<ParticipantValidationException>
            CreateAndLogValidationExceptionAsync(Xeption exception)
        {
            var participantValidationException =
                new ParticipantValidationException(
                    message: "Participant validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(participantValidationException);

            return participantValidationException;
        }
    }
}
