// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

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
    }
}
