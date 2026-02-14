using System;

namespace EncryptionApp
{
    /// <summary>
    /// Класс для представления пользователя
    /// </summary>
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public byte[] EncryptionKey { get; set; } = Array.Empty<byte>();
        public byte[] EncryptionIV { get; set; } = Array.Empty<byte>();

        public User()
        {
        }

        public User(string username, string password)
        {
            Username = username;
            CreatedAt = DateTime.Now;
            // Генерируем уникальные ключи шифрования для каждого пользователя
            (EncryptionKey, EncryptionIV) = AESEncryption.GenerateKeyAndIV();
            // Хешируем пароль (в реальном приложении используйте более безопасные методы)
            PasswordHash = HashPassword(password);
        }

        private string HashPassword(string password)
        {
            // Простое хеширование (в продакшене используйте bcrypt, Argon2 и т.д.)
            using (var sha256 = System.Security.Cryptography.SHA256.Create())
            {
                byte[] hashBytes = sha256.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password + Username));
                return Convert.ToBase64String(hashBytes);
            }
        }

        public bool VerifyPassword(string password)
        {
            string hash = HashPassword(password);
            return hash == PasswordHash;
        }
    }
}

