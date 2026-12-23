// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Avalonia.Models.Services.Foundations.Signings.Exceptions;
using Xeptions;

namespace Signaryx.Avalonia.Services.Foundations.Signings
{
    internal partial class SigningService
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
            catch (InvalidSigningException invalidSigningException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidSigningException);
            }
            catch (HttpRequestException httpRequestException)
                when (httpRequestException.StatusCode is HttpStatusCode.BadRequest)
            {
                var refusedSigningException =
                    new RefusedSigningException(
                        message: "Signing was refused.",
                        innerException: httpRequestException,
                        data: httpRequestException.Data);

                throw await CreateAndLogDependencyValidationExceptionAsync(
                    refusedSigningException);
            }
            catch (HttpRequestException httpRequestException)
                when (httpRequestException.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
            {
                var unauthorizedSigningException =
                    new UnauthorizedSigningException(
                        message: "Signer token is not accepted.",
                        innerException: httpRequestException,
                        data: httpRequestException.Data);

                throw await CreateAndLogDependencyValidationExceptionAsync(
                    unauthorizedSigningException);
            }
            catch (HttpRequestException httpRequestException)
                when (httpRequestException.StatusCode is HttpStatusCode.NotFound)
            {
                var notFoundSigningException =
                    new NotFoundSigningException(
                        message: "Couldn't find the signing.",
                        innerException: httpRequestException,
                        data: httpRequestException.Data);

                throw await CreateAndLogDependencyValidationExceptionAsync(
                    notFoundSigningException);
            }
            catch (HttpRequestException httpRequestException)
                when (httpRequestException.StatusCode is HttpStatusCode.Conflict or HttpStatusCode.Locked)
            {
                var lockedSigningException =
                    new LockedSigningException(
                        message: "Signing was changed by another request.",
                        innerException: httpRequestException,
                        data: httpRequestException.Data);

                throw await CreateAndLogDependencyValidationExceptionAsync(
                    lockedSigningException);
            }
            catch (HttpRequestException httpRequestException)
            {
                var failedSigningDependencyException =
                    new FailedSigningDependencyException(
                        message: "Failed signing dependency error occurred, contact support.",
                        innerException: httpRequestException,
                        data: httpRequestException.Data);

                throw await CreateAndLogDependencyExceptionAsync(
                    failedSigningDependencyException);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (OperationCanceledException operationCanceledException)
            {
                var failedSigningDependencyException =
                    new FailedSigningDependencyException(
                        message: "Failed signing dependency error occurred, contact support.",
                        innerException: operationCanceledException,
                        data: operationCanceledException.Data);

                throw await CreateAndLogDependencyExceptionAsync(
                    failedSigningDependencyException);
            }
            catch (Exception exception)
            {
                var failedSigningServiceException =
                    new FailedSigningServiceException(
                        message: "Failed signing service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(
                    failedSigningServiceException);
            }
        }

        private async ValueTask<SigningValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var signingValidationException =
                new SigningValidationException(
                    message: "Signing validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(signingValidationException);

            return signingValidationException;
        }

        private async ValueTask<SigningDependencyValidationException> CreateAndLogDependencyValidationExceptionAsync(
            Xeption exception)
        {
            var signingDependencyValidationException =
                new SigningDependencyValidationException(
                    message: "Signing dependency validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(signingDependencyValidationException);

            return signingDependencyValidationException;
        }

        private async ValueTask<SigningDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var signingDependencyException =
                new SigningDependencyException(
                    message: "Signing dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(signingDependencyException);

            return signingDependencyException;
        }

        private async ValueTask<SigningServiceException> CreateAndLogServiceExceptionAsync(
            Xeption exception)
        {
            var signingServiceException =
                new SigningServiceException(
                    message: "Signing service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(signingServiceException);

            return signingServiceException;
        }
    }
}
