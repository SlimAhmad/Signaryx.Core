// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Signaryx.Abstractions.Pdfs
{
    public interface IPdfEngine
    {
        /// <summary>
        /// Draws an image on a PDF and returns the new PDF at its start. The given content is not
        /// changed. A PDF that is already digitally signed must be refused, because stamping it would
        /// break its signatures.
        /// </summary>
        /// <exception cref="Exceptions.PdfEngineValidationException">
        /// The PDF or the stamp can't be used: for example the PDF is damaged, password protected or
        /// already signed, it doesn't have the page, or the image isn't a PNG or JPEG.
        /// </exception>
        /// <exception cref="Exceptions.PdfEngineDependencyException">The engine failed.</exception>
        ValueTask<Stream> StampPdfAsync(
            Stream content,
            PdfStamp stamp,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Checks every digital signature in a PDF. The list is empty when the PDF has none. A change made
        /// after signing must make a signature invalid, unless the signature allows it.
        /// </summary>
        /// <exception cref="Exceptions.PdfEngineValidationException">The PDF can't be read.</exception>
        /// <exception cref="Exceptions.PdfEngineDependencyException">The engine failed.</exception>
        ValueTask<List<PdfSignature>> CheckPdfSignaturesAsync(
            Stream content,
            CancellationToken cancellationToken = default);
    }
}
