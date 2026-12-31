// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;

namespace Signaryx.Abstractions.Pdfs
{
    /// <summary>
    /// A private key that never leaves the place it is kept, such as a key vault or a hardware module.
    /// </summary>
    public interface IPdfSealKey
    {
        /// <summary>
        /// Signs a hash with the certificate's private key. An RSA key must use PKCS #1 v1.5 padding. An
        /// elliptic curve key must return the signature as a DER sequence.
        /// </summary>
        ValueTask<byte[]> SignHashAsync(
            ReadOnlyMemory<byte> hash,
            HashAlgorithmName hashAlgorithm,
            CancellationToken cancellationToken = default);
    }
}
