// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Blazor.Models.Views.AgreementViews.Exceptions
{
    internal class InvalidAgreementViewException : Xeption
    {
        public InvalidAgreementViewException(string message)
            : base(message)
        { }
    }
}
