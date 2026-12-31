// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Abstractions.SigningProviders.Exceptions;
using Signaryx.Core.Models.Services.Foundations.SigningRequests.Exceptions;
using Xeptions;

namespace Signaryx.Core.Services.Foundations.SigningRequests
{
    internal partial class SigningRequestService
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
            catch (NullSigningRequestException nullSigningRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullSigningRequestException);
            }
            catch (InvalidSigningRequestException invalidSigningRequestException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidSigningRequestException);
            }
            catch (SigningProviderValidationException signingProviderValidationException)
            {
                var refusedSigningRequestException =
                    new RefusedSigningRequestException(
                        message: "Signing request was refused, fix the errors and try again.",
                        innerException: signingProviderValidationException,
                        data: signingProviderValidationException.Data);

                throw await CreateAndLogDependencyValidationExceptionAsync(
                    refusedSigningRequestException);
            }
            catch (SigningProviderDependencyException signingProviderDependencyException)
            {
                var failedSigningProviderException =
                    new FailedSigningProviderException(
                        message: "Failed signing provider error occurred, contact support.",
                        innerException: signingProviderDependencyException,
                        data: signingProviderDependencyException.Data);

                throw await CreateAndLogDependencyExceptionAsync(
                    failedSigningProviderException);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested is false)
            {
                var timeoutException =
                    new TimeoutException("The dependency operation timed out.");

                var timeoutSigningRequestException =
                    new TimeoutSigningRequestException(
                        message: "Failed signing request timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(
                    timeoutSigningRequestException);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception serviceException)
            {
                var failedSigningRequestServiceException =
                    new FailedSigningRequestServiceException(
                        message: "Failed signing request service error occurred, contact support.",
                        innerException: serviceException,
                        data: serviceException.Data);

                throw await CreateAndLogServiceExceptionAsync(
                    failedSigningRequestServiceException);
            }
        }

        private async ValueTask<SigningRequestValidationException>
            CreateAndLogValidationExceptionAsync(Xeption exception)
        {
            var signingRequestValidationException =
                new SigningRequestValidationException(
                    message: "Signing request validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(signingRequestValidationException);

            return signingRequestValidationException;
        }

        private async ValueTask<SigningRequestDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var signingRequestDependencyValidationException =
                new SigningRequestDependencyValidationException(
                    message: "Signing request dependency validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(signingRequestDependencyValidationException);

            return signingRequestDependencyValidationException;
        }

        private async ValueTask<SigningRequestDependencyException>
            CreateAndLogDependencyExceptionAsync(Xeption exception)
        {
            var signingRequestDependencyException =
                new SigningRequestDependencyException(
                    message: "Signing request dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(signingRequestDependencyException);

            return signingRequestDependencyException;
        }

        private async ValueTask<SigningRequestServiceException>
            CreateAndLogServiceExceptionAsync(Xeption exception)
        {
            var signingRequestServiceException =
                new SigningRequestServiceException(
                    message: "Signing request service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(signingRequestServiceException);

            return signingRequestServiceException;
        }
    }
}
