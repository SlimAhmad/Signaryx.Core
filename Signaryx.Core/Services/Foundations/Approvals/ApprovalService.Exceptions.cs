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
using Signaryx.Core.Models.Services.Foundations.Approvals.Exceptions;
using Xeptions;

namespace Signaryx.Core.Services.Foundations.Approvals
{
    internal partial class ApprovalService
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
            catch (NullApprovalException nullApprovalException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullApprovalException);
            }
            catch (InvalidApprovalException invalidApprovalException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidApprovalException);
            }
            catch (DbException dbException)
            {
                var failedStorageApprovalException =
                    new FailedStorageApprovalException(
                        message: "Failed approval storage error occurred, contact support.",
                        innerException: dbException,
                        data: dbException.Data);

                throw await CreateAndLogCriticalDependencyExceptionAsync(
                    failedStorageApprovalException);
            }
            catch (DuplicateKeyException duplicateKeyException)
            {
                var alreadyExistsApprovalException =
                    new AlreadyExistsApprovalException(
                        message: "Approval with the same id already exists.",
                        innerException: duplicateKeyException,
                        data: duplicateKeyException.Data);

                throw await CreateAndLogDependencyValidationExceptionAsync(
                    alreadyExistsApprovalException);
            }
            catch (DuplicateKeyWithUniqueIndexException duplicateKeyWithUniqueIndexException)
            {
                var alreadyExistsApprovalException =
                    new AlreadyExistsApprovalException(
                        message: "Document is already approved.",
                        innerException: duplicateKeyWithUniqueIndexException,
                        data: duplicateKeyWithUniqueIndexException.Data);

                throw await CreateAndLogDependencyValidationExceptionAsync(
                    alreadyExistsApprovalException);
            }
            catch (DbUpdateException dbUpdateException)
            {
                var failedStorageApprovalException =
                    new FailedStorageApprovalException(
                        message: "Failed approval storage error occurred, contact support.",
                        innerException: dbUpdateException,
                        data: dbUpdateException.Data);

                throw await CreateAndLogDependencyExceptionAsync(
                    failedStorageApprovalException);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested is false)
            {
                var timeoutException =
                    new TimeoutException("The dependency operation timed out.");

                var timeoutApprovalException =
                    new TimeoutApprovalException(
                        message: "Failed approval timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(
                    timeoutApprovalException);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception serviceException)
            {
                var failedApprovalServiceException =
                    new FailedApprovalServiceException(
                        message: "Failed approval service error occurred, contact support.",
                        innerException: serviceException,
                        data: serviceException.Data);

                throw await CreateAndLogServiceExceptionAsync(
                    failedApprovalServiceException);
            }
        }

        private async ValueTask<ApprovalValidationException>
            CreateAndLogValidationExceptionAsync(Xeption exception)
        {
            var approvalValidationException =
                new ApprovalValidationException(
                    message: "Approval validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(approvalValidationException);

            return approvalValidationException;
        }

        private async ValueTask<ApprovalDependencyException>
            CreateAndLogCriticalDependencyExceptionAsync(Xeption exception)
        {
            var approvalDependencyException =
                new ApprovalDependencyException(
                    message: "Approval dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogCriticalAsync(approvalDependencyException);

            return approvalDependencyException;
        }

        private async ValueTask<ApprovalDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var approvalDependencyValidationException =
                new ApprovalDependencyValidationException(
                    message: "Approval dependency validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(approvalDependencyValidationException);

            return approvalDependencyValidationException;
        }

        private async ValueTask<ApprovalDependencyException>
            CreateAndLogDependencyExceptionAsync(Xeption exception)
        {
            var approvalDependencyException =
                new ApprovalDependencyException(
                    message: "Approval dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(approvalDependencyException);

            return approvalDependencyException;
        }

        private async ValueTask<ApprovalServiceException>
            CreateAndLogServiceExceptionAsync(Xeption exception)
        {
            var approvalServiceException =
                new ApprovalServiceException(
                    message: "Approval service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(approvalServiceException);

            return approvalServiceException;
        }
    }
}
