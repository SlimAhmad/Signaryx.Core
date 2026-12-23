// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Foundations.Codes.Exceptions;
using Signaryx.Core.Models.Services.Foundations.SigningCodeMessages.Exceptions;
using Signaryx.Core.Models.Services.Foundations.SigningCodes.Exceptions;
using Signaryx.Core.Models.Services.Orchestrations.SigningCodes.Exceptions;
using Xeptions;

namespace Signaryx.Core.Services.Orchestrations.SigningCodes
{
    internal partial class SigningCodeOrchestrationService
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
            catch (NullSigningCodeOrchestrationException nullSigningCodeOrchestrationException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullSigningCodeOrchestrationException);
            }
            catch (InvalidSigningCodeOrchestrationException invalidSigningCodeOrchestrationException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidSigningCodeOrchestrationException);
            }
            catch (SigningCodeValidationException signingCodeValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(signingCodeValidationException);
            }
            catch (SigningCodeDependencyValidationException signingCodeDependencyValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(signingCodeDependencyValidationException);
            }
            catch (CodeValidationException codeValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(codeValidationException);
            }
            catch (SigningCodeMessageValidationException signingCodeMessageValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(signingCodeMessageValidationException);
            }
            catch (SigningCodeMessageDependencyValidationException signingCodeMessageDependencyValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    signingCodeMessageDependencyValidationException);
            }
            catch (SigningCodeDependencyException signingCodeDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(signingCodeDependencyException);
            }
            catch (SigningCodeServiceException signingCodeServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(signingCodeServiceException);
            }
            catch (CodeServiceException codeServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(codeServiceException);
            }
            catch (SigningCodeMessageDependencyException signingCodeMessageDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(signingCodeMessageDependencyException);
            }
            catch (SigningCodeMessageServiceException signingCodeMessageServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(signingCodeMessageServiceException);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception serviceException)
            {
                var failedSigningCodeOrchestrationServiceException =
                    new FailedSigningCodeOrchestrationServiceException(
                        message: "Failed signing code orchestration service error occurred, contact support.",
                        innerException: serviceException,
                        data: serviceException.Data);

                throw await CreateAndLogServiceExceptionAsync(
                    failedSigningCodeOrchestrationServiceException);
            }
        }

        private async ValueTask<SigningCodeOrchestrationValidationException>
            CreateAndLogValidationExceptionAsync(Xeption exception)
        {
            var signingCodeOrchestrationValidationException =
                new SigningCodeOrchestrationValidationException(
                    message: "Signing code orchestration validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(signingCodeOrchestrationValidationException);

            return signingCodeOrchestrationValidationException;
        }

        private async ValueTask<SigningCodeOrchestrationDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var signingCodeOrchestrationDependencyValidationException =
                new SigningCodeOrchestrationDependencyValidationException(
                    message: "Signing code orchestration dependency validation error occurred, "
                        + "fix the errors and try again.",
                    innerException: exception.InnerException as Xeption);

            await this.loggingBroker.LogErrorAsync(signingCodeOrchestrationDependencyValidationException);

            return signingCodeOrchestrationDependencyValidationException;
        }

        private async ValueTask<SigningCodeOrchestrationDependencyException>
            CreateAndLogDependencyExceptionAsync(Xeption exception)
        {
            var signingCodeOrchestrationDependencyException =
                new SigningCodeOrchestrationDependencyException(
                    message: "Signing code orchestration dependency error occurred, contact support.",
                    innerException: exception.InnerException as Xeption);

            await this.loggingBroker.LogErrorAsync(signingCodeOrchestrationDependencyException);

            return signingCodeOrchestrationDependencyException;
        }

        private async ValueTask<SigningCodeOrchestrationServiceException>
            CreateAndLogServiceExceptionAsync(Xeption exception)
        {
            var signingCodeOrchestrationServiceException =
                new SigningCodeOrchestrationServiceException(
                    message: "Signing code orchestration service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(signingCodeOrchestrationServiceException);

            return signingCodeOrchestrationServiceException;
        }
    }
}
