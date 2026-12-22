// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Processings.Participants.Exceptions;
using Xeptions;

namespace Signaryx.Core.Services.Processings.Participants
{
    internal partial class ParticipantProcessingService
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
            catch (NullParticipantProcessingException nullParticipantProcessingException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullParticipantProcessingException);
            }
            catch (InvalidParticipantProcessingException invalidParticipantProcessingException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidParticipantProcessingException);
            }
        }

        private async ValueTask<ParticipantProcessingValidationException>
            CreateAndLogValidationExceptionAsync(Xeption exception)
        {
            var participantProcessingValidationException =
                new ParticipantProcessingValidationException(
                    message: "Participant processing validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(participantProcessingValidationException);

            return participantProcessingValidationException;
        }
    }
}
