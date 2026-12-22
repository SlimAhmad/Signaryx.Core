// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Microsoft.Extensions.DependencyInjection;
using Moq;
using Signaryx.Core.Clients.Approvals;
using Signaryx.Core.Models.Services.Coordinations.Approvals.Exceptions;
using Signaryx.Core.Services.Coordinations.Approvals;
using Tynamix.ObjectFiller;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Clients.Approvals
{
    public partial class ApprovalsClientTests
    {
        private readonly Mock<IApprovalCoordinationService> approvalCoordinationServiceMock;
        private readonly IApprovalsClient approvalsClient;

        public ApprovalsClientTests()
        {
            this.approvalCoordinationServiceMock = new Mock<IApprovalCoordinationService>();
            var services = new ServiceCollection();
            services.AddTransient(_ => this.approvalCoordinationServiceMock.Object);

            this.approvalsClient = new ApprovalsClient(
                services.BuildServiceProvider().GetRequiredService<IServiceScopeFactory>());
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        public static TheoryData<Xeption> ValidationExceptions()
        {
            var innerException = new Xeption(message: GetRandomString());

            return new TheoryData<Xeption>
            {
                new ApprovalCoordinationValidationException(
                    message: GetRandomString(),
                    innerException),

                new ApprovalCoordinationDependencyValidationException(
                    message: GetRandomString(),
                    innerException)
            };
        }

        public static TheoryData<Xeption> DependencyExceptions()
        {
            var innerException = new Xeption(message: GetRandomString());

            return new TheoryData<Xeption>
            {
                new ApprovalCoordinationDependencyException(
                    message: GetRandomString(),
                    innerException),

                new ApprovalCoordinationServiceException(
                    message: GetRandomString(),
                    innerException)
            };
        }
    }
}
