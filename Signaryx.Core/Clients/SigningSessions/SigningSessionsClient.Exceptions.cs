// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Clients.SigningSessions.Exceptions;
using Signaryx.Core.Models.Services.Coordinations.SigningRequests.Exceptions;
using Xeptions;

namespace Signaryx.Core.Clients.SigningSessions
{
    internal partial class SigningSessionsClient
    {
        private static async ValueTask<T> TryCatch<T>(
            Func<ValueTask<T>> returningFunction,
            CancellationToken cancellationToken)
        {
            try
            {
                return await returningFunction();
            }
            catch (SigningRequestCoordinationValidationException signingRequestCoordinationValidationException)
            {
                throw CreateValidationException(signingRequestCoordinationValidationException);
            }
            catch (
                SigningRequestCoordinationDependencyValidationException
                    signingRequestCoordinationDependencyValidationException)
            {
                throw CreateValidationException(signingRequestCoordinationDependencyValidationException);
            }
            catch (SigningRequestCoordinationDependencyException signingRequestCoordinationDependencyException)
            {
                throw CreateDependencyException(signingRequestCoordinationDependencyException);
            }
            catch (SigningRequestCoordinationServiceException signingRequestCoordinationServiceException)
            {
                throw CreateDependencyException(signingRequestCoordinationServiceException);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception exception)
            {
                var failedSigningSessionClientServiceException =
                    new FailedSigningSessionClientServiceException(
                        message: "Failed signing session client service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw new SigningSessionClientServiceException(
                    message: "Signing session client service error occurred, contact support.",
                    innerException: failedSigningSessionClientServiceException);
            }
        }

        private static SigningSessionClientValidationException CreateValidationException(Xeption exception)
        {
            return new SigningSessionClientValidationException(
                message: "Signing session client validation error occurred, fix the errors and try again.",
                innerException: exception.InnerException as Xeption);
        }

        private static SigningSessionClientDependencyException CreateDependencyException(Xeption exception)
        {
            return new SigningSessionClientDependencyException(
                message: "Signing session client dependency error occurred, contact support.",
                innerException: exception.InnerException as Xeption);
        }
    }
}
