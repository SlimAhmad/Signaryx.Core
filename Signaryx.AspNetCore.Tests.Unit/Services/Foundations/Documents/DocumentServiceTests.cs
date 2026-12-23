// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using Moq;
using Signaryx.AspNetCore.Brokers.Loggings;
using Signaryx.AspNetCore.Brokers.Signaryxes;
using Signaryx.AspNetCore.Services.Foundations.Documents;

namespace Signaryx.AspNetCore.Tests.Unit.Services.Foundations.Documents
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
