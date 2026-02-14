using Npgsql;
using System.Text;

namespace EncryptionApp
{
    /// <summary>
    /// Класс для работы с зашифрованными данными в базе данных PostgreSQL
    /// </summary>
    public class DatabaseManager
    {
        private string _connectionString;
        private byte[] _encryptionKey;
        private byte[] _encryptionIV;

        /// <summary>
        /// Создает экземпляр DatabaseManager для работы с PostgreSQL
        /// </summary>
        /// <param name="connectionString">Строка подключения к PostgreSQL (например: "Host=localhost;Port=5432;Database=encryptiondb;Username=postgres;Password=password")</param>
        /// <param name="key">Ключ шифрования AES</param>
        /// <param name="iv">Вектор инициализации AES</param>
        public DatabaseManager(string connectionString, byte[] key, byte[] iv)
        {
            _connectionString = connectionString;
            _encryptionKey = key;
            _encryptionIV = iv;
            InitializeDatabase();
        }

        /// <summary>
        /// Инициализирует базу данных и создает таблицу, если её нет
        /// </summary>
        private void InitializeDatabase()
        {
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();
                string createTableQuery = @"
                    CREATE TABLE IF NOT EXISTS EncryptedData (
                        Id SERIAL PRIMARY KEY,
                        KeyName VARCHAR(255) NOT NULL,
                        EncryptedValue TEXT NOT NULL,
                        CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP
                    )";
                using (var command = new NpgsqlCommand(createTableQuery, connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// Сохраняет зашифрованные данные в базу данных
        /// </summary>
        public void SaveEncryptedData(string keyName, string plainText)
        {
            string encryptedValue = AESEncryption.EncryptString(plainText, _encryptionKey, _encryptionIV);

            using (var connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();
                string insertQuery = @"
                    INSERT INTO EncryptedData (KeyName, EncryptedValue)
                    VALUES (@keyName, @encryptedValue)";
                using (var command = new NpgsqlCommand(insertQuery, connection))
                {
                    command.Parameters.AddWithValue("@keyName", keyName);
                    command.Parameters.AddWithValue("@encryptedValue", encryptedValue);
                    command.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// Получает и расшифровывает данные из базы данных
        /// </summary>
        public string? GetDecryptedData(string keyName)
        {
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();
                string selectQuery = @"
                    SELECT EncryptedValue FROM EncryptedData 
                    WHERE KeyName = @keyName 
                    ORDER BY CreatedAt DESC 
                    LIMIT 1";
                using (var command = new NpgsqlCommand(selectQuery, connection))
                {
                    command.Parameters.AddWithValue("@keyName", keyName);
                    object? result = command.ExecuteScalar();
                    if (result != null)
                    {
                        string encryptedValue = result.ToString() ?? string.Empty;
                        return AESEncryption.DecryptString(encryptedValue, _encryptionKey, _encryptionIV);
                    }
                }
            }
            return null;
        }

        /// <summary>
        /// Получает все записи из базы данных
        /// </summary>
        public List<(int Id, string KeyName, string EncryptedValue, DateTime CreatedAt)> GetAllRecords()
        {
            var records = new List<(int, string, string, DateTime)>();
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();
                string selectQuery = "SELECT Id, KeyName, EncryptedValue, CreatedAt FROM EncryptedData";
                using (var command = new NpgsqlCommand(selectQuery, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        records.Add((
                            reader.GetInt32(0),
                            reader.GetString(1),
                            reader.GetString(2),
                            reader.GetDateTime(3)
                        ));
                    }
                }
            }
            return records;
        }

        /// <summary>
        /// Удаляет запись по ключу
        /// </summary>
        public void DeleteData(string keyName)
        {
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();
                string deleteQuery = "DELETE FROM EncryptedData WHERE KeyName = @keyName";
                using (var command = new NpgsqlCommand(deleteQuery, connection))
                {
                    command.Parameters.AddWithValue("@keyName", keyName);
                    command.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// Проверяет подключение к базе данных
        /// </summary>
        public bool TestConnection()
        {
            try
            {
                using (var connection = new NpgsqlConnection(_connectionString))
                {
                    connection.Open();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}

