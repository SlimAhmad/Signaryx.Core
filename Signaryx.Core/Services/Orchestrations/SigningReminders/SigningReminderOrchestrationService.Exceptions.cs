// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Orchestrations.SigningReminders.Exceptions;
using Xeptions;

namespace Signaryx.Core.Services.Orchestrations.SigningReminders
{
    internal partial class SigningReminderOrchestrationService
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
            catch (InvalidSigningReminderOrchestrationException invalidSigningReminderOrchestrationException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidSigningReminderOrchestrationException);
            }
        }

        private async ValueTask<SigningReminderOrchestrationValidationException>
            CreateAndLogValidationExceptionAsync(Xeption exception)
        {
            var signingReminderOrchestrationValidationException =
                new SigningReminderOrchestrationValidationException(
                    message: "Signing reminder orchestration validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(signingReminderOrchestrationValidationException);

            return signingReminderOrchestrationValidationException;
        }
    }
}
