// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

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
    }
}
