// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Microsoft.Extensions.DependencyInjection;
using Moq;
using Signaryx.Core.Clients.SignedDocuments;
using Signaryx.Core.Models.Services.Coordinations.SigningCompletions.Exceptions;
using Signaryx.Core.Services.Coordinations.SigningCompletions;
using Tynamix.ObjectFiller;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Clients.SignedDocuments
{
    public partial class SignedDocumentsClientTests
    {
        private readonly Mock<ISigningCompletionCoordinationService> signingCompletionCoordinationServiceMock;
        private readonly ISignedDocumentsClient signedDocumentsClient;

        public SignedDocumentsClientTests()
        {
            this.signingCompletionCoordinationServiceMock = new Mock<ISigningCompletionCoordinationService>();
            var services = new ServiceCollection();
            services.AddTransient(_ => this.signingCompletionCoordinationServiceMock.Object);

            this.signedDocumentsClient = new SignedDocumentsClient(
                services.BuildServiceProvider().GetRequiredService<IServiceScopeFactory>());
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        public static TheoryData<Xeption> ValidationExceptions()
        {
            var innerException = new Xeption(message: GetRandomString());

            return new TheoryData<Xeption>
            {
                new SigningCompletionCoordinationValidationException(
                    message: GetRandomString(),
                    innerException),

                new SigningCompletionCoordinationDependencyValidationException(
                    message: GetRandomString(),
                    innerException)
            };
        }

        public static TheoryData<Xeption> DependencyExceptions()
        {
            var innerException = new Xeption(message: GetRandomString());

            return new TheoryData<Xeption>
            {
                new SigningCompletionCoordinationDependencyException(
                    message: GetRandomString(),
                    innerException),

                new SigningCompletionCoordinationServiceException(
                    message: GetRandomString(),
                    innerException)
            };
        }
    }
}
