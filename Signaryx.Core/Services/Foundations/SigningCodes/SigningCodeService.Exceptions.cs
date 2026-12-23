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
using Signaryx.Core.Models.Services.Foundations.SigningCodes.Exceptions;
using Xeptions;

namespace Signaryx.Core.Services.Foundations.SigningCodes
{
    internal partial class SigningCodeService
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
            catch (NullSigningCodeException nullSigningCodeException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullSigningCodeException);
            }
            catch (InvalidSigningCodeException invalidSigningCodeException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidSigningCodeException);
            }
            catch (NotFoundSigningCodeException notFoundSigningCodeException)
            {
                throw await CreateAndLogValidationExceptionAsync(notFoundSigningCodeException);
            }
            catch (DbException dbException)
            {
                var failedStorageSigningCodeException =
                    new FailedStorageSigningCodeException(
                        message: "Failed signing code storage error occurred, contact support.",
                        innerException: dbException,
                        data: dbException.Data);

                throw await CreateAndLogCriticalDependencyExceptionAsync(
                    failedStorageSigningCodeException);
            }
            catch (DuplicateKeyException duplicateKeyException)
            {
                var alreadyExistsSigningCodeException =
                    new AlreadyExistsSigningCodeException(
                        message: "Signing code with the same id already exists.",
                        innerException: duplicateKeyException,
                        data: duplicateKeyException.Data);

                throw await CreateAndLogDependencyValidationExceptionAsync(
                    alreadyExistsSigningCodeException);
            }
            catch (DuplicateKeyWithUniqueIndexException duplicateKeyWithUniqueIndexException)
            {
                var alreadyExistsSigningCodeException =
                    new AlreadyExistsSigningCodeException(
                        message: "Another signing code was sent at the same moment.",
                        innerException: duplicateKeyWithUniqueIndexException,
                        data: duplicateKeyWithUniqueIndexException.Data);

                throw await CreateAndLogDependencyValidationExceptionAsync(
                    alreadyExistsSigningCodeException);
            }
            catch (DbUpdateConcurrencyException dbUpdateConcurrencyException)
            {
                var lockedSigningCodeException =
                    new LockedSigningCodeException(
                        message: "Signing code was changed by another request, try again.",
                        innerException: dbUpdateConcurrencyException,
                        data: dbUpdateConcurrencyException.Data);

                throw await CreateAndLogDependencyValidationExceptionAsync(
                    lockedSigningCodeException);
            }
            catch (DbUpdateException dbUpdateException)
            {
                var failedStorageSigningCodeException =
                    new FailedStorageSigningCodeException(
                        message: "Failed signing code storage error occurred, contact support.",
                        innerException: dbUpdateException,
                        data: dbUpdateException.Data);

                throw await CreateAndLogDependencyExceptionAsync(
                    failedStorageSigningCodeException);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested is false)
            {
                var timeoutException =
                    new TimeoutException("The dependency operation timed out.");

                var timeoutSigningCodeException =
                    new TimeoutSigningCodeException(
                        message: "Failed signing code timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(
                    timeoutSigningCodeException);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception serviceException)
            {
                var failedSigningCodeServiceException =
                    new FailedSigningCodeServiceException(
                        message: "Failed signing code service error occurred, contact support.",
                        innerException: serviceException,
                        data: serviceException.Data);

                throw await CreateAndLogServiceExceptionAsync(
                    failedSigningCodeServiceException);
            }
        }

        private async ValueTask<SigningCodeValidationException>
            CreateAndLogValidationExceptionAsync(Xeption exception)
        {
            var signingCodeValidationException =
                new SigningCodeValidationException(
                    message: "Signing code validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(signingCodeValidationException);

            return signingCodeValidationException;
        }

        private async ValueTask<SigningCodeDependencyException>
            CreateAndLogCriticalDependencyExceptionAsync(Xeption exception)
        {
            var signingCodeDependencyException =
                new SigningCodeDependencyException(
                    message: "Signing code dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogCriticalAsync(signingCodeDependencyException);

            return signingCodeDependencyException;
        }

        private async ValueTask<SigningCodeDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var signingCodeDependencyValidationException =
                new SigningCodeDependencyValidationException(
                    message: "Signing code dependency validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(signingCodeDependencyValidationException);

            return signingCodeDependencyValidationException;
        }

        private async ValueTask<SigningCodeDependencyException>
            CreateAndLogDependencyExceptionAsync(Xeption exception)
        {
            var signingCodeDependencyException =
                new SigningCodeDependencyException(
                    message: "Signing code dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(signingCodeDependencyException);

            return signingCodeDependencyException;
        }

        private async ValueTask<SigningCodeServiceException>
            CreateAndLogServiceExceptionAsync(Xeption exception)
        {
            var signingCodeServiceException =
                new SigningCodeServiceException(
                    message: "Signing code service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(signingCodeServiceException);

            return signingCodeServiceException;
        }
    }
}
