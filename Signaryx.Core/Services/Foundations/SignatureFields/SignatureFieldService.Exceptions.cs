// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Data.Common;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Foundations.SignatureFields.Exceptions;
using Xeptions;

namespace Signaryx.Core.Services.Foundations.SignatureFields
{
    internal partial class SignatureFieldService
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
            catch (NullSignatureFieldException nullSignatureFieldException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullSignatureFieldException);
            }
            catch (InvalidSignatureFieldException invalidSignatureFieldException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidSignatureFieldException);
            }
            catch (DbException dbException)
            {
                var failedStorageSignatureFieldException =
                    new FailedStorageSignatureFieldException(
                        message: "Failed signature field storage error occurred, contact support.",
                        innerException: dbException,
                        data: dbException.Data);

                throw await CreateAndLogCriticalDependencyExceptionAsync(
                    failedStorageSignatureFieldException);
            }
        }

        private async ValueTask<SignatureFieldValidationException>
            CreateAndLogValidationExceptionAsync(Xeption exception)
        {
            var signatureFieldValidationException =
                new SignatureFieldValidationException(
                    message: "Signature field validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(signatureFieldValidationException);

            return signatureFieldValidationException;
        }

        private async ValueTask<SignatureFieldDependencyException>
            CreateAndLogCriticalDependencyExceptionAsync(Xeption exception)
        {
            var signatureFieldDependencyException =
                new SignatureFieldDependencyException(
                    message: "Signature field dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogCriticalAsync(signatureFieldDependencyException);

            return signatureFieldDependencyException;
        }
    }
}
