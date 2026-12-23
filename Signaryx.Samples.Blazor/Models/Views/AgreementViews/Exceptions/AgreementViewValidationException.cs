// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Samples.Blazor.Models.Views.AgreementViews.Exceptions
{
    public class AgreementViewValidationException : Xeption
    {
        public AgreementViewValidationException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
