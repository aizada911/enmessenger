using System.Text;
using System.Text.Json;

namespace EncryptionApp
{
    /// <summary>
    /// Класс для работы с зашифрованными данными в текстовых файлах
    /// </summary>
    public class FileManager
    {
        private byte[] _encryptionKey;
        private byte[] _encryptionIV;

        public FileManager(byte[] key, byte[] iv)
        {
            _encryptionKey = key;
            _encryptionIV = iv;
        }

        /// <summary>
        /// Сохраняет зашифрованные данные в текстовый файл
        /// </summary>
        public void SaveEncryptedToFile(string filePath, Dictionary<string, string> data)
        {
            // Конвертируем данные в JSON
            string jsonData = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            
            // Шифруем JSON
            string encryptedData = AESEncryption.EncryptString(jsonData, _encryptionKey, _encryptionIV);
            
            // Сохраняем в файл
            File.WriteAllText(filePath, encryptedData);
        }

        /// <summary>
        /// Загружает и расшифровывает данные из текстового файла
        /// </summary>
        public Dictionary<string, string>? LoadDecryptedFromFile(string filePath)
        {
            if (!File.Exists(filePath))
                return null;

            string encryptedData = File.ReadAllText(filePath);
            string decryptedJson = AESEncryption.DecryptString(encryptedData, _encryptionKey, _encryptionIV);
            
            return JsonSerializer.Deserialize<Dictionary<string, string>>(decryptedJson);
        }

        /// <summary>
        /// Сохраняет зашифрованный текст в файл
        /// </summary>
        public void SaveEncryptedText(string filePath, string plainText)
        {
            string encryptedData = AESEncryption.EncryptString(plainText, _encryptionKey, _encryptionIV);
            File.WriteAllText(filePath, encryptedData);
        }

        /// <summary>
        /// Загружает и расшифровывает текст из файла
        /// </summary>
        public string? LoadDecryptedText(string filePath)
        {
            if (!File.Exists(filePath))
                return null;

            string encryptedData = File.ReadAllText(filePath);
            return AESEncryption.DecryptString(encryptedData, _encryptionKey, _encryptionIV);
        }
    }
}

