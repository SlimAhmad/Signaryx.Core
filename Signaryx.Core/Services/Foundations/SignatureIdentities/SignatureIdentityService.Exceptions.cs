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
using Signaryx.Core.Models.Services.Foundations.SignatureIdentities.Exceptions;
using Xeptions;

namespace Signaryx.Core.Services.Foundations.SignatureIdentities
{
    internal partial class SignatureIdentityService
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
            catch (NullSignatureIdentityException nullSignatureIdentityException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullSignatureIdentityException);
            }
            catch (InvalidSignatureIdentityException invalidSignatureIdentityException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidSignatureIdentityException);
            }
            catch (NotFoundSignatureIdentityException notFoundSignatureIdentityException)
            {
                throw await CreateAndLogValidationExceptionAsync(notFoundSignatureIdentityException);
            }
            catch (DbException dbException)
            {
                var failedStorageSignatureIdentityException =
                    new FailedStorageSignatureIdentityException(
                        message: "Failed signature identity storage error occurred, contact support.",
                        innerException: dbException,
                        data: dbException.Data);

                throw await CreateAndLogCriticalDependencyExceptionAsync(
                    failedStorageSignatureIdentityException);
            }
            catch (DuplicateKeyException duplicateKeyException)
            {
                var alreadyExistsSignatureIdentityException =
                    new AlreadyExistsSignatureIdentityException(
                        message: "Signature identity with the same id already exists.",
                        innerException: duplicateKeyException,
                        data: duplicateKeyException.Data);

                throw await CreateAndLogDependencyValidationExceptionAsync(
                    alreadyExistsSignatureIdentityException);
            }
            catch (DbUpdateException dbUpdateException)
            {
                var failedStorageSignatureIdentityException =
                    new FailedStorageSignatureIdentityException(
                        message: "Failed signature identity storage error occurred, contact support.",
                        innerException: dbUpdateException,
                        data: dbUpdateException.Data);

                throw await CreateAndLogDependencyExceptionAsync(
                    failedStorageSignatureIdentityException);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested is false)
            {
                var timeoutException =
                    new TimeoutException("The dependency operation timed out.");

                var timeoutSignatureIdentityException =
                    new TimeoutSignatureIdentityException(
                        message: "Failed signature identity timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(
                    timeoutSignatureIdentityException);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception serviceException)
            {
                var failedSignatureIdentityServiceException =
                    new FailedSignatureIdentityServiceException(
                        message: "Failed signature identity service error occurred, contact support.",
                        innerException: serviceException,
                        data: serviceException.Data);

                throw await CreateAndLogServiceExceptionAsync(
                    failedSignatureIdentityServiceException);
            }
        }

        private async ValueTask<SignatureIdentityValidationException>
            CreateAndLogValidationExceptionAsync(Xeption exception)
        {
            var signatureIdentityValidationException =
                new SignatureIdentityValidationException(
                    message: "Signature identity validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(signatureIdentityValidationException);

            return signatureIdentityValidationException;
        }

        private async ValueTask<SignatureIdentityDependencyException>
            CreateAndLogCriticalDependencyExceptionAsync(Xeption exception)
        {
            var signatureIdentityDependencyException =
                new SignatureIdentityDependencyException(
                    message: "Signature identity dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogCriticalAsync(signatureIdentityDependencyException);

            return signatureIdentityDependencyException;
        }

        private async ValueTask<SignatureIdentityDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var signatureIdentityDependencyValidationException =
                new SignatureIdentityDependencyValidationException(
                    message: "Signature identity dependency validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(signatureIdentityDependencyValidationException);

            return signatureIdentityDependencyValidationException;
        }

        private async ValueTask<SignatureIdentityDependencyException>
            CreateAndLogDependencyExceptionAsync(Xeption exception)
        {
            var signatureIdentityDependencyException =
                new SignatureIdentityDependencyException(
                    message: "Signature identity dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(signatureIdentityDependencyException);

            return signatureIdentityDependencyException;
        }

        private async ValueTask<SignatureIdentityServiceException>
            CreateAndLogServiceExceptionAsync(Xeption exception)
        {
            var signatureIdentityServiceException =
                new SignatureIdentityServiceException(
                    message: "Signature identity service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(signatureIdentityServiceException);

            return signatureIdentityServiceException;
        }
    }
}
