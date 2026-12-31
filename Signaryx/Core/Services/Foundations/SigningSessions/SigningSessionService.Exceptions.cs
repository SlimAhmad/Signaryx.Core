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
using Signaryx.Core.Models.Services.Foundations.SigningSessions.Exceptions;
using Xeptions;

namespace Signaryx.Core.Services.Foundations.SigningSessions
{
    internal partial class SigningSessionService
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
            catch (NullSigningSessionException nullSigningSessionException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullSigningSessionException);
            }
            catch (InvalidSigningSessionException invalidSigningSessionException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidSigningSessionException);
            }
            catch (NotFoundSigningSessionException notFoundSigningSessionException)
            {
                throw await CreateAndLogValidationExceptionAsync(notFoundSigningSessionException);
            }
            catch (DbException dbException)
            {
                var failedStorageSigningSessionException =
                    new FailedStorageSigningSessionException(
                        message: "Failed signing session storage error occurred, contact support.",
                        innerException: dbException,
                        data: dbException.Data);

                throw await CreateAndLogCriticalDependencyExceptionAsync(
                    failedStorageSigningSessionException);
            }
            catch (DuplicateKeyException duplicateKeyException)
            {
                var alreadyExistsSigningSessionException =
                    new AlreadyExistsSigningSessionException(
                        message: "Signing session with the same id already exists.",
                        innerException: duplicateKeyException,
                        data: duplicateKeyException.Data);

                throw await CreateAndLogDependencyValidationExceptionAsync(
                    alreadyExistsSigningSessionException);
            }
            catch (DbUpdateConcurrencyException dbUpdateConcurrencyException)
            {
                var lockedSigningSessionException =
                    new LockedSigningSessionException(
                        message: "Signing session was changed by another request, try again.",
                        innerException: dbUpdateConcurrencyException,
                        data: dbUpdateConcurrencyException.Data);

                throw await CreateAndLogDependencyValidationExceptionAsync(
                    lockedSigningSessionException);
            }
            catch (DbUpdateException dbUpdateException)
            {
                var failedStorageSigningSessionException =
                    new FailedStorageSigningSessionException(
                        message: "Failed signing session storage error occurred, contact support.",
                        innerException: dbUpdateException,
                        data: dbUpdateException.Data);

                throw await CreateAndLogDependencyExceptionAsync(
                    failedStorageSigningSessionException);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested is false)
            {
                var timeoutException =
                    new TimeoutException("The dependency operation timed out.");

                var timeoutSigningSessionException =
                    new TimeoutSigningSessionException(
                        message: "Failed signing session timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(
                    timeoutSigningSessionException);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception serviceException)
            {
                var failedSigningSessionServiceException =
                    new FailedSigningSessionServiceException(
                        message: "Failed signing session service error occurred, contact support.",
                        innerException: serviceException,
                        data: serviceException.Data);

                throw await CreateAndLogServiceExceptionAsync(
                    failedSigningSessionServiceException);
            }
        }

        private async ValueTask<SigningSessionValidationException>
            CreateAndLogValidationExceptionAsync(Xeption exception)
        {
            var signingSessionValidationException =
                new SigningSessionValidationException(
                    message: "Signing session validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(signingSessionValidationException);

            return signingSessionValidationException;
        }

        private async ValueTask<SigningSessionDependencyException>
            CreateAndLogCriticalDependencyExceptionAsync(Xeption exception)
        {
            var signingSessionDependencyException =
                new SigningSessionDependencyException(
                    message: "Signing session dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogCriticalAsync(signingSessionDependencyException);

            return signingSessionDependencyException;
        }

        private async ValueTask<SigningSessionDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var signingSessionDependencyValidationException =
                new SigningSessionDependencyValidationException(
                    message: "Signing session dependency validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(signingSessionDependencyValidationException);

            return signingSessionDependencyValidationException;
        }

        private async ValueTask<SigningSessionDependencyException>
            CreateAndLogDependencyExceptionAsync(Xeption exception)
        {
            var signingSessionDependencyException =
                new SigningSessionDependencyException(
                    message: "Signing session dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(signingSessionDependencyException);

            return signingSessionDependencyException;
        }

        private async ValueTask<SigningSessionServiceException>
            CreateAndLogServiceExceptionAsync(Xeption exception)
        {
            var signingSessionServiceException =
                new SigningSessionServiceException(
                    message: "Signing session service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(signingSessionServiceException);

            return signingSessionServiceException;
        }
    }
}
