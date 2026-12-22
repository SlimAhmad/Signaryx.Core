// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.IO;
using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Orchestrations.Documents.Exceptions;

namespace Signaryx.Core.Services.Orchestrations.Documents
{
    internal partial class DocumentOrchestrationService
    {
        private static void ValidateDocumentOnAdd(Document document, Stream content)
        {
            ValidateDocumentIsNotNull(document);
            ValidateContentIsNotNull(content);
        }

        private static void ValidateDocumentIsNotNull(Document document)
        {
            if (document is null)
            {
                throw new NullDocumentOrchestrationException(
                    message: "Document is null.");
            }
        }

        private static void ValidateContentIsNotNull(Stream content)
        {
            if (content is null)
            {
                throw new NullDocumentOrchestrationContentException(
                    message: "Document content is null.");
            }
        }
    }
}
