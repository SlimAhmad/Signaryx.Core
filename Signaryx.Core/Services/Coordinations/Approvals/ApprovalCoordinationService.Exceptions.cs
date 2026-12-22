// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Coordinations.Approvals.Exceptions;
using Xeptions;

namespace Signaryx.Core.Services.Coordinations.Approvals
{
    internal partial class ApprovalCoordinationService
    {
        private delegate ValueTask<Document> ReturningDocumentFunction();

        private async ValueTask<Document> TryCatch(
            ReturningDocumentFunction returningDocumentFunction,
            CancellationToken cancellationToken)
        {
            try
            {
                return await returningDocumentFunction();
            }
            catch (NullApprovalCoordinationException nullApprovalCoordinationException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullApprovalCoordinationException);
            }
            catch (InvalidApprovalCoordinationException invalidApprovalCoordinationException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidApprovalCoordinationException);
            }
        }

        private async ValueTask<ApprovalCoordinationValidationException>
            CreateAndLogValidationExceptionAsync(Xeption exception)
        {
            var approvalCoordinationValidationException =
                new ApprovalCoordinationValidationException(
                    message: "Approval coordination validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(approvalCoordinationValidationException);

            return approvalCoordinationValidationException;
        }
    }
}
