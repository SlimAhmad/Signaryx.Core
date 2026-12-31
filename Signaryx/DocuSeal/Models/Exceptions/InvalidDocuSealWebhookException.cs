// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.DocuSeal.Models.Exceptions
{
    public class InvalidDocuSealWebhookException : Xeption
    {
        public InvalidDocuSealWebhookException(string message)
            : base(message)
        { }
    }
}
