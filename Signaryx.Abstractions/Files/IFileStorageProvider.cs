// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Signaryx.Abstractions.Files
{
    public interface IFileStorageProvider
    {
        /// <summary>
        /// Saves a file and returns the reference that finds it again. The path is relative and
        /// separated by '/'. Signaryx puts the content's hash in the path, so saving to an existing
        /// path replaces the file with the same content. A failed save must leave no partial file.
        /// </summary>
        /// <exception cref="IOException">The storage failed or could not be reached.</exception>
        /// <exception cref="System.UnauthorizedAccessException">The storage refused access.</exception>
        ValueTask<string> SaveFileAsync(
            string filePath,
            Stream content,
            CancellationToken cancellationToken = default);
    }
}
