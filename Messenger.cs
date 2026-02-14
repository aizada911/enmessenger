using System;
using System.Collections.Generic;
using System.Linq;

namespace EncryptionApp
{
    /// <summary>
    /// Основной класс мессенджера
    /// </summary>
    public class Messenger
    {
        private MessengerDatabaseManager _dbManager;
        private User? _currentUser;

        public Messenger(MessengerDatabaseManager dbManager)
        {
            _dbManager = dbManager;
        }

        /// <summary>
        /// Регистрирует нового пользователя
        /// </summary>
        public bool Register(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                return false;
            }

            var user = new User(username, password);
            return _dbManager.RegisterUser(user);
        }

        /// <summary>
        /// Выполняет вход пользователя
        /// </summary>
        public bool Login(string username, string password)
        {
            var user = _dbManager.GetUser(username);
            if (user == null)
            {
                return false;
            }

            if (user.VerifyPassword(password))
            {
                _currentUser = user;
                return true;
            }

            return false;
        }

        /// <summary>
        /// Выполняет выход пользователя
        /// </summary>
        public void Logout()
        {
            _currentUser = null;
        }

        /// <summary>
        /// Проверяет, авторизован ли пользователь
        /// </summary>
        public bool IsLoggedIn => _currentUser != null;

        /// <summary>
        /// Получает имя текущего пользователя
        /// </summary>
        public string? CurrentUsername => _currentUser?.Username;

        /// <summary>
        /// Отправляет сообщение
        /// </summary>
        public bool SendMessage(string recipientUsername, string content)
        {
            if (!IsLoggedIn || _currentUser == null)
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(recipientUsername) || string.IsNullOrWhiteSpace(content))
            {
                return false;
            }

            // Проверяем, существует ли получатель
            var recipient = _dbManager.GetUser(recipientUsername);
            if (recipient == null)
            {
                return false;
            }

            var message = new Message(_currentUser.Username, recipientUsername, content);
            // Шифруем сообщение ключом получателя, чтобы он мог его расшифровать
            _dbManager.SaveMessage(message, recipient.EncryptionKey, recipient.EncryptionIV);
            return true;
        }

        /// <summary>
        /// Получает входящие сообщения
        /// </summary>
        public List<Message> GetIncomingMessages()
        {
            if (!IsLoggedIn || _currentUser == null)
            {
                return new List<Message>();
            }

            var messages = _dbManager.GetIncomingMessages(
                _currentUser.Username,
                _currentUser.EncryptionKey,
                _currentUser.EncryptionIV
            );

            // Отмечаем сообщения как прочитанные
            foreach (var message in messages.Where(m => !m.IsRead))
            {
                _dbManager.MarkMessageAsRead(message.Id);
            }

            return messages;
        }

        /// <summary>
        /// Получает исходящие сообщения
        /// </summary>
        public List<Message> GetOutgoingMessages()
        {
            if (!IsLoggedIn || _currentUser == null)
            {
                return new List<Message>();
            }

            return _dbManager.GetOutgoingMessages(_currentUser.Username);
        }

        /// <summary>
        /// Получает список всех пользователей
        /// </summary>
        public List<string> GetAllUsers()
        {
            // В реальном приложении нужно добавить метод в DatabaseManager
            // Для упрощения возвращаем пустой список
            return new List<string>();
        }
    }
}

