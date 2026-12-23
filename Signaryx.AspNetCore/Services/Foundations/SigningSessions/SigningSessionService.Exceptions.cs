// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.AspNetCore.Models.Services.Foundations.SigningSessions.Exceptions;
using Xeptions;

namespace Signaryx.AspNetCore.Services.Foundations.SigningSessions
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
                throw await CreateAndLogValidationExceptionAsync(
                    nullSigningSessionException);
            }
            catch (InvalidSigningSessionException invalidSigningSessionException)
            {
                throw await CreateAndLogValidationExceptionAsync(
                    invalidSigningSessionException);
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
    }
}
