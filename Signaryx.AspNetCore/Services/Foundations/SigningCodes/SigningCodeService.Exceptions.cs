// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.AspNetCore.Models.Services.Foundations.SigningCodes.Exceptions;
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
    }
}
