// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using FluentAssertions;
using Npgsql;
using Signaryx.PostgreSql;

namespace Signaryx.Core.Tests.Acceptance.Storages
{
    public class PostgreSqlStorageBrokerProviderTests
    {
        [Theory]
        [InlineData(PostgresErrorCodes.UndefinedColumn, null, 207)]
        [InlineData(PostgresErrorCodes.UndefinedTable, null, 208)]
        [InlineData(PostgresErrorCodes.ForeignKeyViolation, "FK_Signers_Documents", 547)]
        [InlineData(PostgresErrorCodes.CheckViolation, "CK_Documents_Size", 547)]
        [InlineData(PostgresErrorCodes.UniqueViolation, "IX_Documents_Version", 2601)]
        [InlineData(PostgresErrorCodes.UniqueViolation, "PK_Documents", 2627)]
        [InlineData(PostgresErrorCodes.StringDataRightTruncation, null, 0)]
        public void ShouldGetSqlErrorCode(string sqlState, string constraintName, int expectedErrorCode)
        {
            // given
            var storageBrokerProvider =
                new PostgreSqlStorageBrokerProvider(connectionString: string.Empty);

            var postgresException =
                new PostgresException(
                    messageText: "Some error",
                    severity: "ERROR",
                    invariantSeverity: "ERROR",
                    sqlState: sqlState,
                    constraintName: constraintName);

            // when
            int actualErrorCode =
                storageBrokerProvider.GetSqlErrorCode(postgresException);

            // then
            actualErrorCode.Should().Be(expectedErrorCode);
        }
    }
}
