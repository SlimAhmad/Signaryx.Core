// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Signaryx.Core.Models.Services.Foundations.Documents;
using Signaryx.Core.Models.Services.Orchestrations.Documents.Exceptions;

namespace Signaryx.Core.Services.Orchestrations.Documents
{
    internal partial class DocumentOrchestrationService
    {
        private static void ValidateDocumentIsNotNull(Document document)
        {
            if (document is null)
            {
                throw new NullDocumentOrchestrationException(
                    message: "Document is null.");
            }
        }
    }
}
