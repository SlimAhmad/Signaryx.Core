// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading.Tasks;
using FluentAssertions;
using Signaryx.Samples.Api.Tests.Acceptance.Brokers;

namespace Signaryx.Samples.Api.Tests.Acceptance.Apis.Homes
{
    [Collection(nameof(ApiTestCollection))]
    public class HomeApiTests
    {
        private readonly ApiBroker apiBroker;

        public HomeApiTests(ApiBroker apiBroker) =>
            this.apiBroker = apiBroker;

        [Fact]
        public async Task ShouldSayThatApiIsRunningAsync()
        {
            // given . when
            string actualMessage = await this.apiBroker.AnonymousClient.GetStringAsync(
                "api/home", TestContext.Current.CancellationToken);

            // then
            actualMessage.Should().Be("Signaryx sample API is running.");
        }
    }
}
