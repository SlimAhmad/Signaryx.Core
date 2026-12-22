// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections;
using Xeptions;

namespace Signaryx.Core.Models.Services.Foundations.Participants.Exceptions
{
    public class FailedStorageParticipantException : Xeption
    {
        public FailedStorageParticipantException(string message, Exception innerException, IDictionary data)
            : base(message, innerException, data)
        { }
    }
}
