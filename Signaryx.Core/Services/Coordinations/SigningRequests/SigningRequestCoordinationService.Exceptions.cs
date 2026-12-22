// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Coordinations.SigningRequests.Exceptions;
using Xeptions;

namespace Signaryx.Core.Services.Coordinations.SigningRequests
{
    internal partial class SigningRequestCoordinationService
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
            catch (NullSigningRequestCoordinationException nullSigningRequestCoordinationException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullSigningRequestCoordinationException);
            }
            catch (InvalidSigningRequestCoordinationException invalidSigningRequestCoordinationException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidSigningRequestCoordinationException);
            }
        }

        private async ValueTask<SigningRequestCoordinationValidationException>
            CreateAndLogValidationExceptionAsync(Xeption exception)
        {
            var signingRequestCoordinationValidationException =
                new SigningRequestCoordinationValidationException(
                    message: "Signing request coordination validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(signingRequestCoordinationValidationException);

            return signingRequestCoordinationValidationException;
        }
    }
}
