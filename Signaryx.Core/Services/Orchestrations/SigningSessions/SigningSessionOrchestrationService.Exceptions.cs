// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions.Exceptions;
using Signaryx.Core.Models.Services.Processings.AuditEvents.Exceptions;
using Signaryx.Core.Models.Services.Processings.Participants.Exceptions;
using Signaryx.Core.Models.Services.Processings.SigningSessions.Exceptions;
using Xeptions;

namespace Signaryx.Core.Services.Orchestrations.SigningSessions
{
    internal partial class SigningSessionOrchestrationService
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
            catch (NullSigningSessionOrchestrationException nullSigningSessionOrchestrationException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullSigningSessionOrchestrationException);
            }
            catch (InvalidSigningSessionOrchestrationException invalidSigningSessionOrchestrationException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidSigningSessionOrchestrationException);
            }
            catch (SigningSessionProcessingValidationException signingSessionProcessingValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(signingSessionProcessingValidationException);
            }
            catch (
                SigningSessionProcessingDependencyValidationException
                    signingSessionProcessingDependencyValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    signingSessionProcessingDependencyValidationException);
            }
            catch (ParticipantProcessingValidationException participantProcessingValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(participantProcessingValidationException);
            }
            catch (
                ParticipantProcessingDependencyValidationException participantProcessingDependencyValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    participantProcessingDependencyValidationException);
            }
            catch (AuditEventProcessingValidationException auditEventProcessingValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(auditEventProcessingValidationException);
            }
            catch (AuditEventProcessingDependencyValidationException auditEventProcessingDependencyValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    auditEventProcessingDependencyValidationException);
            }
            catch (SigningSessionProcessingDependencyException signingSessionProcessingDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(signingSessionProcessingDependencyException);
            }
            catch (SigningSessionProcessingServiceException signingSessionProcessingServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(signingSessionProcessingServiceException);
            }
            catch (ParticipantProcessingDependencyException participantProcessingDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(participantProcessingDependencyException);
            }
            catch (ParticipantProcessingServiceException participantProcessingServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(participantProcessingServiceException);
            }
            catch (AuditEventProcessingDependencyException auditEventProcessingDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(auditEventProcessingDependencyException);
            }
            catch (AuditEventProcessingServiceException auditEventProcessingServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(auditEventProcessingServiceException);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception serviceException)
            {
                var failedSigningSessionOrchestrationServiceException =
                    new FailedSigningSessionOrchestrationServiceException(
                        message: "Failed signing session orchestration service error occurred, contact support.",
                        innerException: serviceException,
                        data: serviceException.Data);

                throw await CreateAndLogServiceExceptionAsync(
                    failedSigningSessionOrchestrationServiceException);
            }
        }

        private async ValueTask<SigningSessionOrchestrationValidationException>
            CreateAndLogValidationExceptionAsync(Xeption exception)
        {
            var signingSessionOrchestrationValidationException =
                new SigningSessionOrchestrationValidationException(
                    message: "Signing session orchestration validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(signingSessionOrchestrationValidationException);

            return signingSessionOrchestrationValidationException;
        }

        private async ValueTask<SigningSessionOrchestrationDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var signingSessionOrchestrationDependencyValidationException =
                new SigningSessionOrchestrationDependencyValidationException(
                    message: "Signing session orchestration dependency validation error occurred, "
                        + "fix the errors and try again.",
                    innerException: exception.InnerException as Xeption);

            await this.loggingBroker.LogErrorAsync(signingSessionOrchestrationDependencyValidationException);

            return signingSessionOrchestrationDependencyValidationException;
        }

        private async ValueTask<SigningSessionOrchestrationDependencyException>
            CreateAndLogDependencyExceptionAsync(Xeption exception)
        {
            var signingSessionOrchestrationDependencyException =
                new SigningSessionOrchestrationDependencyException(
                    message: "Signing session orchestration dependency error occurred, contact support.",
                    innerException: exception.InnerException as Xeption);

            await this.loggingBroker.LogErrorAsync(signingSessionOrchestrationDependencyException);

            return signingSessionOrchestrationDependencyException;
        }

        private async ValueTask<SigningSessionOrchestrationServiceException>
            CreateAndLogServiceExceptionAsync(Xeption exception)
        {
            var signingSessionOrchestrationServiceException =
                new SigningSessionOrchestrationServiceException(
                    message: "Signing session orchestration service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(signingSessionOrchestrationServiceException);

            return signingSessionOrchestrationServiceException;
        }
    }
}
