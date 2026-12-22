// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.IO;
using System.Threading.Tasks;
using Signaryx.Abstractions.Pdfs.Exceptions;
using Signaryx.Pdf.Models.Exceptions;
using Xeptions;

namespace Signaryx.Pdf
{
    public partial class PdfEngine
    {
        private delegate ValueTask<Stream> ReturningPdfFunction();

        private static async ValueTask<Stream> TryCatch(ReturningPdfFunction returningPdfFunction)
        {
            try
            {
                return await returningPdfFunction();
            }
            catch (InvalidPdfException invalidPdfException)
            {
                throw CreateValidationException(invalidPdfException);
            }
            catch (InvalidPdfStampException invalidPdfStampException)
            {
                throw CreateValidationException(invalidPdfStampException);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception exception)
            {
                var failedPdfEngineException =
                    new FailedPdfEngineException(
                        message: "Failed PDF engine error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw CreateDependencyException(failedPdfEngineException);
            }
        }

        private static PdfEngineValidationException CreateValidationException(Xeption exception)
        {
            return new PdfEngineValidationException(
                message: "PDF engine validation error occurred, fix the errors and try again.",
                innerException: exception,
                data: exception.Data);
        }

        private static PdfEngineDependencyException CreateDependencyException(Xeption exception)
        {
            return new PdfEngineDependencyException(
                message: "PDF engine dependency error occurred, contact support.",
                innerException: exception,
                data: exception.Data);
        }
    }
}
