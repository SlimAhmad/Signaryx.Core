// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Foundations.Participants.Exceptions;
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
            catch (NotFoundParticipantProcessingException notFoundParticipantProcessingException)
            {
                throw await CreateAndLogValidationExceptionAsync(notFoundParticipantProcessingException);
            }
            catch (ParticipantValidationException participantValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(participantValidationException);
            }
            catch (ParticipantDependencyValidationException participantDependencyValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(participantDependencyValidationException);
            }
            catch (ParticipantDependencyException participantDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(participantDependencyException);
            }
            catch (ParticipantServiceException participantServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(participantServiceException);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception serviceException)
            {
                var failedParticipantProcessingServiceException =
                    new FailedParticipantProcessingServiceException(
                        message: "Failed participant processing service error occurred, contact support.",
                        innerException: serviceException,
                        data: serviceException.Data);

                throw await CreateAndLogServiceExceptionAsync(
                    failedParticipantProcessingServiceException);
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

        private async ValueTask<ParticipantProcessingDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var participantProcessingDependencyValidationException =
                new ParticipantProcessingDependencyValidationException(
                    message: "Participant processing dependency validation error occurred, "
                        + "fix the errors and try again.",
                    innerException: exception.InnerException as Xeption);

            await this.loggingBroker.LogErrorAsync(participantProcessingDependencyValidationException);

            return participantProcessingDependencyValidationException;
        }

        private async ValueTask<ParticipantProcessingDependencyException>
            CreateAndLogDependencyExceptionAsync(Xeption exception)
        {
            var participantProcessingDependencyException =
                new ParticipantProcessingDependencyException(
                    message: "Participant processing dependency error occurred, contact support.",
                    innerException: exception.InnerException as Xeption);

            await this.loggingBroker.LogErrorAsync(participantProcessingDependencyException);

            return participantProcessingDependencyException;
        }

        private async ValueTask<ParticipantProcessingServiceException>
            CreateAndLogServiceExceptionAsync(Xeption exception)
        {
            var participantProcessingServiceException =
                new ParticipantProcessingServiceException(
                    message: "Participant processing service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(participantProcessingServiceException);

            return participantProcessingServiceException;
        }
    }
}
