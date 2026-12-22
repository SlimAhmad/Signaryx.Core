// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Foundations.AuditEvents.Exceptions;
using Signaryx.Core.Models.Services.Processings.AuditEvents.Exceptions;
using Xeptions;

namespace Signaryx.Core.Services.Processings.AuditEvents
{
    internal partial class AuditEventProcessingService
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
            catch (NullAuditEventProcessingException nullAuditEventProcessingException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullAuditEventProcessingException);
            }
            catch (InvalidAuditEventProcessingException invalidAuditEventProcessingException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidAuditEventProcessingException);
            }
            catch (AuditEventValidationException auditEventValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(auditEventValidationException);
            }
            catch (AuditEventDependencyValidationException auditEventDependencyValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(auditEventDependencyValidationException);
            }
            catch (AuditEventDependencyException auditEventDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(auditEventDependencyException);
            }
            catch (AuditEventServiceException auditEventServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(auditEventServiceException);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception serviceException)
            {
                var failedAuditEventProcessingServiceException =
                    new FailedAuditEventProcessingServiceException(
                        message: "Failed audit event processing service error occurred, contact support.",
                        innerException: serviceException,
                        data: serviceException.Data);

                throw await CreateAndLogServiceExceptionAsync(
                    failedAuditEventProcessingServiceException);
            }
        }

        private async ValueTask<AuditEventProcessingValidationException>
            CreateAndLogValidationExceptionAsync(Xeption exception)
        {
            var auditEventProcessingValidationException =
                new AuditEventProcessingValidationException(
                    message: "Audit event processing validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(auditEventProcessingValidationException);

            return auditEventProcessingValidationException;
        }

        private async ValueTask<AuditEventProcessingDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var auditEventProcessingDependencyValidationException =
                new AuditEventProcessingDependencyValidationException(
                    message: "Audit event processing dependency validation error occurred, "
                        + "fix the errors and try again.",
                    innerException: exception.InnerException as Xeption);

            await this.loggingBroker.LogErrorAsync(auditEventProcessingDependencyValidationException);

            return auditEventProcessingDependencyValidationException;
        }

        private async ValueTask<AuditEventProcessingDependencyException>
            CreateAndLogDependencyExceptionAsync(Xeption exception)
        {
            var auditEventProcessingDependencyException =
                new AuditEventProcessingDependencyException(
                    message: "Audit event processing dependency error occurred, contact support.",
                    innerException: exception.InnerException as Xeption);

            await this.loggingBroker.LogErrorAsync(auditEventProcessingDependencyException);

            return auditEventProcessingDependencyException;
        }

        private async ValueTask<AuditEventProcessingServiceException>
            CreateAndLogServiceExceptionAsync(Xeption exception)
        {
            var auditEventProcessingServiceException =
                new AuditEventProcessingServiceException(
                    message: "Audit event processing service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(auditEventProcessingServiceException);

            return auditEventProcessingServiceException;
        }
    }
}
