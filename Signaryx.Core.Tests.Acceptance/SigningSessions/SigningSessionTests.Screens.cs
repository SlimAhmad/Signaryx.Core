// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Signaryx.Core.Clients;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Tests.Acceptance.Brokers;

namespace Signaryx.Core.Tests.Acceptance.SigningSessions
{
    public partial class SigningSessionTests
    {
        private const string AvaloniaApp = "Avalonia";
        private const string MauiApp = "MAUI";

        [Theory]
        [InlineData(ClientBroker.SqlServer, AvaloniaApp)]
        [InlineData(ClientBroker.SqlServer, MauiApp)]
        [InlineData(ClientBroker.PostgreSql, AvaloniaApp)]
        [InlineData(ClientBroker.PostgreSql, MauiApp)]
        public async Task ShouldSignOnScreenAsync(string databaseName, string appName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            ISignaryxClient signaryxClient =
                this.clientBroker.GetClient(databaseName);

            await using ApiBroker apiBroker =
                await ApiBroker.StartAsync(signaryxClient, cancellationToken);

            SigningSession signingSession =
                await CreateSigningSessionAsync(signaryxClient, cancellationToken);

            List<Participant> participants =
                CreateParticipants(signingSession, signingOrders: [1, 2]);

            participants[0].RequiresCode = true;

            await StartSigningSessionAsync(
                signaryxClient,
                signingSession,
                participants,
                CreateSignatureFields(signingSession, participants),
                cancellationToken);

            string firstToken =
                await CreateSignerTokenAsync(apiBroker, signingSession, participants[0], cancellationToken);

            string secondToken =
                await CreateSignerTokenAsync(apiBroker, signingSession, participants[1], cancellationToken);

            IScreenBroker firstScreen = CreateScreenBroker(appName);
            IScreenBroker secondScreen = CreateScreenBroker(appName);

            // when
            await firstScreen.OpenAsync(apiBroker.Address, firstToken, cancellationToken);
            await firstScreen.WaitForStateAsync("ConfirmingCode");
            await firstScreen.ClickAsync("SendCodeButton", cancellationToken);

            // The box for the code only appears once the code was sent.
            await firstScreen.TypeAsync("CodeBox", string.Empty, cancellationToken);
            string code = GetSentCode(CreateSigningAction(signingSession, participants[0]));
            await firstScreen.TypeAsync("CodeBox", code, cancellationToken);
            await firstScreen.ClickAsync("ConfirmButton", cancellationToken);
            await firstScreen.TypeAsync("NameBox", participants[0].Name, cancellationToken);
            await firstScreen.ClickAsync("SignButton", cancellationToken);
            await firstScreen.WaitForStateAsync("Signed");

            await secondScreen.OpenAsync(apiBroker.Address, secondToken, cancellationToken);
            await secondScreen.TypeAsync("NameBox", participants[1].Name, cancellationToken);
            await secondScreen.ClickAsync("SignButton", cancellationToken);
            await secondScreen.WaitForStateAsync("Completed");
            await firstScreen.CloseAsync(cancellationToken);
            await secondScreen.CloseAsync(cancellationToken);

            SigningSession storedSession =
                await signaryxClient.SigningSessions.RetrieveSigningSessionByIdAsync(
                    signingSession.TenantId, signingSession.Id, cancellationToken);

            // then
            storedSession.Status.Should().Be(SigningSessionStatus.Completed);
        }

        [Theory]
        [InlineData(ClientBroker.SqlServer, AvaloniaApp)]
        [InlineData(ClientBroker.SqlServer, MauiApp)]
        [InlineData(ClientBroker.PostgreSql, AvaloniaApp)]
        [InlineData(ClientBroker.PostgreSql, MauiApp)]
        public async Task ShouldDeclineOnScreenAsync(string databaseName, string appName)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            ISignaryxClient signaryxClient =
                this.clientBroker.GetClient(databaseName);

            await using ApiBroker apiBroker =
                await ApiBroker.StartAsync(signaryxClient, cancellationToken);

            SigningSession signingSession =
                await CreateSigningSessionAsync(signaryxClient, cancellationToken);

            List<Participant> participants =
                CreateParticipants(signingSession, signingOrders: [1]);

            await StartSigningSessionAsync(
                signaryxClient, signingSession, participants, signatureFields: [], cancellationToken);

            string signerToken =
                await CreateSignerTokenAsync(apiBroker, signingSession, participants[0], cancellationToken);

            IScreenBroker screenBroker = CreateScreenBroker(appName);

            // when
            await screenBroker.OpenAsync(apiBroker.Address, signerToken, cancellationToken);
            await screenBroker.ClickAsync("DeclineButton", cancellationToken);
            await screenBroker.TypeAsync("ReasonBox", "The salary is wrong", cancellationToken);
            await screenBroker.ClickAsync("ConfirmDeclineButton", cancellationToken);
            await screenBroker.WaitForStateAsync("Declined");
            await screenBroker.CloseAsync(cancellationToken);

            SigningSession storedSession =
                await signaryxClient.SigningSessions.RetrieveSigningSessionByIdAsync(
                    signingSession.TenantId, signingSession.Id, cancellationToken);

            // then
            storedSession.Status.Should().Be(SigningSessionStatus.Declined);
        }

        private static IScreenBroker CreateScreenBroker(string appName) =>
            appName is MauiApp ? new MauiScreenBroker() : new AvaloniaScreenBroker();
    }
}
