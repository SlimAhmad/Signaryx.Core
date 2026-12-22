// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.IO;
using Signaryx.Core.Models.Services.Foundations.Hashes.Exceptions;

namespace Signaryx.Core.Services.Foundations.Hashes
{
    internal partial class HashService
    {
        private static void ValidateContentIsNotNull(Stream content)
        {
            if (content is null)
            {
                throw new NullHashContentException(
                    message: "Hash content is null.");
            }
        }
    }
}
