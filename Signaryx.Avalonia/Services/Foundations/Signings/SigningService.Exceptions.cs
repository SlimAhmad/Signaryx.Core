// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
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
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                throw;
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
