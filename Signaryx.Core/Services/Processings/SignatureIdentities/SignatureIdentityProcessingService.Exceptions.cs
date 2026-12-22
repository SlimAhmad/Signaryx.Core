// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Foundations.SignatureIdentities;
using Signaryx.Core.Models.Services.Foundations.SignatureIdentities.Exceptions;
using Signaryx.Core.Models.Services.Processings.SignatureIdentities.Exceptions;
using Xeptions;

namespace Signaryx.Core.Services.Processings.SignatureIdentities
{
    internal partial class SignatureIdentityProcessingService
    {
        private delegate ValueTask<SignatureIdentity> ReturningSignatureIdentityFunction();

        private async ValueTask<SignatureIdentity> TryCatch(
            ReturningSignatureIdentityFunction returningSignatureIdentityFunction,
            CancellationToken cancellationToken)
        {
            try
            {
                return await returningSignatureIdentityFunction();
            }
            catch (InvalidSignatureIdentityProcessingException invalidSignatureIdentityProcessingException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidSignatureIdentityProcessingException);
            }
            catch (SignatureIdentityValidationException signatureIdentityValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(signatureIdentityValidationException);
            }
            catch (SignatureIdentityDependencyValidationException signatureIdentityDependencyValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    signatureIdentityDependencyValidationException);
            }
            catch (SignatureIdentityDependencyException signatureIdentityDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(signatureIdentityDependencyException);
            }
            catch (SignatureIdentityServiceException signatureIdentityServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(signatureIdentityServiceException);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception serviceException)
            {
                var failedSignatureIdentityProcessingServiceException =
                    new FailedSignatureIdentityProcessingServiceException(
                        message: "Failed signature identity processing service error occurred, contact support.",
                        innerException: serviceException,
                        data: serviceException.Data);

                throw await CreateAndLogServiceExceptionAsync(
                    failedSignatureIdentityProcessingServiceException);
            }
        }

        private async ValueTask<SignatureIdentityProcessingValidationException>
            CreateAndLogValidationExceptionAsync(Xeption exception)
        {
            var signatureIdentityProcessingValidationException =
                new SignatureIdentityProcessingValidationException(
                    message: "Signature identity processing validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(signatureIdentityProcessingValidationException);

            return signatureIdentityProcessingValidationException;
        }

        private async ValueTask<SignatureIdentityProcessingDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var signatureIdentityProcessingDependencyValidationException =
                new SignatureIdentityProcessingDependencyValidationException(
                    message: "Signature identity processing dependency validation error occurred, "
                        + "fix the errors and try again.",
                    innerException: exception.InnerException as Xeption);

            await this.loggingBroker.LogErrorAsync(signatureIdentityProcessingDependencyValidationException);

            return signatureIdentityProcessingDependencyValidationException;
        }

        private async ValueTask<SignatureIdentityProcessingDependencyException>
            CreateAndLogDependencyExceptionAsync(Xeption exception)
        {
            var signatureIdentityProcessingDependencyException =
                new SignatureIdentityProcessingDependencyException(
                    message: "Signature identity processing dependency error occurred, contact support.",
                    innerException: exception.InnerException as Xeption);

            await this.loggingBroker.LogErrorAsync(signatureIdentityProcessingDependencyException);

            return signatureIdentityProcessingDependencyException;
        }

        private async ValueTask<SignatureIdentityProcessingServiceException>
            CreateAndLogServiceExceptionAsync(Xeption exception)
        {
            var signatureIdentityProcessingServiceException =
                new SignatureIdentityProcessingServiceException(
                    message: "Signature identity processing service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(signatureIdentityProcessingServiceException);

            return signatureIdentityProcessingServiceException;
        }
    }
}
