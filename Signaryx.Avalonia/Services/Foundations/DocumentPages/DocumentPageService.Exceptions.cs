// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using PDFtoImage.Exceptions;
using Signaryx.Avalonia.Models.Services.Foundations.DocumentPages.Exceptions;
using Xeptions;

namespace Signaryx.Avalonia.Services.Foundations.DocumentPages
{
    internal partial class DocumentPageService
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
            catch (InvalidDocumentPageException invalidDocumentPageException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidDocumentPageException);
            }
            catch (PdfException pdfException)
            {
                var unreadableDocumentPageException =
                    new UnreadableDocumentPageException(
                        message: "Document can't be shown.",
                        innerException: pdfException,
                        data: pdfException.Data);

                throw await CreateAndLogDependencyValidationExceptionAsync(
                    unreadableDocumentPageException);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception exception)
            {
                var failedDocumentPageServiceException =
                    new FailedDocumentPageServiceException(
                        message: "Failed document page service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(
                    failedDocumentPageServiceException);
            }
        }

        private async ValueTask<DocumentPageValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var documentPageValidationException =
                new DocumentPageValidationException(
                    message: "Document page validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(documentPageValidationException);

            return documentPageValidationException;
        }

        private async ValueTask<DocumentPageDependencyValidationException> CreateAndLogDependencyValidationExceptionAsync(
            Xeption exception)
        {
            var documentPageDependencyValidationException =
                new DocumentPageDependencyValidationException(
                    message: "Document page dependency validation error occurred, " +
                            "fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(documentPageDependencyValidationException);

            return documentPageDependencyValidationException;
        }

        private async ValueTask<DocumentPageServiceException> CreateAndLogServiceExceptionAsync(
            Xeption exception)
        {
            var documentPageServiceException =
                new DocumentPageServiceException(
                    message: "Document page service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(documentPageServiceException);

            return documentPageServiceException;
        }
    }
}
