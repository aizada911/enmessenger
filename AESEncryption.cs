using System.Security.Cryptography;
using System.Text;

namespace EncryptionApp
{
    /// <summary>
    /// Класс для шифрования и расшифровки данных с использованием AES
    /// </summary>
    public class AESEncryption
    {
        private const int KeySize = 256;
        private const int BlockSize = 128;
        private const int Iterations = 10000;

        /// <summary>
        /// Генерирует случайный ключ и IV
        /// </summary>
        public static (byte[] key, byte[] iv) GenerateKeyAndIV()
        {
            using (var aes = Aes.Create())
            {
                aes.KeySize = KeySize;
                aes.BlockSize = BlockSize;
                aes.GenerateKey();
                aes.GenerateIV();
                return (aes.Key, aes.IV);
            }
        }

        /// <summary>
        /// Генерирует ключ из пароля с использованием PBKDF2
        /// </summary>
        public static (byte[] key, byte[] salt) DeriveKeyFromPassword(string password)
        {
            byte[] salt = new byte[16];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256))
            {
                byte[] key = pbkdf2.GetBytes(32); // 256 bits
                return (key, salt);
            }
        }

        /// <summary>
        /// Шифрует данные с использованием AES
        /// </summary>
        public static byte[] Encrypt(byte[] data, byte[] key, byte[] iv)
        {
            using (var aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = iv;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;

                using (var encryptor = aes.CreateEncryptor())
                using (var ms = new MemoryStream())
                using (var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
                {
                    cs.Write(data, 0, data.Length);
                    cs.FlushFinalBlock();
                    return ms.ToArray();
                }
            }
        }

        /// <summary>
        /// Расшифровывает данные с использованием AES
        /// </summary>
        public static byte[] Decrypt(byte[] encryptedData, byte[] key, byte[] iv)
        {
            using (var aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = iv;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;

                using (var decryptor = aes.CreateDecryptor())
                using (var ms = new MemoryStream(encryptedData))
                using (var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read))
                {
                    using (var result = new MemoryStream())
                    {
                        cs.CopyTo(result);
                        return result.ToArray();
                    }
                }
            }
        }

        /// <summary>
        /// Шифрует строку и возвращает Base64 строку
        /// </summary>
        public static string EncryptString(string plainText, byte[] key, byte[] iv)
        {
            byte[] data = Encoding.UTF8.GetBytes(plainText);
            byte[] encrypted = Encrypt(data, key, iv);
            return Convert.ToBase64String(encrypted);
        }

        /// <summary>
        /// Расшифровывает Base64 строку
        /// </summary>
        public static string DecryptString(string cipherText, byte[] key, byte[] iv)
        {
            byte[] encryptedData = Convert.FromBase64String(cipherText);
            byte[] decrypted = Decrypt(encryptedData, key, iv);
            return Encoding.UTF8.GetString(decrypted);
        }
    }
}

