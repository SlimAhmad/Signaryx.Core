// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.IO;
using Signaryx.Core.Models.Services.Foundations.Files.Exceptions;

namespace Signaryx.Core.Services.Foundations.Files
{
    internal partial class FileService
    {
        private static void ValidateContentIsNotNull(Stream content)
        {
            if (content is null)
            {
                throw new NullFileContentException(
                    message: "File content is null.");
            }
        }
    }
}
