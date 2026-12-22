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
using Signaryx.Core.Models.Services.Foundations.SignatureFields.Exceptions;
using Xeptions;

namespace Signaryx.Core.Services.Foundations.SignatureFields
{
    internal partial class SignatureFieldService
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
            catch (NullSignatureFieldException nullSignatureFieldException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullSignatureFieldException);
            }
            catch (InvalidSignatureFieldException invalidSignatureFieldException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidSignatureFieldException);
            }
            catch (NotFoundSignatureFieldException notFoundSignatureFieldException)
            {
                throw await CreateAndLogValidationExceptionAsync(notFoundSignatureFieldException);
            }
            catch (DbException dbException)
            {
                var failedStorageSignatureFieldException =
                    new FailedStorageSignatureFieldException(
                        message: "Failed signature field storage error occurred, contact support.",
                        innerException: dbException,
                        data: dbException.Data);

                throw await CreateAndLogCriticalDependencyExceptionAsync(
                    failedStorageSignatureFieldException);
            }
            catch (DuplicateKeyException duplicateKeyException)
            {
                var alreadyExistsSignatureFieldException =
                    new AlreadyExistsSignatureFieldException(
                        message: "Signature field with the same id already exists.",
                        innerException: duplicateKeyException,
                        data: duplicateKeyException.Data);

                throw await CreateAndLogDependencyValidationExceptionAsync(
                    alreadyExistsSignatureFieldException);
            }
            catch (DbUpdateConcurrencyException dbUpdateConcurrencyException)
            {
                var lockedSignatureFieldException =
                    new LockedSignatureFieldException(
                        message: "Signature field was changed by another request, try again.",
                        innerException: dbUpdateConcurrencyException,
                        data: dbUpdateConcurrencyException.Data);

                throw await CreateAndLogDependencyValidationExceptionAsync(
                    lockedSignatureFieldException);
            }
            catch (DbUpdateException dbUpdateException)
            {
                var failedStorageSignatureFieldException =
                    new FailedStorageSignatureFieldException(
                        message: "Failed signature field storage error occurred, contact support.",
                        innerException: dbUpdateException,
                        data: dbUpdateException.Data);

                throw await CreateAndLogDependencyExceptionAsync(
                    failedStorageSignatureFieldException);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested is false)
            {
                var timeoutException =
                    new TimeoutException("The dependency operation timed out.");

                var timeoutSignatureFieldException =
                    new TimeoutSignatureFieldException(
                        message: "Failed signature field timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(
                    timeoutSignatureFieldException);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception serviceException)
            {
                var failedSignatureFieldServiceException =
                    new FailedSignatureFieldServiceException(
                        message: "Failed signature field service error occurred, contact support.",
                        innerException: serviceException,
                        data: serviceException.Data);

                throw await CreateAndLogServiceExceptionAsync(
                    failedSignatureFieldServiceException);
            }
        }

        private async ValueTask<SignatureFieldValidationException>
            CreateAndLogValidationExceptionAsync(Xeption exception)
        {
            var signatureFieldValidationException =
                new SignatureFieldValidationException(
                    message: "Signature field validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(signatureFieldValidationException);

            return signatureFieldValidationException;
        }

        private async ValueTask<SignatureFieldDependencyException>
            CreateAndLogCriticalDependencyExceptionAsync(Xeption exception)
        {
            var signatureFieldDependencyException =
                new SignatureFieldDependencyException(
                    message: "Signature field dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogCriticalAsync(signatureFieldDependencyException);

            return signatureFieldDependencyException;
        }

        private async ValueTask<SignatureFieldDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var signatureFieldDependencyValidationException =
                new SignatureFieldDependencyValidationException(
                    message: "Signature field dependency validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(signatureFieldDependencyValidationException);

            return signatureFieldDependencyValidationException;
        }

        private async ValueTask<SignatureFieldDependencyException>
            CreateAndLogDependencyExceptionAsync(Xeption exception)
        {
            var signatureFieldDependencyException =
                new SignatureFieldDependencyException(
                    message: "Signature field dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(signatureFieldDependencyException);

            return signatureFieldDependencyException;
        }

        private async ValueTask<SignatureFieldServiceException>
            CreateAndLogServiceExceptionAsync(Xeption exception)
        {
            var signatureFieldServiceException =
                new SignatureFieldServiceException(
                    message: "Signature field service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(signatureFieldServiceException);

            return signatureFieldServiceException;
        }
    }
}
