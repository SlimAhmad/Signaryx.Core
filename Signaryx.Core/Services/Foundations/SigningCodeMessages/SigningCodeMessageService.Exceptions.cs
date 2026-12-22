// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Abstractions.SigningCodes.Exceptions;
using Signaryx.Core.Models.Services.Foundations.SigningCodeMessages.Exceptions;
using Xeptions;

namespace Signaryx.Core.Services.Foundations.SigningCodeMessages
{
    internal partial class SigningCodeMessageService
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
            catch (NullSigningCodeMessageException nullSigningCodeMessageException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullSigningCodeMessageException);
            }
            catch (InvalidSigningCodeMessageException invalidSigningCodeMessageException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidSigningCodeMessageException);
            }
            catch (SigningCodeSenderValidationException signingCodeSenderValidationException)
            {
                var refusedSigningCodeMessageException =
                    new RefusedSigningCodeMessageException(
                        message: "Signing code message was refused, fix the errors and try again.",
                        innerException: signingCodeSenderValidationException,
                        data: signingCodeSenderValidationException.Data);

                throw await CreateAndLogDependencyValidationExceptionAsync(
                    refusedSigningCodeMessageException);
            }
            catch (SigningCodeSenderDependencyException signingCodeSenderDependencyException)
            {
                var failedSigningCodeSenderException =
                    new FailedSigningCodeSenderException(
                        message: "Failed signing code sender error occurred, contact support.",
                        innerException: signingCodeSenderDependencyException,
                        data: signingCodeSenderDependencyException.Data);

                throw await CreateAndLogDependencyExceptionAsync(
                    failedSigningCodeSenderException);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested is false)
            {
                var timeoutException =
                    new TimeoutException("The dependency operation timed out.");

                var timeoutSigningCodeMessageException =
                    new TimeoutSigningCodeMessageException(
                        message: "Failed signing code message timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(
                    timeoutSigningCodeMessageException);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception serviceException)
            {
                var failedSigningCodeMessageServiceException =
                    new FailedSigningCodeMessageServiceException(
                        message: "Failed signing code message service error occurred, contact support.",
                        innerException: serviceException,
                        data: serviceException.Data);

                throw await CreateAndLogServiceExceptionAsync(
                    failedSigningCodeMessageServiceException);
            }
        }

        private async ValueTask<SigningCodeMessageValidationException>
            CreateAndLogValidationExceptionAsync(Xeption exception)
        {
            var signingCodeMessageValidationException =
                new SigningCodeMessageValidationException(
                    message: "Signing code message validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(signingCodeMessageValidationException);

            return signingCodeMessageValidationException;
        }

        private async ValueTask<SigningCodeMessageDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var signingCodeMessageDependencyValidationException =
                new SigningCodeMessageDependencyValidationException(
                    message: "Signing code message dependency validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(signingCodeMessageDependencyValidationException);

            return signingCodeMessageDependencyValidationException;
        }

        private async ValueTask<SigningCodeMessageDependencyException>
            CreateAndLogDependencyExceptionAsync(Xeption exception)
        {
            var signingCodeMessageDependencyException =
                new SigningCodeMessageDependencyException(
                    message: "Signing code message dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(signingCodeMessageDependencyException);

            return signingCodeMessageDependencyException;
        }

        private async ValueTask<SigningCodeMessageServiceException>
            CreateAndLogServiceExceptionAsync(Xeption exception)
        {
            var signingCodeMessageServiceException =
                new SigningCodeMessageServiceException(
                    message: "Signing code message service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(signingCodeMessageServiceException);

            return signingCodeMessageServiceException;
        }
    }
}
