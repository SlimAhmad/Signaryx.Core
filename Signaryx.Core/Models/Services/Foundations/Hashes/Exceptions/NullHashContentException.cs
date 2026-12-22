// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Foundations.Hashes.Exceptions
{
    public class NullHashContentException : Xeption
    {
        public NullHashContentException(string message)
            : base(message)
        { }
    }
}
