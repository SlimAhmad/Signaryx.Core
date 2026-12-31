// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Coordinations.Approvals.Exceptions;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Orchestrations.Documents.Exceptions;
using Signaryx.Core.Models.Services.Orchestrations.Stampings.Exceptions;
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
            catch (DocumentOrchestrationValidationException documentOrchestrationValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(documentOrchestrationValidationException);
            }
            catch (
                DocumentOrchestrationDependencyValidationException documentOrchestrationDependencyValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    documentOrchestrationDependencyValidationException);
            }
            catch (StampingOrchestrationValidationException stampingOrchestrationValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(stampingOrchestrationValidationException);
            }
            catch (
                StampingOrchestrationDependencyValidationException stampingOrchestrationDependencyValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    stampingOrchestrationDependencyValidationException);
            }
            catch (DocumentOrchestrationDependencyException documentOrchestrationDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(documentOrchestrationDependencyException);
            }
            catch (DocumentOrchestrationServiceException documentOrchestrationServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(documentOrchestrationServiceException);
            }
            catch (StampingOrchestrationDependencyException stampingOrchestrationDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(stampingOrchestrationDependencyException);
            }
            catch (StampingOrchestrationServiceException stampingOrchestrationServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(stampingOrchestrationServiceException);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception serviceException)
            {
                var failedApprovalCoordinationServiceException =
                    new FailedApprovalCoordinationServiceException(
                        message: "Failed approval coordination service error occurred, contact support.",
                        innerException: serviceException,
                        data: serviceException.Data);

                throw await CreateAndLogServiceExceptionAsync(
                    failedApprovalCoordinationServiceException);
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

        private async ValueTask<ApprovalCoordinationDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var approvalCoordinationDependencyValidationException =
                new ApprovalCoordinationDependencyValidationException(
                    message: "Approval coordination dependency validation error occurred, "
                        + "fix the errors and try again.",
                    innerException: exception.InnerException as Xeption);

            await this.loggingBroker.LogErrorAsync(approvalCoordinationDependencyValidationException);

            return approvalCoordinationDependencyValidationException;
        }

        private async ValueTask<ApprovalCoordinationDependencyException>
            CreateAndLogDependencyExceptionAsync(Xeption exception)
        {
            var approvalCoordinationDependencyException =
                new ApprovalCoordinationDependencyException(
                    message: "Approval coordination dependency error occurred, contact support.",
                    innerException: exception.InnerException as Xeption);

            await this.loggingBroker.LogErrorAsync(approvalCoordinationDependencyException);

            return approvalCoordinationDependencyException;
        }

        private async ValueTask<ApprovalCoordinationServiceException>
            CreateAndLogServiceExceptionAsync(Xeption exception)
        {
            var approvalCoordinationServiceException =
                new ApprovalCoordinationServiceException(
                    message: "Approval coordination service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(approvalCoordinationServiceException);

            return approvalCoordinationServiceException;
        }
    }
}
