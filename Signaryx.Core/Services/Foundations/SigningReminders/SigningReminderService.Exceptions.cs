// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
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
    }
}
