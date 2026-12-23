// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Microsoft.Extensions.DependencyInjection;
using Moq;
using Signaryx.Core.Clients.SigningCodes;
using Signaryx.Core.Models.Services.Coordinations.SigningCodes.Exceptions;
using Signaryx.Core.Services.Coordinations.SigningCodes;
using Tynamix.ObjectFiller;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Clients.SigningCodes
{
    public partial class SigningCodesClientTests
    {
        private readonly Mock<ISigningCodeCoordinationService> signingCodeCoordinationServiceMock;
        private readonly ISigningCodesClient signingCodesClient;

        public SigningCodesClientTests()
        {
            this.signingCodeCoordinationServiceMock = new Mock<ISigningCodeCoordinationService>();
            var services = new ServiceCollection();
            services.AddTransient(_ => this.signingCodeCoordinationServiceMock.Object);

            this.signingCodesClient = new SigningCodesClient(
                services.BuildServiceProvider().GetRequiredService<IServiceScopeFactory>());
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        public static TheoryData<Xeption> ValidationExceptions()
        {
            var innerException = new Xeption(message: GetRandomString());

            return new TheoryData<Xeption>
            {
                new SigningCodeCoordinationValidationException(
                    message: GetRandomString(),
                    innerException),

                new SigningCodeCoordinationDependencyValidationException(
                    message: GetRandomString(),
                    innerException)
            };
        }

        public static TheoryData<Xeption> DependencyExceptions()
        {
            var innerException = new Xeption(message: GetRandomString());

            return new TheoryData<Xeption>
            {
                new SigningCodeCoordinationDependencyException(
                    message: GetRandomString(),
                    innerException),

                new SigningCodeCoordinationServiceException(
                    message: GetRandomString(),
                    innerException)
            };
        }
    }
}
