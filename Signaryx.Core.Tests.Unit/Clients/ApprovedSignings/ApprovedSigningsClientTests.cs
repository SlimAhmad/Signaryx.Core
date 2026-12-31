// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Microsoft.Extensions.DependencyInjection;
using Moq;
using Signaryx.Core.Clients.ApprovedSignings;
using Signaryx.Core.Models.Services.Managements.ApprovedSignings.Exceptions;
using Signaryx.Core.Services.Managements.ApprovedSignings;
using Tynamix.ObjectFiller;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Clients.ApprovedSignings
{
    public partial class ApprovedSigningsClientTests
    {
        private readonly Mock<IApprovedSigningManagementService> approvedSigningManagementServiceMock;
        private readonly IApprovedSigningsClient approvedSigningsClient;

        public ApprovedSigningsClientTests()
        {
            this.approvedSigningManagementServiceMock = new Mock<IApprovedSigningManagementService>();
            var services = new ServiceCollection();
            services.AddTransient(_ => this.approvedSigningManagementServiceMock.Object);

            this.approvedSigningsClient = new ApprovedSigningsClient(
                services.BuildServiceProvider().GetRequiredService<IServiceScopeFactory>());
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        public static TheoryData<Xeption> ValidationExceptions()
        {
            var innerException = new Xeption(message: GetRandomString());

            return new TheoryData<Xeption>
            {
                new ApprovedSigningManagementValidationException(
                    message: GetRandomString(),
                    innerException),

                new ApprovedSigningManagementDependencyValidationException(
                    message: GetRandomString(),
                    innerException)
            };
        }

        public static TheoryData<Xeption> DependencyExceptions()
        {
            var innerException = new Xeption(message: GetRandomString());

            return new TheoryData<Xeption>
            {
                new ApprovedSigningManagementDependencyException(
                    message: GetRandomString(),
                    innerException),

                new ApprovedSigningManagementServiceException(
                    message: GetRandomString(),
                    innerException)
            };
        }
    }
}
