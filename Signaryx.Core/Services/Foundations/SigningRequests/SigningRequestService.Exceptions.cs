// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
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
    }
}
