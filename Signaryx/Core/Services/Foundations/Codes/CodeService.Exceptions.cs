// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Foundations.Codes.Exceptions;
using Xeptions;

namespace Signaryx.Core.Services.Foundations.Codes
{
    internal partial class CodeService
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
            catch (InvalidCodeException invalidCodeException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidCodeException);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception serviceException)
            {
                var failedCodeServiceException =
                    new FailedCodeServiceException(
                        message: "Failed code service error occurred, contact support.",
                        innerException: serviceException,
                        data: serviceException.Data);

                throw await CreateAndLogServiceExceptionAsync(
                    failedCodeServiceException);
            }
        }

        private async ValueTask<CodeServiceException>
            CreateAndLogServiceExceptionAsync(Xeption exception)
        {
            var codeServiceException =
                new CodeServiceException(
                    message: "Code service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(codeServiceException);

            return codeServiceException;
        }

        private async ValueTask<CodeValidationException>
            CreateAndLogValidationExceptionAsync(Xeption exception)
        {
            var codeValidationException =
                new CodeValidationException(
                    message: "Code validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(codeValidationException);

            return codeValidationException;
        }
    }
}
