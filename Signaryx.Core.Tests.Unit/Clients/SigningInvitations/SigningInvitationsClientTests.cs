// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Microsoft.Extensions.DependencyInjection;
using Moq;
using Signaryx.Core.Clients.SigningInvitations;
using Signaryx.Core.Models.Services.Managements.SigningInvitations.Exceptions;
using Signaryx.Core.Services.Managements.SigningInvitations;
using Tynamix.ObjectFiller;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Clients.SigningInvitations
{
    public partial class SigningInvitationsClientTests
    {
        private readonly Mock<ISigningInvitationManagementService> signingInvitationManagementServiceMock;
        private readonly ISigningInvitationsClient signingInvitationsClient;

        public SigningInvitationsClientTests()
        {
            this.signingInvitationManagementServiceMock = new Mock<ISigningInvitationManagementService>();
            var services = new ServiceCollection();
            services.AddTransient(_ => this.signingInvitationManagementServiceMock.Object);

            this.signingInvitationsClient = new SigningInvitationsClient(
                services.BuildServiceProvider().GetRequiredService<IServiceScopeFactory>());
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        public static TheoryData<Xeption> ValidationExceptions()
        {
            var innerException = new Xeption(message: GetRandomString());

            return new TheoryData<Xeption>
            {
                new SigningInvitationManagementValidationException(
                    message: GetRandomString(),
                    innerException),

                new SigningInvitationManagementDependencyValidationException(
                    message: GetRandomString(),
                    innerException)
            };
        }

        public static TheoryData<Xeption> DependencyExceptions()
        {
            var innerException = new Xeption(message: GetRandomString());

            return new TheoryData<Xeption>
            {
                new SigningInvitationManagementDependencyException(
                    message: GetRandomString(),
                    innerException),

                new SigningInvitationManagementServiceException(
                    message: GetRandomString(),
                    innerException)
            };
        }
    }
}
