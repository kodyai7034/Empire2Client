using System;
using NUnit.Framework;
using Empire2.Shared.Utility;

namespace Empire2.Tests
{
    [TestFixture]
    public class JwtValidatorTests
    {
        private const string TestSecret = "test-jwt-secret-key-for-unit-tests";
        private const string TestUuid = "550e8400-e29b-41d4-a716-446655440000";

        private string CreateValidToken(long? expOverride = null)
        {
            var exp = expOverride ?? DateTimeOffset.UtcNow.ToUnixTimeSeconds() + 3600; // 1 hour from now
            return JwtValidator.CreateTestToken(TestUuid, exp, TestSecret);
        }

        [Test]
        public void ValidToken_ReturnsUuid()
        {
            var token = CreateValidToken();
            var result = JwtValidator.ValidateSupabaseJwt(token, TestSecret);
            Assert.AreEqual(TestUuid, result);
        }

        [Test]
        public void ExpiredToken_ReturnsNull()
        {
            var expired = DateTimeOffset.UtcNow.ToUnixTimeSeconds() - 60; // 1 minute ago
            var token = CreateValidToken(expired);
            var result = JwtValidator.ValidateSupabaseJwt(token, TestSecret);
            Assert.IsNull(result);
        }

        [Test]
        public void TamperedSignature_ReturnsNull()
        {
            var token = CreateValidToken();
            // Tamper with the last character of the signature
            var tampered = token.Substring(0, token.Length - 1) + (token[token.Length - 1] == 'A' ? 'B' : 'A');
            var result = JwtValidator.ValidateSupabaseJwt(tampered, TestSecret);
            Assert.IsNull(result);
        }

        [Test]
        public void WrongSecret_ReturnsNull()
        {
            var token = CreateValidToken();
            var result = JwtValidator.ValidateSupabaseJwt(token, "wrong-secret");
            Assert.IsNull(result);
        }

        [Test]
        public void MalformedToken_TwoParts_ReturnsNull()
        {
            var result = JwtValidator.ValidateSupabaseJwt("part1.part2", TestSecret);
            Assert.IsNull(result);
        }

        [Test]
        public void MalformedToken_FourParts_ReturnsNull()
        {
            var result = JwtValidator.ValidateSupabaseJwt("a.b.c.d", TestSecret);
            Assert.IsNull(result);
        }

        [Test]
        public void NullToken_ReturnsNull()
        {
            var result = JwtValidator.ValidateSupabaseJwt(null, TestSecret);
            Assert.IsNull(result);
        }

        [Test]
        public void EmptyToken_ReturnsNull()
        {
            var result = JwtValidator.ValidateSupabaseJwt("", TestSecret);
            Assert.IsNull(result);
        }

        [Test]
        public void NullSecret_ReturnsNull()
        {
            var token = CreateValidToken();
            var result = JwtValidator.ValidateSupabaseJwt(token, null);
            Assert.IsNull(result);
        }

        [Test]
        public void TamperedPayload_ReturnsNull()
        {
            var token = CreateValidToken();
            var parts = token.Split('.');
            // Modify the payload but keep the original signature
            var fakePayload = JwtValidator.Base64UrlEncode(
                System.Text.Encoding.UTF8.GetBytes("{\"sub\":\"hacker\",\"exp\":9999999999}"));
            var tampered = parts[0] + "." + fakePayload + "." + parts[2];
            var result = JwtValidator.ValidateSupabaseJwt(tampered, TestSecret);
            Assert.IsNull(result);
        }

        [Test]
        public void FutureExpiration_ReturnsUuid()
        {
            var farFuture = DateTimeOffset.UtcNow.ToUnixTimeSeconds() + 86400; // 24 hours
            var token = CreateValidToken(farFuture);
            var result = JwtValidator.ValidateSupabaseJwt(token, TestSecret);
            Assert.AreEqual(TestUuid, result);
        }
    }
}
