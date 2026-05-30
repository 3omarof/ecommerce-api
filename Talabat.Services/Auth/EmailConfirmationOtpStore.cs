using System.Collections.Concurrent;

namespace Talabat.Services.Auth
{
    internal static class EmailConfirmationOtpStore
    {
        private static readonly ConcurrentDictionary<string, (string Otp, DateTime ExpiresOnUtc)> Store = new(StringComparer.OrdinalIgnoreCase);
        private static readonly TimeSpan OtpLifetime = TimeSpan.FromMinutes(15);

        public static string CreateOrUpdate(string email)
        {
            var otp = Random.Shared.Next(100000, 999999).ToString();
            Store[email] = (otp, DateTime.UtcNow.Add(OtpLifetime));
            return otp;
        }

        public static bool Verify(string email, string otp)
        {
            if (!Store.TryGetValue(email, out var item))
                return false;

            if (DateTime.UtcNow > item.ExpiresOnUtc)
            {
                Store.TryRemove(email, out _);
                return false;
            }

            if (!string.Equals(item.Otp, otp, StringComparison.Ordinal))
                return false;

            Store.TryRemove(email, out _);
            return true;
        }
    }
}