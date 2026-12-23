// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.AspNetCore.Models.Services.Foundations.SigningCodes.Exceptions;
using Signaryx.Core.Models.Clients.SigningCodes.Exceptions;
using Xeptions;

namespace Signaryx.AspNetCore.Services.Foundations.SigningCodes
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
                throw await CreateAndLogValidationExceptionAsync(
                    nullSigningCodeException);
            }
            catch (InvalidSigningCodeException invalidSigningCodeException)
            {
                throw await CreateAndLogValidationExceptionAsync(
                    invalidSigningCodeException);
            }
            catch (SigningCodeClientValidationException signingCodeClientValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    signingCodeClientValidationException);
            }
            catch (SigningCodeClientDependencyException signingCodeClientDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    signingCodeClientDependencyException);
            }
            catch (SigningCodeClientServiceException signingCodeClientServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    signingCodeClientServiceException);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception exception)
            {
                var failedSigningCodeServiceException =
                    new FailedSigningCodeServiceException(
                        message: "Failed signing code service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedSigningCodeServiceException);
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

        private async ValueTask<SigningCodeDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var signingCodeDependencyValidationException =
                new SigningCodeDependencyValidationException(
                    message: "Signing code dependency validation error occurred, fix the errors and try again.",
                    innerException: exception.InnerException as Xeption);

            await this.loggingBroker.LogErrorAsync(signingCodeDependencyValidationException);

            return signingCodeDependencyValidationException;
        }

        private async ValueTask<SigningCodeDependencyException>
            CreateAndLogDependencyExceptionAsync(Xeption exception)
        {
            var signingCodeDependencyException =
                new SigningCodeDependencyException(
                    message: "Signing code dependency error occurred, contact support.",
                    innerException: exception.InnerException as Xeption);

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
