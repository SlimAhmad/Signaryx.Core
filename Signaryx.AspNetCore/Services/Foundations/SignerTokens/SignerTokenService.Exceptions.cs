// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.AspNetCore.Models.Services.Foundations.SignerTokens.Exceptions;
using Xeptions;

namespace Signaryx.AspNetCore.Services.Foundations.SignerTokens
{
    internal partial class SignerTokenService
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
            catch (NullSignerTokenException nullSignerTokenException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullSignerTokenException);
            }
            catch (InvalidSignerTokenException invalidSignerTokenException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidSignerTokenException);
            }
            catch (CryptographicException cryptographicException)
            {
                // A changed token, an expired one and one from another application all end up here.
                var refusedSignerTokenException =
                    new InvalidSignerTokenException(
                        message: "Signer token is not valid or has expired.",
                        innerException: cryptographicException,
                        data: cryptographicException.Data);

                throw await CreateAndLogDependencyValidationExceptionAsync(refusedSignerTokenException);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception exception)
            {
                var failedSignerTokenServiceException =
                    new FailedSignerTokenServiceException(
                        message: "Failed signer token service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedSignerTokenServiceException);
            }
        }

        private async ValueTask<SignerTokenValidationException>
            CreateAndLogValidationExceptionAsync(Xeption exception)
        {
            var signerTokenValidationException =
                new SignerTokenValidationException(
                    message: "Signer token validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(signerTokenValidationException);

            return signerTokenValidationException;
        }

        private async ValueTask<SignerTokenDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var signerTokenDependencyValidationException =
                new SignerTokenDependencyValidationException(
                    message: "Signer token dependency validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(signerTokenDependencyValidationException);

            return signerTokenDependencyValidationException;
        }

        private async ValueTask<SignerTokenServiceException>
            CreateAndLogServiceExceptionAsync(Xeption exception)
        {
            var signerTokenServiceException =
                new SignerTokenServiceException(
                    message: "Signer token service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(signerTokenServiceException);

            return signerTokenServiceException;
        }
    }
}
