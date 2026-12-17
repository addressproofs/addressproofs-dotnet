// Hand-written (kept on regeneration via .openapi-generator-ignore).
using System;
using System.Security.Cryptography;
using System.Text;

namespace AddressProofs.Client
{
    /// <summary>
    /// Checks the AddressProofs-Signature header of a webhook request:
    /// t=&lt;unix seconds&gt;,v1=&lt;hex HMAC-SHA256 of "&lt;t&gt;.&lt;raw body&gt;" keyed with your webhook secret&gt;.
    /// </summary>
    public static class Webhooks
    {
        /// <summary>True when the header is a valid, recent signature of the raw body (as received).</summary>
        public static bool Verify(string rawBody, string? header, string secret, long toleranceSeconds = 300, long? nowSeconds = null)
        {
            string? tRaw = null, v1 = null;
            foreach (var part in (header ?? "").Split(','))
            {
                var i = part.IndexOf('=');
                if (i <= 0) continue;
                var k = part.Substring(0, i).Trim();
                var v = part.Substring(i + 1).Trim();
                if (k == "t") tRaw = v;
                if (k == "v1") v1 = v;
            }
            if (tRaw == null || v1 == null || v1.Length != 64 || !long.TryParse(tRaw, out var t)) return false;
            var now = nowSeconds ?? DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            if (Math.Abs(now - t) > toleranceSeconds) return false;
            using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret));
            var digest = hmac.ComputeHash(Encoding.UTF8.GetBytes(t + "." + rawBody));
            var expected = Convert.ToHexString(digest).ToLowerInvariant();
            return CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(expected), Encoding.UTF8.GetBytes(v1));
        }
    }
}
