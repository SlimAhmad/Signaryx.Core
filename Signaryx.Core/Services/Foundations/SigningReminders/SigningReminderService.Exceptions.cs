// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Abstractions.SigningReminders.Exceptions;
using Signaryx.Core.Models.Services.Foundations.SigningReminders.Exceptions;
using Xeptions;

namespace Signaryx.Core.Services.Foundations.SigningReminders
{
    internal partial class SigningReminderService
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
            catch (NullSigningReminderException nullSigningReminderException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullSigningReminderException);
            }
            catch (InvalidSigningReminderException invalidSigningReminderException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidSigningReminderException);
            }
            catch (SigningReminderSenderValidationException signingReminderSenderValidationException)
            {
                var refusedSigningReminderException =
                    new RefusedSigningReminderException(
                        message: "Signing reminder was refused, fix the errors and try again.",
                        innerException: signingReminderSenderValidationException,
                        data: signingReminderSenderValidationException.Data);

                throw await CreateAndLogDependencyValidationExceptionAsync(
                    refusedSigningReminderException);
            }
            catch (SigningReminderSenderDependencyException signingReminderSenderDependencyException)
            {
                var failedSigningReminderSenderException =
                    new FailedSigningReminderSenderException(
                        message: "Failed signing reminder sender error occurred, contact support.",
                        innerException: signingReminderSenderDependencyException,
                        data: signingReminderSenderDependencyException.Data);

                throw await CreateAndLogDependencyExceptionAsync(
                    failedSigningReminderSenderException);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested is false)
            {
                var timeoutException =
                    new TimeoutException("The dependency operation timed out.");

                var timeoutSigningReminderException =
                    new TimeoutSigningReminderException(
                        message: "Failed signing reminder timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(
                    timeoutSigningReminderException);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception serviceException)
            {
                var failedSigningReminderServiceException =
                    new FailedSigningReminderServiceException(
                        message: "Failed signing reminder service error occurred, contact support.",
                        innerException: serviceException,
                        data: serviceException.Data);

                throw await CreateAndLogServiceExceptionAsync(
                    failedSigningReminderServiceException);
            }
        }

        private async ValueTask<SigningReminderValidationException>
            CreateAndLogValidationExceptionAsync(Xeption exception)
        {
            var signingReminderValidationException =
                new SigningReminderValidationException(
                    message: "Signing reminder validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(signingReminderValidationException);

            return signingReminderValidationException;
        }

        private async ValueTask<SigningReminderDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var signingReminderDependencyValidationException =
                new SigningReminderDependencyValidationException(
                    message: "Signing reminder dependency validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(signingReminderDependencyValidationException);

            return signingReminderDependencyValidationException;
        }

        private async ValueTask<SigningReminderDependencyException>
            CreateAndLogDependencyExceptionAsync(Xeption exception)
        {
            var signingReminderDependencyException =
                new SigningReminderDependencyException(
                    message: "Signing reminder dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(signingReminderDependencyException);

            return signingReminderDependencyException;
        }

        private async ValueTask<SigningReminderServiceException>
            CreateAndLogServiceExceptionAsync(Xeption exception)
        {
            var signingReminderServiceException =
                new SigningReminderServiceException(
                    message: "Signing reminder service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(signingReminderServiceException);

            return signingReminderServiceException;
        }
    }
}
