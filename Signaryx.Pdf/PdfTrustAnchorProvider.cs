// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using SimpleSign.Core.Extensions;

namespace Signaryx.Pdf
{
    /// <summary>
    /// Trusts the operating system's root certificates and those that the app gave.
    /// </summary>
    internal class PdfTrustAnchorProvider : ITrustAnchorProvider
    {
        private readonly IReadOnlyList<X509Certificate2> certificates;

        public PdfTrustAnchorProvider(IReadOnlyList<X509Certificate2> certificates) =>
            this.certificates = certificates;

        public string RegionCode => "ANY";
        public string DisplayName => "Signaryx";

        public IReadOnlyList<X509Certificate2> GetTrustAnchors()
        {
            return this.certificates.Where(IsRoot)
                .Concat(GetSystemRoots(StoreLocation.LocalMachine))
                    .Concat(GetSystemRoots(StoreLocation.CurrentUser))
                        .ToList();
        }

        public IReadOnlyList<X509Certificate2> GetIntermediateCertificates()
        {
            return this.certificates.Where(certificate => IsRoot(certificate) is false)
                .ToList();
        }

        private static bool IsRoot(X509Certificate2 certificate) =>
            certificate.SubjectName.RawData.AsSpan().SequenceEqual(certificate.IssuerName.RawData);

        private static X509Certificate2Collection GetSystemRoots(StoreLocation storeLocation)
        {
            using var store = new X509Store(StoreName.Root, storeLocation, OpenFlags.ReadOnly);

            return store.Certificates;
        }
    }
}
