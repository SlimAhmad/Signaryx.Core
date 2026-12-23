// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Microsoft.Extensions.DependencyInjection;
using Moq;
using Signaryx.Core.Clients.SigningReminders;
using Signaryx.Core.Models.Services.Orchestrations.SigningReminders.Exceptions;
using Signaryx.Core.Services.Orchestrations.SigningReminders;
using Tynamix.ObjectFiller;
using Xeptions;

namespace Signaryx.Core.Tests.Unit.Clients.SigningReminders
{
    public partial class SigningRemindersClientTests
    {
        private readonly Mock<ISigningReminderOrchestrationService> signingReminderOrchestrationServiceMock;
        private readonly ISigningRemindersClient signingRemindersClient;

        public SigningRemindersClientTests()
        {
            this.signingReminderOrchestrationServiceMock = new Mock<ISigningReminderOrchestrationService>();
            var services = new ServiceCollection();
            services.AddTransient(_ => this.signingReminderOrchestrationServiceMock.Object);

            this.signingRemindersClient = new SigningRemindersClient(
                services.BuildServiceProvider().GetRequiredService<IServiceScopeFactory>());
        }

        private static string GetRandomString() =>
            new MnemonicString().GetValue();

        public static TheoryData<Xeption> ValidationExceptions()
        {
            var innerException = new Xeption(message: GetRandomString());

            return new TheoryData<Xeption>
            {
                new SigningReminderOrchestrationValidationException(
                    message: GetRandomString(),
                    innerException),

                new SigningReminderOrchestrationDependencyValidationException(
                    message: GetRandomString(),
                    innerException)
            };
        }

        public static TheoryData<Xeption> DependencyExceptions()
        {
            var innerException = new Xeption(message: GetRandomString());

            return new TheoryData<Xeption>
            {
                new SigningReminderOrchestrationDependencyException(
                    message: GetRandomString(),
                    innerException),

                new SigningReminderOrchestrationServiceException(
                    message: GetRandomString(),
                    innerException)
            };
        }
    }
}
