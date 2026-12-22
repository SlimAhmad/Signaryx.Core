// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using Moq;
using Signaryx.Abstractions.Pdfs;
using Signaryx.Core.Brokers.Loggings;
using Signaryx.Core.Brokers.Pdfs;
using Signaryx.Core.Services.Foundations.Pdfs;
using Tynamix.ObjectFiller;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Services.Foundations.Pdfs
{
    public partial class PdfServiceTests
    {
        private readonly Mock<IPdfEngineBroker> pdfEngineBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly IPdfService pdfService;

        public PdfServiceTests()
        {
            this.pdfEngineBrokerMock = new Mock<IPdfEngineBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.pdfService = new PdfService(
                pdfEngineBroker: this.pdfEngineBrokerMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        private static int GetRandomNumber() =>
            new IntRange(min: 2, max: 9).GetValue();

        private static Stream CreateRandomStream() =>
            new MemoryStream(buffer: Guid.NewGuid().ToByteArray());

        private static PdfStamp CreateRandomStamp()
        {
            return new PdfStamp
            {
                Image = Guid.NewGuid().ToByteArray(),
                PageNumber = GetRandomNumber(),
                Left = GetRandomFraction(),
                Top = GetRandomFraction(),
                Width = GetRandomFraction(),
                Height = GetRandomFraction()
            };
        }

        private static double GetRandomFraction() =>
            GetRandomNumber() / 20.0;

        private static Stream CreateNonSeekableStream()
        {
            var streamMock = new Mock<Stream>();
            streamMock.Setup(stream => stream.CanRead).Returns(true);
            streamMock.Setup(stream => stream.CanSeek).Returns(false);
            streamMock.Setup(stream => stream.Length).Throws<NotSupportedException>();
            streamMock.Setup(stream => stream.Position).Throws<NotSupportedException>();

            return streamMock.Object;
        }

        private static Stream CreateInvalidStream()
        {
            var streamMock = new Mock<Stream>();
            streamMock.Setup(stream => stream.CanRead).Returns(false);
            streamMock.Setup(stream => stream.CanSeek).Returns(true);
            streamMock.Setup(stream => stream.Length).Returns(0);
            streamMock.Setup(stream => stream.Position).Returns(GetRandomNumber());

            return streamMock.Object;
        }

        public static TheoryData<Stream> ValidStreams() =>
            new TheoryData<Stream>
            {
                CreateRandomStream(),
                CreateNonSeekableStream()
            };

        private static List<PdfSignature> CreateRandomPdfSignatures()
        {
            var filler = new Filler<PdfSignature>();

            filler.Setup()
                .OnType<DateTimeOffset?>().Use(DateTimeOffset.UtcNow);

            return filler.Create(count: GetRandomNumber()).ToList();
        }
    }
}
