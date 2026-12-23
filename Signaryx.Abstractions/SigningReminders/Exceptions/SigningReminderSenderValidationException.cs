// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using Xeptions;

namespace Signaryx.Abstractions.SigningReminders.Exceptions
{
    public class SigningReminderSenderValidationException : Xeption
    {
        public SigningReminderSenderValidationException(string message, Exception innerException = null)
            : base(message, innerException)
        { }
    }
}
