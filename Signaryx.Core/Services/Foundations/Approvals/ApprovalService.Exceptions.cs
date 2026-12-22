// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Foundations.Approvals.Exceptions;
using Xeptions;

namespace Signaryx.Core.Services.Foundations.Approvals
{
    internal partial class ApprovalService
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
            catch (NullApprovalException nullApprovalException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullApprovalException);
            }
            catch (InvalidApprovalException invalidApprovalException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidApprovalException);
            }
        }

        private async ValueTask<ApprovalValidationException>
            CreateAndLogValidationExceptionAsync(Xeption exception)
        {
            var approvalValidationException =
                new ApprovalValidationException(
                    message: "Approval validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(approvalValidationException);

            return approvalValidationException;
        }
    }
}
