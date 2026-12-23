// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections;
using Xeptions;

namespace Signaryx.Maui.Models.Services.Foundations.DocumentPages.Exceptions
{
    public class UnreadableDocumentPageException : Xeption
    {
        public UnreadableDocumentPageException(string message, Exception innerException, IDictionary data)
            : base(message, innerException, data)
        { }
    }
}
