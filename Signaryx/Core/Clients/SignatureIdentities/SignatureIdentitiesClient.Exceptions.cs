// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Clients.SignatureIdentities.Exceptions;
using Signaryx.Core.Models.Services.Processings.SignatureIdentities.Exceptions;
using Xeptions;

namespace Signaryx.Core.Clients.SignatureIdentities
{
    internal partial class SignatureIdentitiesClient
    {
        private static async ValueTask<T> TryCatch<T>(
            Func<ValueTask<T>> returningFunction,
            CancellationToken cancellationToken)
        {
            try
            {
                return await returningFunction();
            }
            catch (SignatureIdentityProcessingValidationException signatureIdentityProcessingValidationException)
            {
                throw CreateValidationException(signatureIdentityProcessingValidationException);
            }
            catch (
                SignatureIdentityProcessingDependencyValidationException
                    signatureIdentityProcessingDependencyValidationException)
            {
                throw CreateValidationException(signatureIdentityProcessingDependencyValidationException);
            }
            catch (SignatureIdentityProcessingDependencyException signatureIdentityProcessingDependencyException)
            {
                throw CreateDependencyException(signatureIdentityProcessingDependencyException);
            }
            catch (SignatureIdentityProcessingServiceException signatureIdentityProcessingServiceException)
            {
                throw CreateDependencyException(signatureIdentityProcessingServiceException);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception exception)
            {
                var failedSignatureIdentityClientServiceException =
                    new FailedSignatureIdentityClientServiceException(
                        message: "Failed signature identity client service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw new SignatureIdentityClientServiceException(
                    message: "Signature identity client service error occurred, contact support.",
                    innerException: failedSignatureIdentityClientServiceException);
            }
        }

        private static SignatureIdentityClientValidationException CreateValidationException(Xeption exception)
        {
            return new SignatureIdentityClientValidationException(
                message: "Signature identity client validation error occurred, fix the errors and try again.",
                innerException: exception.InnerException as Xeption);
        }

        private static SignatureIdentityClientDependencyException CreateDependencyException(Xeption exception)
        {
            return new SignatureIdentityClientDependencyException(
                message: "Signature identity client dependency error occurred, contact support.",
                innerException: exception.InnerException as Xeption);
        }
    }
}
