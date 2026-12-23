// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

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
    }
}
