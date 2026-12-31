// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Clients.SigningCodes.Exceptions;
using Signaryx.Core.Models.Services.Coordinations.SigningCodes.Exceptions;
using Xeptions;

namespace Signaryx.Core.Clients.SigningCodes
{
    internal partial class SigningCodesClient
    {
        private static async ValueTask<T> TryCatch<T>(
            Func<ValueTask<T>> returningFunction,
            CancellationToken cancellationToken)
        {
            try
            {
                return await returningFunction();
            }
            catch (SigningCodeCoordinationValidationException signingCodeCoordinationValidationException)
            {
                throw CreateValidationException(signingCodeCoordinationValidationException);
            }
            catch (
                SigningCodeCoordinationDependencyValidationException
                    signingCodeCoordinationDependencyValidationException)
            {
                throw CreateValidationException(signingCodeCoordinationDependencyValidationException);
            }
            catch (SigningCodeCoordinationDependencyException signingCodeCoordinationDependencyException)
            {
                throw CreateDependencyException(signingCodeCoordinationDependencyException);
            }
            catch (SigningCodeCoordinationServiceException signingCodeCoordinationServiceException)
            {
                throw CreateDependencyException(signingCodeCoordinationServiceException);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception exception)
            {
                var failedSigningCodeClientServiceException =
                    new FailedSigningCodeClientServiceException(
                        message: "Failed signing code client service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw new SigningCodeClientServiceException(
                    message: "Signing code client service error occurred, contact support.",
                    innerException: failedSigningCodeClientServiceException);
            }
        }

        private static SigningCodeClientValidationException CreateValidationException(Xeption exception)
        {
            return new SigningCodeClientValidationException(
                message: "Signing code client validation error occurred, fix the errors and try again.",
                innerException: exception.InnerException as Xeption);
        }

        private static SigningCodeClientDependencyException CreateDependencyException(Xeption exception)
        {
            return new SigningCodeClientDependencyException(
                message: "Signing code client dependency error occurred, contact support.",
                innerException: exception.InnerException as Xeption);
        }
    }
}
