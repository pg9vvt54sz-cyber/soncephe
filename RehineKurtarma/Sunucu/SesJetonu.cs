using System;
using System.Security.Cryptography;
using System.Text;

namespace Rehine.Sunucu
{
    /// <summary>Kendi sunucundaki LiveKit için kısa ömürlü oda jetonu. Gizli anahtar yalnız burada, ortam değişkeninde durur; telefona gitmez.</summary>
    static class SesJetonu
    {
        static readonly string anahtar = Environment.GetEnvironmentVariable("LIVEKIT_KEY") ?? "", gizli = Environment.GetEnvironmentVariable("LIVEKIT_SECRET") ?? "";
        public static readonly string Url = Environment.GetEnvironmentVariable("REHINE_LIVEKIT_URL") ?? Environment.GetEnvironmentVariable("LIVEKIT_URL") ?? "";
        public static bool Acik => anahtar.Length > 0 && gizli.Length > 0 && Url.Length > 0;
        static string B64(byte[] b) => Convert.ToBase64String(b).TrimEnd('=').Replace('+', '-').Replace('/', '_');
        static string M(string s) { var b = new StringBuilder("\""); foreach (char c in s) if (c == '"' || c == '\\') b.Append('\\').Append(c); else if (c >= ' ') b.Append(c); return b.Append('"').ToString(); }
        /// <summary>Yalnız bu odaya, yalnız mikrofon yayınına izin verir; bağlanmak için 120 saniye geçerlidir.</summary>
        public static string Uret(string kimlik, string ad, string oda)
        {
            long t = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            string g = B64(Encoding.UTF8.GetBytes("{\"alg\":\"HS256\",\"typ\":\"JWT\"}")) + "." + B64(Encoding.UTF8.GetBytes("{\"iss\":" + M(anahtar) + ",\"nbf\":" + (t - 5) + ",\"exp\":" + (t + 120) + ",\"sub\":" + M(kimlik) + ",\"name\":" + M(ad) + ",\"jti\":\"" + Guid.NewGuid() + "\",\"video\":{\"roomJoin\":true,\"room\":" + M(oda) + ",\"canPublish\":true,\"canSubscribe\":true,\"canPublishSources\":[\"microphone\"],\"canPublishData\":false,\"canUpdateOwnMetadata\":false}}"));
            using (var h = new HMACSHA256(Encoding.UTF8.GetBytes(gizli))) return g + "." + B64(h.ComputeHash(Encoding.UTF8.GetBytes(g)));
        }
    }
}
