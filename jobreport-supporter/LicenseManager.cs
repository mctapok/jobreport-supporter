using System;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Win32;

namespace LoopImpedanceGenerator
{
    public static class LicenseManager
    {
        private const string RegistryPath = @"SOFTWARE\YourCompany\LoopImpedanceGenerator";
        private const string KeyName = "LicenseKey";
        private const string ExpiryName = "ExpiryDate";
        private const string LastRunName = "LastRunDate";

        // Ваш секретный ключ (обязательно измените)
        private const string SecretKey = "kL8#vP2$mQ9&xR4@wN6!tY3^zC7*eF5!";

        /// <summary>Генерирует лицензионный ключ на заданное количество дней (для вашего использования)</summary>
        public static string GenerateLicenseKey(int daysValid, string userId = "")
        {
            DateTime expiryDate = DateTime.UtcNow.AddDays(daysValid);
            string expiryStr = expiryDate.ToString("yyyyMMdd");
            string data = $"{userId}|{expiryStr}|{SecretKey}";
            string hash = ComputeSha256(data).Substring(0, 16);
            return $"{expiryStr}-{hash.ToUpper()}";
        }

        /// <summary>Активирует лицензию по ключу</summary>
        public static bool ActivateLicense(string key)
        {
            if (string.IsNullOrWhiteSpace(key)) return false;

            var parts = key.Split('-');
            if (parts.Length != 2) return false;

            string expiryStr = parts[0];
            string providedHash = parts[1];

            if (!DateTime.TryParseExact(expiryStr, "yyyyMMdd", null, System.Globalization.DateTimeStyles.None, out DateTime expiryDate))
                return false;

            string data = $"|{expiryStr}|{SecretKey}";
            string correctHash = ComputeSha256(data).Substring(0, 16).ToUpper();

            if (providedHash != correctHash) return false;
            if (expiryDate < DateTime.UtcNow) return false;

            SaveLicenseData(expiryDate);
            return true;
        }

        /// <summary>Проверяет наличие активной лицензии</summary>
        public static bool IsLicenseValid()
        {
            if (!IsLicenseStored()) return false;

            var expiryDate = GetStoredExpiryDate();
            if (!expiryDate.HasValue) return false;

            DateTime currentDate = DateTime.UtcNow;
            DateTime lastRun = GetLastRunDate();

            if (lastRun > currentDate) return false; // перевод часов назад
            if (currentDate > expiryDate.Value) return false;

            SaveLastRunDate(currentDate);
            return true;
        }

        /// <summary>Удаляет лицензию</summary>
        public static void DeactivateLicense()
        {
            using (RegistryKey key = Registry.CurrentUser.CreateSubKey(RegistryPath))
            {
                key?.DeleteValue(KeyName, false);
                key?.DeleteValue(ExpiryName, false);
                key?.DeleteValue(LastRunName, false);
            }
        }

        /// <summary>Возвращает оставшиеся дни действия лицензии</summary>
        public static int? GetRemainingDays()
        {
            var expiry = GetStoredExpiryDate();
            if (!expiry.HasValue) return null;
            int days = (int)(expiry.Value.Date - DateTime.UtcNow.Date).TotalDays;
            return days >= 0 ? days : 0;
        }

        private static bool IsLicenseStored()
        {
            using (RegistryKey key = Registry.CurrentUser.OpenSubKey(RegistryPath))
                return key?.GetValue(ExpiryName) != null;
        }

        private static DateTime? GetStoredExpiryDate()
        {
            using (RegistryKey key = Registry.CurrentUser.OpenSubKey(RegistryPath))
            {
                string expiryStr = key?.GetValue(ExpiryName) as string;
                if (DateTime.TryParse(expiryStr, out DateTime result)) return result;
                return null;
            }
        }

        private static void SaveLicenseData(DateTime expiryDate)
        {
            using (RegistryKey key = Registry.CurrentUser.CreateSubKey(RegistryPath))
            {
                key.SetValue(ExpiryName, expiryDate.ToString("yyyy-MM-dd"));
                key.SetValue(KeyName, "Activated");
            }
        }

        private static DateTime GetLastRunDate()
        {
            using (RegistryKey key = Registry.CurrentUser.OpenSubKey(RegistryPath))
            {
                string lastRunStr = key?.GetValue(LastRunName) as string;
                if (DateTime.TryParse(lastRunStr, out DateTime result)) return result;
                return DateTime.UtcNow.AddDays(-1);
            }
        }

        private static void SaveLastRunDate(DateTime date)
        {
            using (RegistryKey key = Registry.CurrentUser.CreateSubKey(RegistryPath))
                key.SetValue(LastRunName, date.ToString("yyyy-MM-dd HH:mm:ss"));
        }

        private static string ComputeSha256(string rawData)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(rawData));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes) builder.Append(b.ToString("x2"));
                return builder.ToString();
            }
        }
    }
}
