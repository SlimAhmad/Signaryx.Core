// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Microsoft.Extensions.DependencyInjection;
using Moq;
using Signaryx.Core.Clients.SigningSessions;
using Signaryx.Core.Models.Services.Coordinations.SigningRequests.Exceptions;
using Signaryx.Core.Services.Coordinations.SigningRequests;
using Tynamix.ObjectFiller;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Clients.SigningSessions
{
    public partial class SigningSessionsClientTests
    {
        private readonly Mock<ISigningRequestCoordinationService> signingRequestCoordinationServiceMock;
        private readonly ISigningSessionsClient signingSessionsClient;

        public SigningSessionsClientTests()
        {
            this.signingRequestCoordinationServiceMock = new Mock<ISigningRequestCoordinationService>();
            var services = new ServiceCollection();
            services.AddTransient(_ => this.signingRequestCoordinationServiceMock.Object);

            this.signingSessionsClient = new SigningSessionsClient(
                services.BuildServiceProvider().GetRequiredService<IServiceScopeFactory>());
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        public static TheoryData<Xeption> ValidationExceptions()
        {
            var innerException = new Xeption(message: GetRandomString());

            return new TheoryData<Xeption>
            {
                new SigningRequestCoordinationValidationException(
                    message: GetRandomString(),
                    innerException),

                new SigningRequestCoordinationDependencyValidationException(
                    message: GetRandomString(),
                    innerException)
            };
        }

        public static TheoryData<Xeption> DependencyExceptions()
        {
            var innerException = new Xeption(message: GetRandomString());

            return new TheoryData<Xeption>
            {
                new SigningRequestCoordinationDependencyException(
                    message: GetRandomString(),
                    innerException),

                new SigningRequestCoordinationServiceException(
                    message: GetRandomString(),
                    innerException)
            };
        }
    }
}
