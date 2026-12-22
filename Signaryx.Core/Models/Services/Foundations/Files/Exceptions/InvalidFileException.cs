// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Foundations.Files.Exceptions
{
    public class InvalidFileException : Xeption
    {
        public InvalidFileException(string message)
            : base(message)
        { }
    }
}
