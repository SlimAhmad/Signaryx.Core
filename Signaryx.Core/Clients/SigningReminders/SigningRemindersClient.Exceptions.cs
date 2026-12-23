// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Clients.SigningReminders.Exceptions;
using Signaryx.Core.Models.Services.Orchestrations.SigningReminders.Exceptions;
using Xeptions;

namespace Signaryx.Core.Clients.SigningReminders
{
    internal partial class SigningRemindersClient
    {
        private static async ValueTask<T> TryCatch<T>(
            Func<ValueTask<T>> returningFunction,
            CancellationToken cancellationToken)
        {
            try
            {
                return await returningFunction();
            }
            catch (SigningReminderOrchestrationValidationException signingReminderOrchestrationValidationException)
            {
                throw CreateValidationException(signingReminderOrchestrationValidationException);
            }
            catch (SigningReminderOrchestrationDependencyValidationException signingReminderOrchestrationDependencyValidationException)
            {
                throw CreateValidationException(signingReminderOrchestrationDependencyValidationException);
            }
        }

        private static SigningReminderClientValidationException CreateValidationException(Xeption exception)
        {
            return new SigningReminderClientValidationException(
                message: "Signing reminder client validation error occurred, fix the errors and try again.",
                innerException: exception.InnerException as Xeption);
        }
    }
}
