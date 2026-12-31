// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;

namespace Signaryx.Core.Brokers.Codes
{
    internal class CodeBroker : ICodeBroker
    {
        private const int CodeLength = 6;
        private const int SaltSize = 16;
        private const int HashSize = 32;
        private const int Iterations = 100_000;
        private const char Separator = '.';

        public async ValueTask<string> GenerateCodeAsync(CancellationToken cancellationToken = default) =>
            RandomNumberGenerator.GetString(choices: "0123456789", length: CodeLength);

        public async ValueTask<string> HashCodeAsync(
            string code,
            CancellationToken cancellationToken = default)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
            byte[] hash = DeriveHash(code, salt);

            return $"{Convert.ToHexStringLower(salt)}{Separator}{Convert.ToHexStringLower(hash)}";
        }

        public async ValueTask<bool> VerifyCodeAsync(
            string code,
            string hash,
            CancellationToken cancellationToken = default)
        {
            string[] parts = hash.Split(Separator);
            byte[] salt = Convert.FromHexString(parts[0]);
            byte[] expectedHash = Convert.FromHexString(parts[1]);

            return CryptographicOperations.FixedTimeEquals(DeriveHash(code, salt), expectedHash);
        }

        // Slow on purpose: a short code is easy to guess for anyone who gets hold of a fast hash.
        private static byte[] DeriveHash(string code, byte[] salt) =>
            Rfc2898DeriveBytes.Pbkdf2(code, salt, Iterations, HashAlgorithmName.SHA256, HashSize);
    }
}
