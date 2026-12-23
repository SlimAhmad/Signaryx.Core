// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.IO;
using System.Linq;
using Signaryx.Abstractions.SigningProviders;
using Signaryx.DocuSeal.Models.Accounts;
using Signaryx.DocuSeal.Models.Exceptions;
using Signaryx.DocuSeal.Models.Submissions;

namespace Signaryx.DocuSeal
{
    public partial class DocuSealProvider
    {
        private static void ValidateAccount(DocuSealAccount account)
        {
            if (string.IsNullOrWhiteSpace(account?.ApiKey))
            {
                throw new InvalidDocuSealAccountException(message: "DocuSeal API key is required.");
            }

            bool isAddress = Uri.TryCreate(account.ApiAddress, UriKind.Absolute, out Uri apiAddress);

            if (isAddress is false || IsSecure(apiAddress) is false)
            {
                throw new InvalidDocuSealAccountException(
                    message: "DocuSeal API address must start with https.");
            }
        }

        private static bool IsSecure(Uri address)
        {
            return address.Scheme == Uri.UriSchemeHttps
                || (address.Scheme == Uri.UriSchemeHttp && address.IsLoopback);
        }
    }
}
