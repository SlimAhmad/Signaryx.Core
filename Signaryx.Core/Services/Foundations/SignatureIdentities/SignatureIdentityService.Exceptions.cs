// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Data.Common;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Foundations.SignatureIdentities.Exceptions;
using Xeptions;

namespace Signaryx.Core.Services.Foundations.SignatureIdentities
{
    internal partial class SignatureIdentityService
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
            catch (NullSignatureIdentityException nullSignatureIdentityException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullSignatureIdentityException);
            }
            catch (InvalidSignatureIdentityException invalidSignatureIdentityException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidSignatureIdentityException);
            }
            catch (DbException dbException)
            {
                var failedStorageSignatureIdentityException =
                    new FailedStorageSignatureIdentityException(
                        message: "Failed signature identity storage error occurred, contact support.",
                        innerException: dbException,
                        data: dbException.Data);

                throw await CreateAndLogCriticalDependencyExceptionAsync(
                    failedStorageSignatureIdentityException);
            }
        }

        private async ValueTask<SignatureIdentityValidationException>
            CreateAndLogValidationExceptionAsync(Xeption exception)
        {
            var signatureIdentityValidationException =
                new SignatureIdentityValidationException(
                    message: "Signature identity validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(signatureIdentityValidationException);

            return signatureIdentityValidationException;
        }

        private async ValueTask<SignatureIdentityDependencyException>
            CreateAndLogCriticalDependencyExceptionAsync(Xeption exception)
        {
            var signatureIdentityDependencyException =
                new SignatureIdentityDependencyException(
                    message: "Signature identity dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogCriticalAsync(signatureIdentityDependencyException);

            return signatureIdentityDependencyException;
        }
    }
}
