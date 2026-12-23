// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Avalonia.Models.Services.Orchestrations.SigningViews.Exceptions
{
    public class SigningViewOrchestrationServiceException : Xeption
    {
        public SigningViewOrchestrationServiceException(string message, Xeption innerException)
            : base(message, innerException)
        { }
    }
}
