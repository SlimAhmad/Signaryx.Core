// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Samples.Blazor.Models.Views.AgreementViews.Exceptions
{
    public class AgreementViewServiceException : Xeption
    {
        public AgreementViewServiceException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
