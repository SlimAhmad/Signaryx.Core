// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections;
using Xeptions;

namespace Signaryx.Avalonia.Models.Services.Foundations.Signings.Exceptions
{
    public class FailedSigningDependencyException : Xeption
    {
        public FailedSigningDependencyException(string message, Exception innerException, IDictionary data)
            : base(message, innerException, data)
        { }
    }
}
