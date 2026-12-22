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
using Signaryx.Core.Models.Services.Foundations.AuditEvents.Exceptions;
using Xeptions;

namespace Signaryx.Core.Services.Foundations.AuditEvents
{
    internal partial class AuditEventService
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
            catch (NullAuditEventException nullAuditEventException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullAuditEventException);
            }
            catch (InvalidAuditEventException invalidAuditEventException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidAuditEventException);
            }
            catch (DbException dbException)
            {
                var failedStorageAuditEventException =
                    new FailedStorageAuditEventException(
                        message: "Failed audit event storage error occurred, contact support.",
                        innerException: dbException,
                        data: dbException.Data);

                throw await CreateAndLogCriticalDependencyExceptionAsync(
                    failedStorageAuditEventException);
            }
            catch (DuplicateKeyException duplicateKeyException)
            {
                var alreadyExistsAuditEventException =
                    new AlreadyExistsAuditEventException(
                        message: "Audit event with the same id already exists.",
                        innerException: duplicateKeyException,
                        data: duplicateKeyException.Data);

                throw await CreateAndLogDependencyValidationExceptionAsync(
                    alreadyExistsAuditEventException);
            }
            catch (DuplicateKeyWithUniqueIndexException duplicateKeyWithUniqueIndexException)
            {
                var alreadyExistsAuditEventException =
                    new AlreadyExistsAuditEventException(
                        message: "Audit event was recorded by another request, try again.",
                        innerException: duplicateKeyWithUniqueIndexException,
                        data: duplicateKeyWithUniqueIndexException.Data);

                throw await CreateAndLogDependencyValidationExceptionAsync(
                    alreadyExistsAuditEventException);
            }
            catch (DbUpdateException dbUpdateException)
            {
                var failedStorageAuditEventException =
                    new FailedStorageAuditEventException(
                        message: "Failed audit event storage error occurred, contact support.",
                        innerException: dbUpdateException,
                        data: dbUpdateException.Data);

                throw await CreateAndLogDependencyExceptionAsync(
                    failedStorageAuditEventException);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested is false)
            {
                var timeoutException =
                    new TimeoutException("The dependency operation timed out.");

                var timeoutAuditEventException =
                    new TimeoutAuditEventException(
                        message: "Failed audit event timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(
                    timeoutAuditEventException);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception serviceException)
            {
                var failedAuditEventServiceException =
                    new FailedAuditEventServiceException(
                        message: "Failed audit event service error occurred, contact support.",
                        innerException: serviceException,
                        data: serviceException.Data);

                throw await CreateAndLogServiceExceptionAsync(
                    failedAuditEventServiceException);
            }
        }

        private async ValueTask<AuditEventValidationException>
            CreateAndLogValidationExceptionAsync(Xeption exception)
        {
            var auditEventValidationException =
                new AuditEventValidationException(
                    message: "Audit event validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(auditEventValidationException);

            return auditEventValidationException;
        }

        private async ValueTask<AuditEventDependencyException>
            CreateAndLogCriticalDependencyExceptionAsync(Xeption exception)
        {
            var auditEventDependencyException =
                new AuditEventDependencyException(
                    message: "Audit event dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogCriticalAsync(auditEventDependencyException);

            return auditEventDependencyException;
        }

        private async ValueTask<AuditEventDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var auditEventDependencyValidationException =
                new AuditEventDependencyValidationException(
                    message: "Audit event dependency validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(auditEventDependencyValidationException);

            return auditEventDependencyValidationException;
        }

        private async ValueTask<AuditEventDependencyException>
            CreateAndLogDependencyExceptionAsync(Xeption exception)
        {
            var auditEventDependencyException =
                new AuditEventDependencyException(
                    message: "Audit event dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(auditEventDependencyException);

            return auditEventDependencyException;
        }

        private async ValueTask<AuditEventServiceException>
            CreateAndLogServiceExceptionAsync(Xeption exception)
        {
            var auditEventServiceException =
                new AuditEventServiceException(
                    message: "Audit event service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(auditEventServiceException);

            return auditEventServiceException;
        }
    }
}
