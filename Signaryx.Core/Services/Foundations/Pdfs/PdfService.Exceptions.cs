// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Abstractions.Pdfs.Exceptions;
using Signaryx.Core.Models.Services.Foundations.Pdfs.Exceptions;
using Xeptions;

namespace Signaryx.Core.Services.Foundations.Pdfs
{
    internal partial class PdfService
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
            catch (NullPdfContentException nullPdfContentException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullPdfContentException);
            }
            catch (NullPdfStampException nullPdfStampException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullPdfStampException);
            }
            catch (InvalidPdfException invalidPdfException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidPdfException);
            }
            catch (PdfEngineValidationException pdfEngineValidationException)
            {
                var refusedPdfException =
                    new RefusedPdfException(
                        message: "PDF engine refused the PDF, fix the errors and try again.",
                        innerException: pdfEngineValidationException,
                        data: pdfEngineValidationException.Data);

                throw await CreateAndLogDependencyValidationExceptionAsync(refusedPdfException);
            }
            catch (PdfEngineDependencyException pdfEngineDependencyException)
            {
                var failedPdfEngineException =
                    new FailedPdfEngineException(
                        message: "Failed PDF engine error occurred, contact support.",
                        innerException: pdfEngineDependencyException,
                        data: pdfEngineDependencyException.Data);

                throw await CreateAndLogDependencyExceptionAsync(failedPdfEngineException);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested is false)
            {
                var timeoutException =
                    new TimeoutException("The dependency operation timed out.");

                var timeoutPdfException =
                    new TimeoutPdfException(
                        message: "Failed PDF timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(timeoutPdfException);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception serviceException)
            {
                var failedPdfServiceException =
                    new FailedPdfServiceException(
                        message: "Failed PDF service error occurred, contact support.",
                        innerException: serviceException,
                        data: serviceException.Data);

                throw await CreateAndLogServiceExceptionAsync(failedPdfServiceException);
            }
        }

        private async ValueTask<PdfValidationException>
            CreateAndLogValidationExceptionAsync(Xeption exception)
        {
            var pdfValidationException =
                new PdfValidationException(
                    message: "PDF validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(pdfValidationException);

            return pdfValidationException;
        }

        private async ValueTask<PdfDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var pdfDependencyValidationException =
                new PdfDependencyValidationException(
                    message: "PDF dependency validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(pdfDependencyValidationException);

            return pdfDependencyValidationException;
        }

        private async ValueTask<PdfDependencyException>
            CreateAndLogDependencyExceptionAsync(Xeption exception)
        {
            var pdfDependencyException =
                new PdfDependencyException(
                    message: "PDF dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(pdfDependencyException);

            return pdfDependencyException;
        }

        private async ValueTask<PdfServiceException>
            CreateAndLogServiceExceptionAsync(Xeption exception)
        {
            var pdfServiceException =
                new PdfServiceException(
                    message: "PDF service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(pdfServiceException);

            return pdfServiceException;
        }
    }
}
