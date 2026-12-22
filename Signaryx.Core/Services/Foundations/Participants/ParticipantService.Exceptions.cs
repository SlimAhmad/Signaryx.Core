// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Data.Common;
using System.Threading;
using System.Threading.Tasks;
using EFxceptions.Models.Exceptions;
using Microsoft.EntityFrameworkCore;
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
            catch (NotFoundParticipantException notFoundParticipantException)
            {
                throw await CreateAndLogValidationExceptionAsync(notFoundParticipantException);
            }
            catch (DbException dbException)
            {
                var failedStorageParticipantException =
                    new FailedStorageParticipantException(
                        message: "Failed participant storage error occurred, contact support.",
                        innerException: dbException,
                        data: dbException.Data);

                throw await CreateAndLogCriticalDependencyExceptionAsync(
                    failedStorageParticipantException);
            }
            catch (DuplicateKeyException duplicateKeyException)
            {
                var alreadyExistsParticipantException =
                    new AlreadyExistsParticipantException(
                        message: "Participant with the same id already exists.",
                        innerException: duplicateKeyException,
                        data: duplicateKeyException.Data);

                throw await CreateAndLogDependencyValidationExceptionAsync(
                    alreadyExistsParticipantException);
            }
            catch (DbUpdateConcurrencyException dbUpdateConcurrencyException)
            {
                var lockedParticipantException =
                    new LockedParticipantException(
                        message: "Participant was changed by another request, try again.",
                        innerException: dbUpdateConcurrencyException,
                        data: dbUpdateConcurrencyException.Data);

                throw await CreateAndLogDependencyValidationExceptionAsync(
                    lockedParticipantException);
            }
            catch (DbUpdateException dbUpdateException)
            {
                var failedStorageParticipantException =
                    new FailedStorageParticipantException(
                        message: "Failed participant storage error occurred, contact support.",
                        innerException: dbUpdateException,
                        data: dbUpdateException.Data);

                throw await CreateAndLogDependencyExceptionAsync(
                    failedStorageParticipantException);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested is false)
            {
                var timeoutException =
                    new TimeoutException("The dependency operation timed out.");

                var timeoutParticipantException =
                    new TimeoutParticipantException(
                        message: "Failed participant timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(
                    timeoutParticipantException);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception serviceException)
            {
                var failedParticipantServiceException =
                    new FailedParticipantServiceException(
                        message: "Failed participant service error occurred, contact support.",
                        innerException: serviceException,
                        data: serviceException.Data);

                throw await CreateAndLogServiceExceptionAsync(
                    failedParticipantServiceException);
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

        private async ValueTask<ParticipantDependencyException>
            CreateAndLogCriticalDependencyExceptionAsync(Xeption exception)
        {
            var participantDependencyException =
                new ParticipantDependencyException(
                    message: "Participant dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogCriticalAsync(participantDependencyException);

            return participantDependencyException;
        }

        private async ValueTask<ParticipantDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var participantDependencyValidationException =
                new ParticipantDependencyValidationException(
                    message: "Participant dependency validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(participantDependencyValidationException);

            return participantDependencyValidationException;
        }

        private async ValueTask<ParticipantDependencyException>
            CreateAndLogDependencyExceptionAsync(Xeption exception)
        {
            var participantDependencyException =
                new ParticipantDependencyException(
                    message: "Participant dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(participantDependencyException);

            return participantDependencyException;
        }

        private async ValueTask<ParticipantServiceException>
            CreateAndLogServiceExceptionAsync(Xeption exception)
        {
            var participantServiceException =
                new ParticipantServiceException(
                    message: "Participant service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(participantServiceException);

            return participantServiceException;
        }
    }
}
