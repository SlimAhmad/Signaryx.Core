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
        /// Says whether the app gave the engine a certificate, so that it can seal PDFs.
        /// </summary>
        ValueTask<bool> CanSealPdfsAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Signs a finished PDF with the app's certificate, so that any later change can be detected, and
        /// returns the new PDF at its start. The given content is not changed. Signatures that the PDF
        /// already has must stay intact.
        /// </summary>
        /// <exception cref="Exceptions.PdfEngineValidationException">
        /// The PDF can't be sealed: for example it is damaged, password protected, or locked by an earlier
        /// signature.
        /// </exception>
        /// <exception cref="Exceptions.PdfEngineDependencyException">
        /// The engine has no usable certificate, a service it needs could not be reached, or it failed. A
        /// weaker seal than the app asked for must never be returned.
        /// </exception>
        ValueTask<Stream> SealPdfAsync(
            Stream content,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Adds fresh evidence and a new timestamp to a signed PDF, so that its signatures can still be checked
        /// after the certificates of its earlier timestamps expire, and returns the new PDF at its start. The
        /// given content is not changed, and the new PDF must begin with it. No certificate is needed.
        /// </summary>
        /// <exception cref="Exceptions.PdfEngineValidationException">
        /// The PDF can't be read, has no signature, or has a signature that can't be confirmed now.
        /// </exception>
        /// <exception cref="Exceptions.PdfEngineDependencyException">
        /// The engine has no timestamp server, a service it needs could not be reached, or it failed.
        /// </exception>
        ValueTask<Stream> RenewPdfSealAsync(
            Stream content,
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
