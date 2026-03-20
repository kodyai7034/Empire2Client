using System;
using System.Security.Cryptography;
using System.Text;

namespace Empire2.Shared.Utility
{
    /// <summary>
    /// Pure C# JWT validation for Supabase tokens.
    /// Supports both HS256 (legacy symmetric) and ES256 (current asymmetric) algorithms.
    /// No Unity dependency. No third-party libraries. Fully testable.
    ///
    /// Usage:
    ///   string uuid = JwtValidator.ValidateSupabaseJwt(token, jwtSecret);
    ///   if (uuid == null) → invalid/expired token
    ///   else → uuid is the authenticated account ID
    ///
    /// For ES256: jwtSecret should be the base64url-encoded x and y coordinates
    ///   separated by a period: "base64url(x).base64url(y)"
    ///   Or call ValidateSupabaseJwtES256 directly with x and y.
    /// </summary>
    public static class JwtValidator
    {
        /// <summary>
        /// Validate a Supabase JWT token. Auto-detects HS256 vs ES256 from the token header.
        /// For HS256: jwtSecret is the HMAC secret.
        /// For ES256: jwtSecret is "base64url(x).base64url(y)" EC public key coordinates.
        /// Returns the account UUID (sub claim) if valid, null if invalid/expired/tampered.
        /// </summary>
        public static string ValidateSupabaseJwt(string token, string jwtSecret)
        {
            if (string.IsNullOrEmpty(token))
                return null;

            var parts = token.Split('.');
            if (parts.Length != 3)
                return null;

            // Detect algorithm from header
            string headerJson;
            try
            {
                headerJson = Encoding.UTF8.GetString(Base64UrlDecode(parts[0]));
            }
            catch
            {
                return null;
            }

            var alg = ParseJsonField(headerJson, "alg");

            if (alg == "ES256")
                return ValidateES256(parts, jwtSecret);
            else if (alg == "HS256")
                return ValidateHS256(parts, jwtSecret);
            else
                return null; // Unsupported algorithm
        }

        /// <summary>
        /// Validate an ES256 JWT using EC public key coordinates.
        /// ecPublicKeyXY should be "base64url(x).base64url(y)" format.
        /// </summary>
        private static string ValidateES256(string[] parts, string ecPublicKeyXY)
        {
            if (string.IsNullOrEmpty(ecPublicKeyXY))
                return null;

            // Parse x.y coordinates
            var xy = ecPublicKeyXY.Split('.');
            if (xy.Length != 2)
                return null;

            byte[] xBytes, yBytes;
            try
            {
                xBytes = Base64UrlDecode(xy[0]);
                yBytes = Base64UrlDecode(xy[1]);
            }
            catch
            {
                return null;
            }

            // Verify ECDSA P-256 SHA-256 signature
            var signatureInput = Encoding.UTF8.GetBytes(parts[0] + "." + parts[1]);
            byte[] signatureBytes;
            try
            {
                signatureBytes = Base64UrlDecode(parts[2]);
            }
            catch
            {
                return null;
            }

            try
            {
                // Use BouncyCastle for ECDSA P-256 verification
                // (Unity's System.Security.Cryptography.ECDsa is not implemented on Mono or IL2CPP)
                var ecParams = Mirror.BouncyCastle.Asn1.Nist.NistNamedCurves.GetByName("P-256");
                var domainParams = new Mirror.BouncyCastle.Crypto.Parameters.ECDomainParameters(
                    ecParams.Curve, ecParams.G, ecParams.N, ecParams.H);

                var point = ecParams.Curve.CreatePoint(
                    new Mirror.BouncyCastle.Math.BigInteger(1, xBytes),
                    new Mirror.BouncyCastle.Math.BigInteger(1, yBytes));

                var pubKeyParams = new Mirror.BouncyCastle.Crypto.Parameters.ECPublicKeyParameters(
                    point, domainParams);

                var signer = new Mirror.BouncyCastle.Crypto.Signers.ECDsaSigner();
                signer.Init(false, pubKeyParams);

                // Parse R and S from IEEE P1363 format (32 bytes each)
                int halfLen = signatureBytes.Length / 2;
                var r = new Mirror.BouncyCastle.Math.BigInteger(1, signatureBytes, 0, halfLen);
                var s = new Mirror.BouncyCastle.Math.BigInteger(1, signatureBytes, halfLen, halfLen);

                // Hash the signature input with SHA-256
                var digest = new Mirror.BouncyCastle.Crypto.Digests.Sha256Digest();
                digest.BlockUpdate(signatureInput, 0, signatureInput.Length);
                var hash = new byte[digest.GetDigestSize()];
                digest.DoFinal(hash, 0);

                bool verified = signer.VerifySignature(hash, r, s);
                UnityEngine.Debug.Log($"[JWT] ES256 verify result: {verified}");

                if (!verified)
                    return null;
            }
            catch (System.Exception ex)
            {
                UnityEngine.Debug.LogError($"[JWT] ES256 verification error: {ex.Message}");
                return null;
            }

            return ExtractAndValidateClaims(parts[1]);
        }

        /// <summary>
        /// Validate an HS256 JWT using HMAC-SHA256 symmetric secret.
        /// </summary>
        private static string ValidateHS256(string[] parts, string jwtSecret)
        {
            if (string.IsNullOrEmpty(jwtSecret))
                return null;

            var signatureInput = parts[0] + "." + parts[1];
            byte[] secretBytes;
            try
            {
                secretBytes = Convert.FromBase64String(jwtSecret);
            }
            catch
            {
                secretBytes = Encoding.UTF8.GetBytes(jwtSecret);
            }

            using var hmac = new HMACSHA256(secretBytes);
            var computed = Base64UrlEncode(hmac.ComputeHash(Encoding.UTF8.GetBytes(signatureInput)));

            if (!ConstantTimeEquals(computed, parts[2]))
                return null;

            return ExtractAndValidateClaims(parts[1]);
        }

        /// <summary>
        /// Extract and validate claims (exp, sub) from the payload.
        /// Shared by both HS256 and ES256 paths.
        /// </summary>
        private static string ExtractAndValidateClaims(string payloadBase64)
        {
            string payloadJson;
            try
            {
                payloadJson = Encoding.UTF8.GetString(Base64UrlDecode(payloadBase64));
            }
            catch
            {
                return null;
            }

            // Check expiration — reject tokens without exp claim
            var exp = ParseJsonField(payloadJson, "exp");
            if (exp == null || !long.TryParse(exp, out var expTime))
                return null;

            var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            if (now >= expTime)
                return null;

            // Extract account UUID (sub claim)
            var sub = ParseJsonField(payloadJson, "sub");
            if (string.IsNullOrEmpty(sub))
                return null;

            return sub;
        }

        /// <summary>
        /// Create a signed HS256 JWT for testing purposes. NOT for production use.
        /// </summary>
        public static string CreateTestToken(string sub, long exp, string secret)
        {
            var header = Base64UrlEncode(Encoding.UTF8.GetBytes("{\"alg\":\"HS256\",\"typ\":\"JWT\"}"));
            var payload = Base64UrlEncode(Encoding.UTF8.GetBytes(
                $"{{\"sub\":\"{sub}\",\"exp\":{exp}}}"));

            var signatureInput = header + "." + payload;

            byte[] secretBytes;
            try { secretBytes = Convert.FromBase64String(secret); }
            catch { secretBytes = Encoding.UTF8.GetBytes(secret); }

            using var hmac = new HMACSHA256(secretBytes);
            var signature = Base64UrlEncode(hmac.ComputeHash(Encoding.UTF8.GetBytes(signatureInput)));

            return header + "." + payload + "." + signature;
        }

        // ── Helpers ─────────────────────────────────────────────

        public static byte[] Base64UrlDecode(string input)
        {
            var padded = input.Replace('-', '+').Replace('_', '/');
            switch (padded.Length % 4)
            {
                case 2: padded += "=="; break;
                case 3: padded += "="; break;
            }
            return Convert.FromBase64String(padded);
        }

        public static string Base64UrlEncode(byte[] input)
        {
            return Convert.ToBase64String(input)
                .Replace('+', '-')
                .Replace('/', '_')
                .TrimEnd('=');
        }

        /// <summary>
        /// Simple JSON field parser. Finds "fieldName":"value" or "fieldName":number.
        /// </summary>
        public static string ParseJsonField(string json, string fieldName)
        {
            var key = $"\"{fieldName}\"";
            int keyIndex = json.IndexOf(key, StringComparison.Ordinal);
            if (keyIndex < 0) return null;

            int colonIndex = json.IndexOf(':', keyIndex + key.Length);
            if (colonIndex < 0) return null;

            int valueStart = colonIndex + 1;
            while (valueStart < json.Length && json[valueStart] == ' ')
                valueStart++;

            if (valueStart >= json.Length) return null;

            if (json[valueStart] == '"')
            {
                int valueEnd = json.IndexOf('"', valueStart + 1);
                if (valueEnd < 0) return null;
                return json.Substring(valueStart + 1, valueEnd - valueStart - 1);
            }
            else
            {
                int valueEnd = valueStart;
                while (valueEnd < json.Length && json[valueEnd] != ',' && json[valueEnd] != '}' && json[valueEnd] != ' ')
                    valueEnd++;
                return json.Substring(valueStart, valueEnd - valueStart);
            }
        }

        /// <summary>
        /// Build a DER-encoded SubjectPublicKeyInfo for an EC P-256 public key.
        /// This format is accepted by ECDsa.ImportSubjectPublicKeyInfo() on all .NET runtimes.
        /// </summary>
        private static byte[] BuildECPublicKeyDer(byte[] x, byte[] y)
        {
            // SubjectPublicKeyInfo for EC P-256:
            // SEQUENCE {
            //   SEQUENCE {
            //     OID 1.2.840.10045.2.1 (ecPublicKey)
            //     OID 1.2.840.10045.3.1.7 (prime256v1 / P-256)
            //   }
            //   BIT STRING (0x04 || x || y)  -- uncompressed point
            // }
            var ecPublicKeyOid = new byte[] { 0x06, 0x07, 0x2A, 0x86, 0x48, 0xCE, 0x3D, 0x02, 0x01 };
            var prime256v1Oid = new byte[] { 0x06, 0x08, 0x2A, 0x86, 0x48, 0xCE, 0x3D, 0x03, 0x01, 0x07 };

            // Inner SEQUENCE (algorithm identifier)
            var algIdContent = new byte[ecPublicKeyOid.Length + prime256v1Oid.Length];
            Array.Copy(ecPublicKeyOid, 0, algIdContent, 0, ecPublicKeyOid.Length);
            Array.Copy(prime256v1Oid, 0, algIdContent, ecPublicKeyOid.Length, prime256v1Oid.Length);
            var algId = WrapDerSequence(algIdContent);

            // BIT STRING: 0x00 (no unused bits) + 0x04 (uncompressed) + x + y
            var pointData = new byte[1 + 1 + x.Length + y.Length]; // unused bits byte + 0x04 + x + y
            pointData[0] = 0x00; // unused bits
            pointData[1] = 0x04; // uncompressed point
            Array.Copy(x, 0, pointData, 2, x.Length);
            Array.Copy(y, 0, pointData, 2 + x.Length, y.Length);

            var bitString = new byte[2 + pointData.Length];
            bitString[0] = 0x03; // BIT STRING tag
            bitString[1] = (byte)pointData.Length;
            Array.Copy(pointData, 0, bitString, 2, pointData.Length);

            // Outer SEQUENCE
            var outerContent = new byte[algId.Length + bitString.Length];
            Array.Copy(algId, 0, outerContent, 0, algId.Length);
            Array.Copy(bitString, 0, outerContent, algId.Length, bitString.Length);

            return WrapDerSequence(outerContent);
        }

        private static byte[] WrapDerSequence(byte[] content)
        {
            var result = new byte[2 + content.Length];
            result[0] = 0x30; // SEQUENCE tag
            result[1] = (byte)content.Length;
            Array.Copy(content, 0, result, 2, content.Length);
            return result;
        }

        /// <summary>
        /// Convert IEEE P1363 signature (raw R+S) to DER format for .NET ECDsa.VerifyData.
        /// P1363: [R (32 bytes)][S (32 bytes)] = 64 bytes
        /// DER: SEQUENCE { INTEGER R, INTEGER S }
        /// </summary>
        private static byte[] ConvertP1363ToDer(byte[] p1363)
        {
            int halfLen = p1363.Length / 2;
            var r = TrimLeadingZeros(p1363, 0, halfLen);
            var s = TrimLeadingZeros(p1363, halfLen, halfLen);

            // Add leading zero if high bit set (DER integer is signed)
            bool rPad = r[0] >= 0x80;
            bool sPad = s[0] >= 0x80;

            int rLen = r.Length + (rPad ? 1 : 0);
            int sLen = s.Length + (sPad ? 1 : 0);
            int totalLen = 2 + rLen + 2 + sLen;

            var der = new byte[2 + totalLen];
            int pos = 0;
            der[pos++] = 0x30; // SEQUENCE
            der[pos++] = (byte)totalLen;
            der[pos++] = 0x02; // INTEGER
            der[pos++] = (byte)rLen;
            if (rPad) der[pos++] = 0x00;
            Array.Copy(r, 0, der, pos, r.Length); pos += r.Length;
            der[pos++] = 0x02; // INTEGER
            der[pos++] = (byte)sLen;
            if (sPad) der[pos++] = 0x00;
            Array.Copy(s, 0, der, pos, s.Length);

            return der;
        }

        private static byte[] TrimLeadingZeros(byte[] data, int offset, int length)
        {
            int start = offset;
            int end = offset + length;
            while (start < end - 1 && data[start] == 0) start++;
            var result = new byte[end - start];
            Array.Copy(data, start, result, 0, result.Length);
            return result;
        }

        private static bool ConstantTimeEquals(string a, string b)
        {
            int diff = a.Length ^ b.Length;
            int len = System.Math.Min(a.Length, b.Length);
            for (int i = 0; i < len; i++)
                diff |= a[i] ^ b[i];
            return diff == 0;
        }
    }
}
