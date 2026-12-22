// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Foundations.Approvals.Exceptions;
using Signaryx.Core.Models.Services.Foundations.Pdfs.Exceptions;
using Signaryx.Core.Models.Services.Foundations.SignatureIdentities.Exceptions;
using Signaryx.Core.Models.Services.Orchestrations.Stampings.Exceptions;
using Xeptions;

namespace Signaryx.Core.Services.Orchestrations.Stampings
{
    internal partial class StampingOrchestrationService
    {
        private delegate ValueTask<Stream> ReturningPdfFunction();

        private async ValueTask<Stream> TryCatch(
            ReturningPdfFunction returningPdfFunction,
            CancellationToken cancellationToken)
        {
            try
            {
                return await returningPdfFunction();
            }
            catch (NullStampingOrchestrationException nullStampingOrchestrationException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullStampingOrchestrationException);
            }
            catch (InvalidStampingOrchestrationException invalidStampingOrchestrationException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidStampingOrchestrationException);
            }
            catch (SignatureIdentityValidationException signatureIdentityValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(signatureIdentityValidationException);
            }
            catch (SignatureIdentityDependencyValidationException signatureIdentityDependencyValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    signatureIdentityDependencyValidationException);
            }
            catch (ApprovalValidationException approvalValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(approvalValidationException);
            }
            catch (ApprovalDependencyValidationException approvalDependencyValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(approvalDependencyValidationException);
            }
            catch (PdfValidationException pdfValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(pdfValidationException);
            }
            catch (PdfDependencyValidationException pdfDependencyValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(pdfDependencyValidationException);
            }
            catch (SignatureIdentityDependencyException signatureIdentityDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(signatureIdentityDependencyException);
            }
            catch (SignatureIdentityServiceException signatureIdentityServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(signatureIdentityServiceException);
            }
            catch (ApprovalDependencyException approvalDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(approvalDependencyException);
            }
            catch (ApprovalServiceException approvalServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(approvalServiceException);
            }
            catch (PdfDependencyException pdfDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(pdfDependencyException);
            }
            catch (PdfServiceException pdfServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(pdfServiceException);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception serviceException)
            {
                var failedStampingOrchestrationServiceException =
                    new FailedStampingOrchestrationServiceException(
                        message: "Failed stamping orchestration service error occurred, contact support.",
                        innerException: serviceException,
                        data: serviceException.Data);

                throw await CreateAndLogServiceExceptionAsync(
                    failedStampingOrchestrationServiceException);
            }
        }

        private async ValueTask<StampingOrchestrationValidationException>
            CreateAndLogValidationExceptionAsync(Xeption exception)
        {
            var stampingOrchestrationValidationException =
                new StampingOrchestrationValidationException(
                    message: "Stamping orchestration validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(stampingOrchestrationValidationException);

            return stampingOrchestrationValidationException;
        }

        private async ValueTask<StampingOrchestrationDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var stampingOrchestrationDependencyValidationException =
                new StampingOrchestrationDependencyValidationException(
                    message: "Stamping orchestration dependency validation error occurred, "
                        + "fix the errors and try again.",
                    innerException: exception.InnerException as Xeption);

            await this.loggingBroker.LogErrorAsync(stampingOrchestrationDependencyValidationException);

            return stampingOrchestrationDependencyValidationException;
        }

        private async ValueTask<StampingOrchestrationDependencyException>
            CreateAndLogDependencyExceptionAsync(Xeption exception)
        {
            var stampingOrchestrationDependencyException =
                new StampingOrchestrationDependencyException(
                    message: "Stamping orchestration dependency error occurred, contact support.",
                    innerException: exception.InnerException as Xeption);

            await this.loggingBroker.LogErrorAsync(stampingOrchestrationDependencyException);

            return stampingOrchestrationDependencyException;
        }

        private async ValueTask<StampingOrchestrationServiceException>
            CreateAndLogServiceExceptionAsync(Xeption exception)
        {
            var stampingOrchestrationServiceException =
                new StampingOrchestrationServiceException(
                    message: "Stamping orchestration service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(stampingOrchestrationServiceException);

            return stampingOrchestrationServiceException;
        }
    }
}
