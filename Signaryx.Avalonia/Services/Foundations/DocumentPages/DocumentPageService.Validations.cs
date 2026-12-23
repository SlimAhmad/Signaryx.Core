// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Signaryx.Avalonia.Models.Services.Foundations.DocumentPages.Exceptions;

namespace Signaryx.Avalonia.Services.Foundations.DocumentPages
{
    internal partial class DocumentPageService
    {
        private static void ValidateDocument(byte[] document)
        {
            if (document is null || document.Length is 0)
            {
                throw new InvalidDocumentPageException(message: "Document is required.");
            }
        }
    }
}
