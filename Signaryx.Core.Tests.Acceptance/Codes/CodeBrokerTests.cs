// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Signaryx.Core.Brokers.Codes;

namespace Signaryx.Core.Tests.Acceptance.Codes
{
    public class CodeBrokerTests
    {
        private readonly ICodeBroker codeBroker;

        public CodeBrokerTests() =>
            this.codeBroker = new CodeBroker();

        [Fact]
        public async Task ShouldGenerateCodeAsync()
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            // when
            string actualCode =
                await this.codeBroker.GenerateCodeAsync(cancellationToken);

            // then
            actualCode.Should().MatchRegex("^[0-9]{6}$");
        }

        [Theory]
        [InlineData("012345", true)]
        [InlineData("012346", false)]
        [InlineData("12345", false)]
        public async Task ShouldOnlyAcceptTheHashedCodeAsync(string inputCode, bool expectedAnswer)
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            string hash =
                await this.codeBroker.HashCodeAsync(code: "012345", cancellationToken);

            // when
            bool actualAnswer =
                await this.codeBroker.VerifyCodeAsync(inputCode, hash, cancellationToken);

            // then
            actualAnswer.Should().Be(expectedAnswer);
        }

        [Fact]
        public async Task ShouldHashTheSameCodeDifferentlyEveryTimeAsync()
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            string code = "012345";

            // when
            string firstHash = await this.codeBroker.HashCodeAsync(code, cancellationToken);
            string secondHash = await this.codeBroker.HashCodeAsync(code, cancellationToken);

            // then
            firstHash.Should().NotContain(code);
            secondHash.Should().NotBe(firstHash);
        }
    }
}
