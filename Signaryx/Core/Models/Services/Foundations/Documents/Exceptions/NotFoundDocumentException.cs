// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Foundations.Documents.Exceptions
{
    public class NotFoundDocumentException : Xeption
    {
        public NotFoundDocumentException(string message)
            : base(message)
        { }
    }
}
