// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Samples.Api.Models.Services.Foundations.Documents.Exceptions
{
    public class DocumentDependencyException : Xeption
    {
        public DocumentDependencyException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
