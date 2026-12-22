// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.Data.SqlClient;
using Signaryx.Core.Tests.Acceptance.Brokers;

namespace Signaryx.Core.Tests.Acceptance.Databases
{
    [Collection(nameof(ClientTestCollection))]
    public class DatabaseTests
    {
        private readonly ClientBroker clientBroker;

        public DatabaseTests(ClientBroker clientBroker) =>
            this.clientBroker = clientBroker;

        [Fact]
        public async Task ShouldConnectToDatabaseAsync()
        {
            // given
            CancellationToken cancellationToken =
                TestContext.Current.CancellationToken;

            string expectedDatabaseName = "SignaryxDB";

            await using var sqlConnection =
                new SqlConnection(this.clientBroker.ConnectionString);

            await using var sqlCommand =
                new SqlCommand(cmdText: "SELECT DB_NAME()", connection: sqlConnection);

            // when
            await sqlConnection.OpenAsync(cancellationToken);

            object actualDatabaseName =
                await sqlCommand.ExecuteScalarAsync(cancellationToken);

            // then
            actualDatabaseName.Should().Be(expectedDatabaseName);
        }
    }
}
