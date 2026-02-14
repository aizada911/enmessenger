using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;

namespace EncryptionApp
{
    /// <summary>
    /// Утилита для извлечения и просмотра ключей шифрования из приложений
    /// </summary>
    public class KeyExtractor
    {
        /// <summary>
        /// Извлекает ключи из памяти процесса
        /// </summary>
        public static List<string> ExtractKeysFromProcess(int processId)
        {
            var keys = new List<string>();
            try
            {
                Process? process = Process.GetProcessById(processId);
                if (process == null)
                    return keys;

                // Попытка найти ключи в памяти процесса
                // Внимание: это упрощенный пример, реальное извлечение требует более сложных методов
                keys.Add($"Process: {process.ProcessName} (PID: {processId})");
                keys.Add($"Memory: {process.WorkingSet64 / 1024 / 1024} MB");
            }
            catch (Exception ex)
            {
                keys.Add($"Error: {ex.Message}");
            }
            return keys;
        }

        /// <summary>
        /// Ищет ключи в конфигурационных файлах
        /// </summary>
        public static List<string> FindKeysInConfigFiles(string directory)
        {
            var keys = new List<string>();
            var patterns = new[]
            {
                @"[Kk]ey\s*[:=]\s*([A-Za-z0-9+/=]{20,})",
                @"[Pp]assword\s*[:=]\s*([A-Za-z0-9+/=]{10,})",
                @"[Ss]ecret\s*[:=]\s*([A-Za-z0-9+/=]{20,})",
                @"[Aa][Pp][Ii][Kk]ey\s*[:=]\s*([A-Za-z0-9+/=]{20,})"
            };

            if (!Directory.Exists(directory))
                return keys;

            var configFiles = Directory.GetFiles(directory, "*.config", SearchOption.AllDirectories)
                .Concat(Directory.GetFiles(directory, "*.json", SearchOption.AllDirectories))
                .Concat(Directory.GetFiles(directory, "*.xml", SearchOption.AllDirectories))
                .Concat(Directory.GetFiles(directory, "*.ini", SearchOption.AllDirectories))
                .Concat(Directory.GetFiles(directory, "*.env", SearchOption.AllDirectories));

            foreach (var file in configFiles)
            {
                try
                {
                    string content = File.ReadAllText(file);
                    foreach (var pattern in patterns)
                    {
                        var matches = Regex.Matches(content, pattern);
                        foreach (Match match in matches)
                        {
                            keys.Add($"File: {file}");
                            keys.Add($"Found: {match.Groups[1].Value}");
                        }
                    }
                }
                catch { }
            }

            return keys;
        }

        /// <summary>
        /// Извлекает ключи из .NET сборок (рефлексия)
        /// </summary>
        public static List<string> ExtractKeysFromAssembly(string assemblyPath)
        {
            var keys = new List<string>();
            try
            {
                Assembly assembly = Assembly.LoadFrom(assemblyPath);
                var types = assembly.GetTypes();

                foreach (var type in types)
                {
                    // Ищем статические поля, которые могут содержать ключи
                    var fields = type.GetFields(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
                    foreach (var field in fields)
                    {
                        if (field.FieldType == typeof(string))
                        {
                            var value = field.GetValue(null) as string;
                            if (value != null && (value.Length > 16 || value.Contains("key", StringComparison.OrdinalIgnoreCase)))
                            {
                                keys.Add($"Type: {type.Name}, Field: {field.Name}, Value: {value}");
                            }
                        }
                    }

                    // Ищем свойства
                    var properties = type.GetProperties(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
                    foreach (var property in properties)
                    {
                        if (property.PropertyType == typeof(string) && property.CanRead)
                        {
                            try
                            {
                                var value = property.GetValue(null) as string;
                                if (value != null && value.Length > 16)
                                {
                                    keys.Add($"Type: {type.Name}, Property: {property.Name}, Value: {value}");
                                }
                            }
                            catch { }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                keys.Add($"Error loading assembly: {ex.Message}");
            }
            return keys;
        }

        /// <summary>
        /// Показывает информацию о ключах шифрования
        /// </summary>
        public static void DisplayKeyInfo(byte[] key, byte[] iv)
        {
            Console.WriteLine("=== Информация о ключах шифрования ===");
            Console.WriteLine($"Key (Base64): {Convert.ToBase64String(key)}");
            Console.WriteLine($"Key (Hex): {BitConverter.ToString(key).Replace("-", " ")}");
            Console.WriteLine($"Key Length: {key.Length * 8} bits");
            Console.WriteLine($"IV (Base64): {Convert.ToBase64String(iv)}");
            Console.WriteLine($"IV (Hex): {BitConverter.ToString(iv).Replace("-", " ")}");
            Console.WriteLine($"IV Length: {iv.Length * 8} bits");
            Console.WriteLine("=======================================");
        }
    }
}

