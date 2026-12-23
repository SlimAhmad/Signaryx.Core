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
            catch (
                SigningReminderOrchestrationDependencyValidationException
                    signingReminderOrchestrationDependencyValidationException)
            {
                throw CreateValidationException(signingReminderOrchestrationDependencyValidationException);
            }
            catch (SigningReminderOrchestrationDependencyException signingReminderOrchestrationDependencyException)
            {
                throw CreateDependencyException(signingReminderOrchestrationDependencyException);
            }
            catch (SigningReminderOrchestrationServiceException signingReminderOrchestrationServiceException)
            {
                throw CreateDependencyException(signingReminderOrchestrationServiceException);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception exception)
            {
                var failedSigningReminderClientServiceException =
                    new FailedSigningReminderClientServiceException(
                        message: "Failed signing reminder client service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw new SigningReminderClientServiceException(
                    message: "Signing reminder client service error occurred, contact support.",
                    innerException: failedSigningReminderClientServiceException);
            }
        }

        private static SigningReminderClientValidationException CreateValidationException(Xeption exception)
        {
            return new SigningReminderClientValidationException(
                message: "Signing reminder client validation error occurred, fix the errors and try again.",
                innerException: exception.InnerException as Xeption);
        }

        private static SigningReminderClientDependencyException CreateDependencyException(Xeption exception)
        {
            return new SigningReminderClientDependencyException(
                message: "Signing reminder client dependency error occurred, contact support.",
                innerException: exception.InnerException as Xeption);
        }
    }
}
