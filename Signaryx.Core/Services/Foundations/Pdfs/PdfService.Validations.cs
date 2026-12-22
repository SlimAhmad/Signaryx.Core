// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.IO;
using Signaryx.Abstractions.Pdfs;
using Signaryx.Core.Models.Services.Foundations.Pdfs.Exceptions;

namespace Signaryx.Core.Services.Foundations.Pdfs
{
    internal partial class PdfService
    {
        // Rounded fractions, such as 0.6666667 and 0.3333334, can add up to slightly more than 1.
        private const double RoundingTolerance = 0.000001;

        private static void ValidatePdfOnStamp(Stream content, PdfStamp stamp)
        {
            ValidateContentIsNotNull(content);
            ValidateStampIsNotNull(stamp);

            Validate(
                (Rule: IsNotReadable(content), Parameter: nameof(Stream.CanRead)),
                (Rule: IsEmpty(content), Parameter: nameof(Stream.Length)),
                (Rule: IsNotAtStart(content), Parameter: nameof(Stream.Position)),
                (Rule: IsInvalid(stamp.Image), Parameter: nameof(PdfStamp.Image)),
                (Rule: IsInvalid(stamp.PageNumber), Parameter: nameof(PdfStamp.PageNumber)),
                (Rule: IsInvalidPosition(stamp.Left), Parameter: nameof(PdfStamp.Left)),
                (Rule: IsInvalidPosition(stamp.Top), Parameter: nameof(PdfStamp.Top)),
                (Rule: IsInvalidLength(stamp.Left, stamp.Width), Parameter: nameof(PdfStamp.Width)),
                (Rule: IsInvalidLength(stamp.Top, stamp.Height), Parameter: nameof(PdfStamp.Height)));
        }

        private static void ValidateContent(Stream content)
        {
            ValidateContentIsNotNull(content);

            Validate(
                (Rule: IsNotReadable(content), Parameter: nameof(Stream.CanRead)),
                (Rule: IsEmpty(content), Parameter: nameof(Stream.Length)),
                (Rule: IsNotAtStart(content), Parameter: nameof(Stream.Position)));
        }

        private static void ValidateContentIsNotNull(Stream content)
        {
            if (content is null)
            {
                throw new NullPdfContentException(
                    message: "PDF content is null.");
            }
        }

        private static void ValidateStampIsNotNull(PdfStamp stamp)
        {
            if (stamp is null)
            {
                throw new NullPdfStampException(
                    message: "PDF stamp is null.");
            }
        }

        private static dynamic IsNotReadable(Stream content) => new
        {
            Condition = content.CanRead is false,
            Message = "Stream must be readable"
        };

        private static dynamic IsEmpty(Stream content) => new
        {
            Condition = content.CanSeek && content.Length == 0,
            Message = "Content is required"
        };

        private static dynamic IsNotAtStart(Stream content) => new
        {
            Condition = content.CanSeek && content.Position != 0,
            Message = "Stream must be at its start"
        };

        private static dynamic IsInvalid(byte[] image) => new
        {
            Condition = image is null || image.Length == 0,
            Message = "Image is required"
        };

        private static dynamic IsInvalid(int pageNumber) => new
        {
            Condition = pageNumber < 1,
            Message = "Value must be 1 or more"
        };

        private static dynamic IsInvalidPosition(double position) => new
        {
            Condition = position is not (>= 0 and < 1),
            Message = "Value must be from 0 up to 1"
        };

        private static dynamic IsInvalidLength(double position, double length) => new
        {
            Condition = length is not > 0 || position + length > 1 + RoundingTolerance,
            Message = "Value must be more than 0 and stay on the page"
        };

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidPdfException =
                new InvalidPdfException(
                    message: "PDF is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidPdfException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidPdfException.ThrowIfContainsErrors();
        }
    }
}
