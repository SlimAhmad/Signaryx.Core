// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Microsoft.Extensions.DependencyInjection;
using Moq;
using Signaryx.Core.Clients.ProviderSignings;
using Signaryx.Core.Models.Services.Coordinations.ProviderSignings.Exceptions;
using Signaryx.Core.Services.Coordinations.ProviderSignings;
using Tynamix.ObjectFiller;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Clients.ProviderSignings
{
    public partial class ProviderSigningsClientTests
    {
        private readonly Mock<IProviderSigningCoordinationService> providerSigningCoordinationServiceMock;
        private readonly IProviderSigningsClient providerSigningsClient;

        public ProviderSigningsClientTests()
        {
            this.providerSigningCoordinationServiceMock = new Mock<IProviderSigningCoordinationService>();
            var services = new ServiceCollection();
            services.AddTransient(_ => this.providerSigningCoordinationServiceMock.Object);

            this.providerSigningsClient = new ProviderSigningsClient(
                services.BuildServiceProvider().GetRequiredService<IServiceScopeFactory>());
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        public static TheoryData<Xeption> ValidationExceptions()
        {
            var innerException = new Xeption(message: GetRandomString());

            return new TheoryData<Xeption>
            {
                new ProviderSigningCoordinationValidationException(
                    message: GetRandomString(),
                    innerException),

                new ProviderSigningCoordinationDependencyValidationException(
                    message: GetRandomString(),
                    innerException)
            };
        }

        public static TheoryData<Xeption> DependencyExceptions()
        {
            var innerException = new Xeption(message: GetRandomString());

            return new TheoryData<Xeption>
            {
                new ProviderSigningCoordinationDependencyException(
                    message: GetRandomString(),
                    innerException),

                new ProviderSigningCoordinationServiceException(
                    message: GetRandomString(),
                    innerException)
            };
        }
    }
}
