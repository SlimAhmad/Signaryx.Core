// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Foundations.Participants.Exceptions;
using Signaryx.Core.Models.Services.Foundations.SigningReminders.Exceptions;
using Signaryx.Core.Models.Services.Foundations.SigningSessions.Exceptions;
using Signaryx.Core.Models.Services.Orchestrations.SigningReminders.Exceptions;
using Xeptions;

namespace Signaryx.Core.Services.Orchestrations.SigningReminders
{
    internal partial class SigningReminderOrchestrationService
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
            catch (InvalidSigningReminderOrchestrationException invalidSigningReminderOrchestrationException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidSigningReminderOrchestrationException);
            }
            catch (SigningSessionValidationException signingSessionValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(signingSessionValidationException);
            }
            catch (SigningSessionDependencyValidationException signingSessionDependencyValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(signingSessionDependencyValidationException);
            }
            catch (ParticipantValidationException participantValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(participantValidationException);
            }
            catch (ParticipantDependencyValidationException participantDependencyValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(participantDependencyValidationException);
            }
            catch (SigningReminderValidationException signingReminderValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(signingReminderValidationException);
            }
            catch (SigningReminderDependencyValidationException signingReminderDependencyValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    signingReminderDependencyValidationException);
            }
            catch (SigningSessionDependencyException signingSessionDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(signingSessionDependencyException);
            }
            catch (SigningSessionServiceException signingSessionServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(signingSessionServiceException);
            }
            catch (ParticipantDependencyException participantDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(participantDependencyException);
            }
            catch (ParticipantServiceException participantServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(participantServiceException);
            }
            catch (SigningReminderDependencyException signingReminderDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(signingReminderDependencyException);
            }
            catch (SigningReminderServiceException signingReminderServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(signingReminderServiceException);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception serviceException)
            {
                var failedSigningReminderOrchestrationServiceException =
                    new FailedSigningReminderOrchestrationServiceException(
                        message: "Failed signing reminder orchestration service error occurred, contact support.",
                        innerException: serviceException,
                        data: serviceException.Data);

                throw await CreateAndLogServiceExceptionAsync(
                    failedSigningReminderOrchestrationServiceException);
            }
        }

        private async ValueTask<SigningReminderOrchestrationValidationException>
            CreateAndLogValidationExceptionAsync(Xeption exception)
        {
            var signingReminderOrchestrationValidationException =
                new SigningReminderOrchestrationValidationException(
                    message: "Signing reminder orchestration validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(signingReminderOrchestrationValidationException);

            return signingReminderOrchestrationValidationException;
        }

        private async ValueTask<SigningReminderOrchestrationDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var signingReminderOrchestrationDependencyValidationException =
                new SigningReminderOrchestrationDependencyValidationException(
                    message: "Signing reminder orchestration dependency validation error occurred, "
                        + "fix the errors and try again.",
                    innerException: exception.InnerException as Xeption);

            await this.loggingBroker.LogErrorAsync(signingReminderOrchestrationDependencyValidationException);

            return signingReminderOrchestrationDependencyValidationException;
        }

        private async ValueTask<SigningReminderOrchestrationDependencyException>
            CreateAndLogDependencyExceptionAsync(Xeption exception)
        {
            var signingReminderOrchestrationDependencyException =
                new SigningReminderOrchestrationDependencyException(
                    message: "Signing reminder orchestration dependency error occurred, contact support.",
                    innerException: exception.InnerException as Xeption);

            await this.loggingBroker.LogErrorAsync(signingReminderOrchestrationDependencyException);

            return signingReminderOrchestrationDependencyException;
        }

        private async ValueTask<SigningReminderOrchestrationServiceException>
            CreateAndLogServiceExceptionAsync(Xeption exception)
        {
            var signingReminderOrchestrationServiceException =
                new SigningReminderOrchestrationServiceException(
                    message: "Signing reminder orchestration service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(signingReminderOrchestrationServiceException);

            return signingReminderOrchestrationServiceException;
        }
    }
}
