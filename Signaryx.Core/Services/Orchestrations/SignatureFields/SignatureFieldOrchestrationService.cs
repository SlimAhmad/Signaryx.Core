// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Brokers.DateTimes;
using Signaryx.Core.Brokers.Loggings;
using Signaryx.Core.Models.Services.Foundations.SignatureFields;
using Signaryx.Core.Services.Foundations.Pdfs;
using Signaryx.Core.Services.Foundations.SignatureFields;

namespace Signaryx.Core.Services.Orchestrations.SignatureFields
{
    internal partial class SignatureFieldOrchestrationService : ISignatureFieldOrchestrationService
    {
        private readonly ISignatureFieldService signatureFieldService;
        private readonly IPdfService pdfService;
        private readonly IDateTimeBroker dateTimeBroker;
        private readonly ILoggingBroker loggingBroker;

        public SignatureFieldOrchestrationService(
            ISignatureFieldService signatureFieldService,
            IPdfService pdfService,
            IDateTimeBroker dateTimeBroker,
            ILoggingBroker loggingBroker)
        {
            this.signatureFieldService = signatureFieldService;
            this.pdfService = pdfService;
            this.dateTimeBroker = dateTimeBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<Stream> StampSignatureFieldsAsync(
            Stream content,
            List<SignatureField> signatureFields,
            CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();
    }
}
