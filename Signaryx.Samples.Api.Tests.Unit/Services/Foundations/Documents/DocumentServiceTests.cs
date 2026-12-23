// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using Moq;
using Signaryx.Samples.Api.Brokers.Loggings;
using Signaryx.Samples.Api.Brokers.Signaryxes;
using Signaryx.Samples.Api.Services.Foundations.Documents;

namespace Signaryx.Samples.Api.Tests.Unit.Services.Foundations.Documents
{
    public partial class DocumentServiceTests
    {
        private readonly Mock<ISignaryxBroker> signaryxBrokerMock = new();
        private readonly Mock<ILoggingBroker> loggingBrokerMock = new();
        private readonly IDocumentService documentService;

        public DocumentServiceTests()
        {
            this.documentService = new DocumentService(
                this.signaryxBrokerMock.Object,
                this.loggingBrokerMock.Object);
        }

        private static CancellationToken TestToken =>
            TestContext.Current.CancellationToken;

        private void VerifyNoOtherCalls()
        {
            this.signaryxBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
