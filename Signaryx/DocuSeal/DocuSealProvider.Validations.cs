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
        // PDF readers accept a few other bytes before the header.
        private const int MaximumPdfHeaderPosition = 1024;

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

            if (account.SigningAddress is null)
            {
                return;
            }

            bool isSigningAddress = Uri.TryCreate(account.SigningAddress, UriKind.Absolute, out Uri signingAddress);

            if (isSigningAddress is false || IsSecure(signingAddress) is false)
            {
                throw new InvalidDocuSealAccountException(
                    message: "DocuSeal signing address must start with https.");
            }
        }

        private static bool IsSecure(Uri address)
        {
            return address.Scheme == Uri.UriSchemeHttps
                || (address.Scheme == Uri.UriSchemeHttp && address.IsLoopback);
        }

        private static void ValidateSigningRequest(SigningRequest signingRequest, Stream content)
        {
            if (signingRequest is null || content is null)
            {
                throw new InvalidDocuSealRequestException(message: "Signing request and document are required.");
            }

            bool hasSigners = signingRequest.Signers?.Count > 0;

            if (hasSigners is false || signingRequest.Signers.Any(signer => signer?.Fields is not { Count: > 0 }))
            {
                throw new InvalidDocuSealRequestException(
                    message: "Signers are required, and each needs a place to sign.");
            }
        }

        // DocuSeal accepts any file and emails the signers, so a wrong file has to stop here.
        private static void ValidateFileIsPdf(byte[] file)
        {
            ReadOnlySpan<byte> start = file.AsSpan(0, Math.Min(file.Length, MaximumPdfHeaderPosition));

            if (start.IndexOf("%PDF-"u8) < 0)
            {
                throw new InvalidDocuSealRequestException(message: "Document must be a PDF.");
            }
        }

        private static void ValidateReference(string reference)
        {
            if (string.IsNullOrEmpty(reference) || reference.All(char.IsAsciiDigit) is false)
            {
                throw new InvalidDocuSealRequestException(message: "Reference is not a DocuSeal submission.");
            }
        }

        private static void ValidateSubmissionIsNotCompleted(Submission submission)
        {
            if (submission.Status == CompletedStatus)
            {
                throw new InvalidDocuSealRequestException(message: "Everyone already signed this submission.");
            }
        }

        private static void ValidateSubmissionIsCompleted(Submission submission)
        {
            if (submission.Status != CompletedStatus)
            {
                throw new InvalidDocuSealRequestException(message: "Submission is not completed yet.");
            }
        }

        private static void ValidateSubmitter(Submitter submitter)
        {
            if (submitter is null)
            {
                throw new InvalidDocuSealRequestException(message: "This person is not a signer of the submission.");
            }

            bool isSlug = string.IsNullOrEmpty(submitter.Slug) is false
                && submitter.Slug.All(character => char.IsAsciiLetterOrDigit(character) || character is '-' or '_');

            if (isSlug is false)
            {
                throw new FailedDocuSealException(message: "DocuSeal did not return a signing page.");
            }
        }

        private static void ValidateDocuments(SubmissionDocuments submissionDocuments, DocuSealAccount account)
        {
            if (submissionDocuments.Documents?.Count != 1)
            {
                throw new FailedDocuSealException(message: "DocuSeal did not return exactly one document.");
            }

            bool isAddress = Uri.TryCreate(
                submissionDocuments.Documents.Single().Url, UriKind.Absolute, out Uri documentAddress);

            if (isAddress is false || IsSecure(documentAddress) is false)
            {
                throw new FailedDocuSealException(message: "DocuSeal returned an address that is not secure.");
            }
        }
    }
}
