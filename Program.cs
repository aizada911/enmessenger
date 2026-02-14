using System;
using System.Collections.Generic;
using System.IO;

namespace EncryptionApp
{
    // ВНИМАНИЕ: По умолчанию запускается мессенджер (MessengerProgram)
    // Для запуска оригинальной программы шифрования:
    // 1. Закомментируйте StartupObject в EncryptionApp.csproj
    // 2. Или закомментируйте Main в MessengerProgram.cs
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("=== Система шифрования и анализа безопасности ===\n");

            // Генерируем ключи для шифрования
            var (key, iv) = AESEncryption.GenerateKeyAndIV();
            Console.WriteLine("Сгенерированы ключи шифрования AES-256");
            KeyExtractor.DisplayKeyInfo(key, iv);
            Console.WriteLine();

            // Демонстрация работы с базой данных
            Console.WriteLine("=== Работа с базой данных PostgreSQL ===");
            // Пример строки подключения к PostgreSQL
            // Для локальной БД: "Host=localhost;Port=5432;Database=encryptiondb;Username=postgres;Password=yourpassword"
            // Или используйте переменную окружения
            string connectionString = Environment.GetEnvironmentVariable("POSTGRES_CONNECTION_STRING") 
                ?? "Host=localhost;Port=5432;Database=encryptiondb;Username=postgres;Password=postgres";
            
            var dbManager = new DatabaseManager(connectionString, key, iv);
            
            // Проверка подключения
            if (!dbManager.TestConnection())
            {
                Console.WriteLine("⚠️  ВНИМАНИЕ: Не удалось подключиться к PostgreSQL!");
                Console.WriteLine("Убедитесь, что PostgreSQL установлен и запущен.");
                Console.WriteLine("Создайте базу данных: CREATE DATABASE encryptiondb;");
                Console.WriteLine("Или измените строку подключения в Program.cs");
                Console.WriteLine();
            }
            else
            {
                Console.WriteLine("✓ Подключение к PostgreSQL успешно установлено");
                
                dbManager.SaveEncryptedData("username", "admin");
                dbManager.SaveEncryptedData("password", "secret123");
                dbManager.SaveEncryptedData("email", "user@example.com");
                
                Console.WriteLine("Данные сохранены в базу данных");
                Console.WriteLine($"Username: {dbManager.GetDecryptedData("username")}");
                Console.WriteLine($"Password: {dbManager.GetDecryptedData("password")}");
                Console.WriteLine($"Email: {dbManager.GetDecryptedData("email")}");
            }
            Console.WriteLine();

            // Демонстрация работы с файлами
            Console.WriteLine("=== Работа с текстовыми файлами ===");
            var fileManager = new FileManager(key, iv);
            string filePath = "encrypted_data.txt";
            
            var data = new Dictionary<string, string>
            {
                { "api_key", "sk-1234567890abcdef" },
                { "secret_token", "my_secret_token_12345" },
                { "database_password", "db_pass_2024" }
            };
            
            fileManager.SaveEncryptedToFile(filePath, data);
            Console.WriteLine($"Данные сохранены в файл: {filePath}");
            
            var loadedData = fileManager.LoadDecryptedFromFile(filePath);
            if (loadedData != null)
            {
                Console.WriteLine("Загруженные данные:");
                foreach (var item in loadedData)
                {
                    Console.WriteLine($"  {item.Key}: {item.Value}");
                }
            }
            Console.WriteLine();

            // Демонстрация извлечения ключей
            Console.WriteLine("=== Извлечение ключей из конфигурационных файлов ===");
            string currentDir = Directory.GetCurrentDirectory();
            var foundKeys = KeyExtractor.FindKeysInConfigFiles(currentDir);
            if (foundKeys.Count > 0)
            {
                foreach (var keyInfo in foundKeys)
                {
                    Console.WriteLine(keyInfo);
                }
            }
            else
            {
                Console.WriteLine("Ключи в конфигурационных файлах не найдены");
            }
            Console.WriteLine();

            // Демонстрация анализа TLS/SSL
            Console.WriteLine("=== Анализ TLS/SSL протокола ===");
            try
            {
                TLSParser.AnalyzeTLSHandshake("google.com", 443);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при анализе TLS: {ex.Message}");
            }
            Console.WriteLine();

            // Демонстрация парсинга TLS версии
            Console.WriteLine("=== Парсинг TLS версии ===");
            byte[] tls12Data = { 0x03, 0x03 }; // TLS 1.2
            byte[] tls13Data = { 0x03, 0x04 }; // TLS 1.3
            Console.WriteLine($"TLS версия из байтов [0x03, 0x03]: {TLSParser.ParseTLSVersion(tls12Data)}");
            Console.WriteLine($"TLS версия из байтов [0x03, 0x04]: {TLSParser.ParseTLSVersion(tls13Data)}");
            Console.WriteLine();

            Console.WriteLine("=== Демонстрация завершена ===");
            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}

