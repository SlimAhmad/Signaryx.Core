// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.DocuSeal.Models.Exceptions
{
    public class InvalidDocuSealRequestException : Xeption
    {
        public InvalidDocuSealRequestException(string message)
            : base(message)
        { }
    }
}
