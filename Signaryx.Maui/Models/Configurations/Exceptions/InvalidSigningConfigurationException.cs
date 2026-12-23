// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Maui.Models.Configurations.Exceptions
{
    public class InvalidSigningConfigurationException : Xeption
    {
        public InvalidSigningConfigurationException(string message)
            : base(message)
        { }
    }
}
