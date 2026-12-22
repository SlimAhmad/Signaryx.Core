// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Foundations.AuditEvents.Exceptions;
using Xeptions;

namespace Signaryx.Core.Services.Foundations.AuditEvents
{
    internal partial class AuditEventService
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
            catch (NullAuditEventException nullAuditEventException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullAuditEventException);
            }
            catch (InvalidAuditEventException invalidAuditEventException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidAuditEventException);
            }
        }

        private async ValueTask<AuditEventValidationException>
            CreateAndLogValidationExceptionAsync(Xeption exception)
        {
            var auditEventValidationException =
                new AuditEventValidationException(
                    message: "Audit event validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(auditEventValidationException);

            return auditEventValidationException;
        }
    }
}
