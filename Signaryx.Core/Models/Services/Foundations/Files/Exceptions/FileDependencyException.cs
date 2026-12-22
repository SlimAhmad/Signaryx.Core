// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Foundations.Files.Exceptions
{
    internal class FileDependencyException : Xeption
    {
        public FileDependencyException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
