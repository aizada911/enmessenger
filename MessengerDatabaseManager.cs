using Npgsql;
using System.Text;
using System.Text.Json;

namespace EncryptionApp
{
    /// <summary>
    /// Класс для работы с базой данных мессенджера
    /// </summary>
    public class MessengerDatabaseManager
    {
        private string _connectionString;
        private byte[] _masterKey;
        private byte[] _masterIV;

        public MessengerDatabaseManager(string connectionString, byte[] masterKey, byte[] masterIV)
        {
            _connectionString = connectionString;
            _masterKey = masterKey;
            _masterIV = masterIV;
            InitializeDatabase();
        }

        /// <summary>
        /// Инициализирует базу данных и создает необходимые таблицы
        /// </summary>
        private void InitializeDatabase()
        {
            try
            {
                using (var connection = new NpgsqlConnection(_connectionString))
                {
                    connection.Open();

                    // Таблица пользователей
                    string createUsersTable = @"
                        CREATE TABLE IF NOT EXISTS Users (
                            Id SERIAL PRIMARY KEY,
                            Username VARCHAR(100) UNIQUE NOT NULL,
                            PasswordHash TEXT NOT NULL,
                            EncryptionKey TEXT NOT NULL,
                            EncryptionIV TEXT NOT NULL,
                            CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP
                        )";

                    // Таблица сообщений
                    string createMessagesTable = @"
                        CREATE TABLE IF NOT EXISTS Messages (
                            Id SERIAL PRIMARY KEY,
                            SenderUsername VARCHAR(100) NOT NULL,
                            RecipientUsername VARCHAR(100) NOT NULL,
                            EncryptedContent TEXT NOT NULL,
                            Timestamp TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
                            IsRead BOOLEAN DEFAULT FALSE,
                            FOREIGN KEY (SenderUsername) REFERENCES Users(Username),
                            FOREIGN KEY (RecipientUsername) REFERENCES Users(Username)
                        )";

                    using (var command = new NpgsqlCommand(createUsersTable, connection))
                    {
                        command.ExecuteNonQuery();
                    }

                    using (var command = new NpgsqlCommand(createMessagesTable, connection))
                    {
                        command.ExecuteNonQuery();
                    }

                    // Создаем индексы для быстрого поиска
                    string createIndexes = @"
                        CREATE INDEX IF NOT EXISTS idx_messages_recipient ON Messages(RecipientUsername, Timestamp DESC);
                        CREATE INDEX IF NOT EXISTS idx_messages_sender ON Messages(SenderUsername, Timestamp DESC);
                    ";

                    using (var command = new NpgsqlCommand(createIndexes, connection))
                    {
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (NpgsqlException ex)
            {
                Console.WriteLine($"Ошибка PostgreSQL при инициализации: {ex.Message}");
                Console.WriteLine($"Код ошибки: {ex.SqlState}");
                throw; // Пробрасываем дальше для обработки в контроллере
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Общая ошибка при инициализации БД: {ex.Message}");
                throw; // Пробрасываем дальше для обработки в контроллере
            }
        }

        /// <summary>
        /// Регистрирует нового пользователя
        /// </summary>
        public bool RegisterUser(User user)
        {
            try
            {
                using (var connection = new NpgsqlConnection(_connectionString))
                {
                    connection.Open();
                    string insertQuery = @"
                        INSERT INTO Users (Username, PasswordHash, EncryptionKey, EncryptionIV)
                        VALUES (@username, @passwordHash, @encryptionKey, @encryptionIV)";

                    // Шифруем ключи пользователя мастер-ключом
                    string encryptedKey = AESEncryption.EncryptString(
                        Convert.ToBase64String(user.EncryptionKey), _masterKey, _masterIV);
                    string encryptedIV = AESEncryption.EncryptString(
                        Convert.ToBase64String(user.EncryptionIV), _masterKey, _masterIV);

                    using (var command = new NpgsqlCommand(insertQuery, connection))
                    {
                        command.Parameters.AddWithValue("@username", user.Username);
                        command.Parameters.AddWithValue("@passwordHash", user.PasswordHash);
                        command.Parameters.AddWithValue("@encryptionKey", encryptedKey);
                        command.Parameters.AddWithValue("@encryptionIV", encryptedIV);
                        command.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch (PostgresException ex) when (ex.SqlState == "23505") // Unique violation
            {
                return false; // Пользователь уже существует
            }
        }

        /// <summary>
        /// Получает пользователя по имени
        /// </summary>
        public User? GetUser(string username)
        {
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();
                string selectQuery = @"
                    SELECT Id, Username, PasswordHash, EncryptionKey, EncryptionIV, CreatedAt
                    FROM Users WHERE Username = @username";

                using (var command = new NpgsqlCommand(selectQuery, connection))
                {
                    command.Parameters.AddWithValue("@username", username);
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            var user = new User
                            {
                                Id = reader.GetInt32(0),
                                Username = reader.GetString(1),
                                PasswordHash = reader.GetString(2),
                                CreatedAt = reader.GetDateTime(5)
                            };

                            // Расшифровываем ключи пользователя
                            string encryptedKey = reader.GetString(3);
                            string encryptedIV = reader.GetString(4);
                            string decryptedKeyBase64 = AESEncryption.DecryptString(encryptedKey, _masterKey, _masterIV);
                            string decryptedIVBase64 = AESEncryption.DecryptString(encryptedIV, _masterKey, _masterIV);
                            user.EncryptionKey = Convert.FromBase64String(decryptedKeyBase64);
                            user.EncryptionIV = Convert.FromBase64String(decryptedIVBase64);

                            return user;
                        }
                    }
                }
            }
            return null;
        }

        /// <summary>
        /// Сохраняет сообщение в базу данных
        /// </summary>
        public void SaveMessage(Message message, byte[] recipientKey, byte[] recipientIV)
        {
            // Шифруем содержимое сообщения ключом получателя, чтобы он мог расшифровать
            string encryptedContent = AESEncryption.EncryptString(message.Content, recipientKey, recipientIV);

            using (var connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();
                string insertQuery = @"
                    INSERT INTO Messages (SenderUsername, RecipientUsername, EncryptedContent, Timestamp, IsRead)
                    VALUES (@senderUsername, @recipientUsername, @encryptedContent, @timestamp, @isRead)";

                using (var command = new NpgsqlCommand(insertQuery, connection))
                {
                    command.Parameters.AddWithValue("@senderUsername", message.SenderUsername);
                    command.Parameters.AddWithValue("@recipientUsername", message.RecipientUsername);
                    command.Parameters.AddWithValue("@encryptedContent", encryptedContent);
                    command.Parameters.AddWithValue("@timestamp", message.Timestamp);
                    command.Parameters.AddWithValue("@isRead", message.IsRead);
                    command.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// Получает входящие сообщения для пользователя
        /// </summary>
        public List<Message> GetIncomingMessages(string username, byte[] recipientKey, byte[] recipientIV)
        {
            var messages = new List<Message>();

            using (var connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();
                string selectQuery = @"
                    SELECT Id, SenderUsername, EncryptedContent, Timestamp, IsRead
                    FROM Messages
                    WHERE RecipientUsername = @username
                    ORDER BY Timestamp DESC";

                using (var command = new NpgsqlCommand(selectQuery, connection))
                {
                    command.Parameters.AddWithValue("@username", username);
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            try
                            {
                                string encryptedContent = reader.GetString(2);
                                // Расшифровываем содержимое ключом получателя
                                // В реальном приложении нужно использовать ключ отправителя
                                // Для упрощения используем ключ получателя
                                string decryptedContent = AESEncryption.DecryptString(encryptedContent, recipientKey, recipientIV);

                                var message = new Message
                                {
                                    Id = reader.GetInt32(0),
                                    SenderUsername = reader.GetString(1),
                                    RecipientUsername = username,
                                    Content = decryptedContent,
                                    Timestamp = reader.GetDateTime(3),
                                    IsRead = reader.GetBoolean(4)
                                };
                                messages.Add(message);
                            }
                            catch
                            {
                                // Если не удалось расшифровать, пропускаем сообщение
                                continue;
                            }
                        }
                    }
                }
            }

            return messages;
        }

        /// <summary>
        /// Получает исходящие сообщения от пользователя
        /// </summary>
        public List<Message> GetOutgoingMessages(string username)
        {
            var messages = new List<Message>();

            using (var connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();
                string selectQuery = @"
                    SELECT Id, RecipientUsername, EncryptedContent, Timestamp, IsRead
                    FROM Messages
                    WHERE SenderUsername = @username
                    ORDER BY Timestamp DESC";

                using (var command = new NpgsqlCommand(selectQuery, connection))
                {
                    command.Parameters.AddWithValue("@username", username);
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var message = new Message
                            {
                                Id = reader.GetInt32(0),
                                SenderUsername = username,
                                RecipientUsername = reader.GetString(1),
                                Content = "[Зашифровано]", // Не расшифровываем исходящие для безопасности
                                Timestamp = reader.GetDateTime(3),
                                IsRead = reader.GetBoolean(4)
                            };
                            messages.Add(message);
                        }
                    }
                }
            }

            return messages;
        }

        /// <summary>
        /// Отмечает сообщение как прочитанное
        /// </summary>
        public void MarkMessageAsRead(int messageId)
        {
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();
                string updateQuery = "UPDATE Messages SET IsRead = TRUE WHERE Id = @messageId";

                using (var command = new NpgsqlCommand(updateQuery, connection))
                {
                    command.Parameters.AddWithValue("@messageId", messageId);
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

