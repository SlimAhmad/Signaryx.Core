// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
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
    }
}
