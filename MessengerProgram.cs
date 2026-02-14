using System;
using System.Collections.Generic;

namespace EncryptionApp
{
    /// <summary>
    /// Консольный интерфейс для мессенджера
    /// </summary>
    class MessengerProgram
    {
        private static Messenger? _messenger;
        private static MessengerDatabaseManager? _dbManager;

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("╔════════════════════════════════════════════════════════╗");
            Console.WriteLine("║     Зашифрованный Мессенджер (Encrypted Messenger)    ║");
            Console.WriteLine("║              Использует AES-256 шифрование            ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════╝");
            Console.WriteLine();

            // Инициализация базы данных
            InitializeDatabase();

            if (_messenger == null)
            {
                Console.WriteLine("Ошибка инициализации. Нажмите любую клавишу для выхода...");
                Console.ReadKey();
                return;
            }

            // Главное меню
            bool running = true;
            while (running)
            {
                if (!_messenger.IsLoggedIn)
                {
                    running = ShowLoginMenu();
                }
                else
                {
                    running = ShowMainMenu();
                }
            }

            Console.WriteLine("\nДо свидания!");
        }

        static void InitializeDatabase()
        {
            try
            {
                // Генерируем мастер-ключ для шифрования ключей пользователей
                var (masterKey, masterIV) = AESEncryption.GenerateKeyAndIV();

                // Получаем строку подключения
                string connectionString = Environment.GetEnvironmentVariable("POSTGRES_CONNECTION_STRING")
                    ?? "Host=localhost;Port=5432;Database=encryptiondb;Username=postgres;Password=1234";

                _dbManager = new MessengerDatabaseManager(connectionString, masterKey, masterIV);

                if (!_dbManager.TestConnection())
                {
                    Console.WriteLine("⚠️  ВНИМАНИЕ: Не удалось подключиться к PostgreSQL!");
                    Console.WriteLine("Убедитесь, что PostgreSQL установлен и запущен.");
                    Console.WriteLine("Создайте базу данных: CREATE DATABASE encryptiondb;");
                    Console.WriteLine("Или измените строку подключения.");
                    Console.WriteLine();
                    Console.WriteLine("Мессенджер будет работать в ограниченном режиме.");
                    Console.WriteLine("Нажмите любую клавишу для продолжения...");
                    Console.ReadKey();
                }
                else
                {
                    Console.WriteLine("✓ Подключение к базе данных установлено");
                }

                _messenger = new Messenger(_dbManager);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка инициализации: {ex.Message}");
            }
        }

        static bool ShowLoginMenu()
        {
            Console.WriteLine("\n═══════════════════════════════════════════════════════");
            Console.WriteLine("                    МЕНЮ ВХОДА");
            Console.WriteLine("═══════════════════════════════════════════════════════");
            Console.WriteLine("1. Войти");
            Console.WriteLine("2. Зарегистрироваться");
            Console.WriteLine("3. Выход");
            Console.Write("\nВыберите действие: ");

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    HandleLogin();
                    break;
                case "2":
                    HandleRegister();
                    break;
                case "3":
                    return false;
                default:
                    Console.WriteLine("Неверный выбор. Попробуйте снова.");
                    break;
            }

            return true;
        }

        static bool ShowMainMenu()
        {
            Console.WriteLine("\n═══════════════════════════════════════════════════════");
            Console.WriteLine($"        Добро пожаловать, {_messenger?.CurrentUsername}!");
            Console.WriteLine("═══════════════════════════════════════════════════════");
            Console.WriteLine("1. Отправить сообщение");
            Console.WriteLine("2. Входящие сообщения");
            Console.WriteLine("3. Исходящие сообщения");
            Console.WriteLine("4. Выйти из аккаунта");
            Console.WriteLine("5. Выход из программы");
            Console.Write("\nВыберите действие: ");

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    HandleSendMessage();
                    break;
                case "2":
                    HandleIncomingMessages();
                    break;
                case "3":
                    HandleOutgoingMessages();
                    break;
                case "4":
                    _messenger?.Logout();
                    Console.WriteLine("Вы вышли из аккаунта.");
                    break;
                case "5":
                    return false;
                default:
                    Console.WriteLine("Неверный выбор. Попробуйте снова.");
                    break;
            }

            return true;
        }

        static void HandleLogin()
        {
            Console.Write("\nИмя пользователя: ");
            string? username = Console.ReadLine();

            Console.Write("Пароль: ");
            string? password = ReadPassword();

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                Console.WriteLine("Имя пользователя и пароль не могут быть пустыми.");
                return;
            }

            if (_messenger?.Login(username, password) == true)
            {
                Console.WriteLine($"\n✓ Успешный вход! Добро пожаловать, {username}!");
            }
            else
            {
                Console.WriteLine("\n✗ Неверное имя пользователя или пароль.");
            }
        }

        static void HandleRegister()
        {
            Console.Write("\nИмя пользователя: ");
            string? username = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(username))
            {
                Console.WriteLine("Имя пользователя не может быть пустым.");
                return;
            }

            Console.Write("Пароль: ");
            string? password = ReadPassword();

            if (string.IsNullOrWhiteSpace(password))
            {
                Console.WriteLine("Пароль не может быть пустым.");
                return;
            }

            if (_messenger?.Register(username, password) == true)
            {
                Console.WriteLine($"\n✓ Регистрация успешна! Теперь вы можете войти.");
            }
            else
            {
                Console.WriteLine("\n✗ Ошибка регистрации. Возможно, пользователь уже существует.");
            }
        }

        static void HandleSendMessage()
        {
            Console.Write("\nПолучатель: ");
            string? recipient = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(recipient))
            {
                Console.WriteLine("Имя получателя не может быть пустым.");
                return;
            }

            Console.WriteLine("Сообщение (введите 'END' на новой строке для завершения):");
            var messageLines = new List<string>();
            string? line;
            while ((line = Console.ReadLine()) != "END")
            {
                if (line != null)
                    messageLines.Add(line);
            }

            string content = string.Join("\n", messageLines);

            if (string.IsNullOrWhiteSpace(content))
            {
                Console.WriteLine("Сообщение не может быть пустым.");
                return;
            }

            if (_messenger?.SendMessage(recipient, content) == true)
            {
                Console.WriteLine($"\n✓ Сообщение отправлено пользователю {recipient}!");
            }
            else
            {
                Console.WriteLine("\n✗ Ошибка отправки. Проверьте имя получателя.");
            }
        }

        static void HandleIncomingMessages()
        {
            var messages = _messenger?.GetIncomingMessages() ?? new List<Message>();

            Console.WriteLine("\n═══════════════════════════════════════════════════════");
            Console.WriteLine("              ВХОДЯЩИЕ СООБЩЕНИЯ");
            Console.WriteLine("═══════════════════════════════════════════════════════");

            if (messages.Count == 0)
            {
                Console.WriteLine("Нет входящих сообщений.");
            }
            else
            {
                foreach (var message in messages)
                {
                    Console.WriteLine(message);
                }
            }

            Console.WriteLine("\nНажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }

        static void HandleOutgoingMessages()
        {
            var messages = _messenger?.GetOutgoingMessages() ?? new List<Message>();

            Console.WriteLine("\n═══════════════════════════════════════════════════════");
            Console.WriteLine("              ИСХОДЯЩИЕ СООБЩЕНИЯ");
            Console.WriteLine("═══════════════════════════════════════════════════════");

            if (messages.Count == 0)
            {
                Console.WriteLine("Нет исходящих сообщений.");
            }
            else
            {
                foreach (var message in messages)
                {
                    Console.WriteLine(message);
                }
            }

            Console.WriteLine("\nНажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }

        static string ReadPassword()
        {
            string password = "";
            ConsoleKeyInfo key;

            do
            {
                key = Console.ReadKey(true);

                if (key.Key != ConsoleKey.Backspace && key.Key != ConsoleKey.Enter)
                {
                    password += key.KeyChar;
                    Console.Write("*");
                }
                else if (key.Key == ConsoleKey.Backspace && password.Length > 0)
                {
                    password = password.Substring(0, password.Length - 1);
                    Console.Write("\b \b");
                }
            }
            while (key.Key != ConsoleKey.Enter);

            Console.WriteLine();
            return password;
        }
    }
}

