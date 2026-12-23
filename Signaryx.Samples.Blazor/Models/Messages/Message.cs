// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;

namespace Signaryx.Samples.Blazor.Models.Messages
{
    public class Message
    {
        public string Email { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
        public DateTimeOffset SentDate { get; set; }
    }
}
