// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Microsoft.Extensions.DependencyInjection;
using Moq;
using Signaryx.Core.Clients.SignatureIdentities;
using Signaryx.Core.Models.Services.Processings.SignatureIdentities.Exceptions;
using Signaryx.Core.Services.Processings.SignatureIdentities;
using Tynamix.ObjectFiller;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Clients.SignatureIdentities
{
    public partial class SignatureIdentitiesClientTests
    {
        private readonly Mock<ISignatureIdentityProcessingService> signatureIdentityProcessingServiceMock;
        private readonly ISignatureIdentitiesClient signatureIdentitiesClient;

        public SignatureIdentitiesClientTests()
        {
            this.signatureIdentityProcessingServiceMock = new Mock<ISignatureIdentityProcessingService>();
            var services = new ServiceCollection();
            services.AddTransient(_ => this.signatureIdentityProcessingServiceMock.Object);

            this.signatureIdentitiesClient = new SignatureIdentitiesClient(
                services.BuildServiceProvider().GetRequiredService<IServiceScopeFactory>());
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        public static TheoryData<Xeption> ValidationExceptions()
        {
            var innerException = new Xeption(message: GetRandomString());

            return new TheoryData<Xeption>
            {
                new SignatureIdentityProcessingValidationException(
                    message: GetRandomString(),
                    innerException),

                new SignatureIdentityProcessingDependencyValidationException(
                    message: GetRandomString(),
                    innerException)
            };
        }

        public static TheoryData<Xeption> DependencyExceptions()
        {
            var innerException = new Xeption(message: GetRandomString());

            return new TheoryData<Xeption>
            {
                new SignatureIdentityProcessingDependencyException(
                    message: GetRandomString(),
                    innerException),

                new SignatureIdentityProcessingServiceException(
                    message: GetRandomString(),
                    innerException)
            };
        }
    }
}
