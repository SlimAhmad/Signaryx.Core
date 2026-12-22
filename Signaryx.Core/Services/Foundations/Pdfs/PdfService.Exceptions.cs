// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.IO;
using System.Threading;
using System.Threading.Tasks;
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
    }
}
