using System;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Win32;

namespace LoopImpedanceGenerator
{
    public static class LicenseManager
    {
        private const string RegistryPath = @"SOFTWARE\YourCompany\LoopImpedanceGenerator";
        private const string ExpiryName = "ExpiryDate";
        private const string LastRunName = "LastRunDate";
        private const string SecretKey = "kL8#vP2$mQ9&xR4@wN6!tY3^zC7*eF5!";

        public static bool ActivateLicense(string key)
        {
            if (string.IsNullOrWhiteSpace(key))
            {
                System.Windows.Forms.MessageBox.Show("Ключ не может быть пустым!");
                return false;
            }

            var parts = key.Split('-');
            if (parts.Length != 2)
            {
                System.Windows.Forms.MessageBox.Show("Неверный формат ключа! Ключ должен содержать один дефис.");
                return false;
            }

            string expiryStr = parts[0];
            string providedHash = parts[1].Trim().ToUpper();

            if (!DateTime.TryParseExact(expiryStr, "yyyyMMdd", null,
                System.Globalization.DateTimeStyles.None, out DateTime expiryDate))
            {
                System.Windows.Forms.MessageBox.Show($"Неверная дата в ключе: {expiryStr}");
                return false;
            }

            // Вычисляем правильный хеш
            string data = $"|{expiryStr}|{SecretKey}";

            // ДИАГНОСТИКА
            string correctHash = ComputeSha256(data);
            string correctHashFirst16 = correctHash.Substring(0, 16).ToUpper();


            if (providedHash != correctHashFirst16)
            {
                System.Windows.Forms.MessageBox.Show("ОШИБКА: Хеши не совпадают!\nПроверьте секретный ключ в обоих программах.");
                return false;
            }

            if (expiryDate < DateTime.UtcNow)
            {
                System.Windows.Forms.MessageBox.Show($"Срок действия ключа истек!\nДата окончания: {expiryDate:yyyy-MM-dd}\nТекущая дата: {DateTime.UtcNow:yyyy-MM-dd}");
                return false;
            }

            SaveLicenseData(expiryDate);
            System.Windows.Forms.MessageBox.Show($"Лицензия успешно активирована!\nДействительна до: {expiryDate:yyyy-MM-dd}");
            return true;
        }

        public static bool IsLicenseValid()
        {
            if (!IsLicenseStored()) return false;

            var expiryDate = GetStoredExpiryDate();
            if (!expiryDate.HasValue) return false;

            DateTime currentDate = DateTime.UtcNow;
            DateTime lastRun = GetLastRunDate();

            if (lastRun > currentDate) return false;
            if (currentDate > expiryDate.Value) return false;

            SaveLastRunDate(currentDate);
            return true;
        }

        public static int? GetRemainingDays()
        {
            var expiry = GetStoredExpiryDate();
            if (!expiry.HasValue) return null;
            int days = (int)(expiry.Value.Date - DateTime.UtcNow.Date).TotalDays;
            return days >= 0 ? days : 0;
        }

        public static void DeactivateLicense()
        {
            using (RegistryKey key = Registry.CurrentUser.CreateSubKey(RegistryPath))
            {
                key?.DeleteValue(ExpiryName, false);
                key?.DeleteValue(LastRunName, false);
            }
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
                foreach (byte b in bytes) builder.Append(b.ToString("x2")); // строчные буквы
                return builder.ToString(); // возвращаем строчные, потом переведем в верхний регистр где нужно
            }
        }
    }
}