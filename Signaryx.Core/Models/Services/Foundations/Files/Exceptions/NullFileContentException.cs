// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Foundations.Files.Exceptions
{
    public class NullFileContentException : Xeption
    {
        public NullFileContentException(string message)
            : base(message)
        { }
    }
}
