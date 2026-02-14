# Система шифрования и анализа безопасности

Комплексное решение для работы с шифрованием данных, анализа TLS/SSL протоколов и извлечения ключей шифрования.

## Возможности

### 1. AES Шифрование (C#)
- Шифрование данных с использованием AES-256
- Сохранение зашифрованных данных в базу данных PostgreSQL
- Сохранение зашифрованных данных в текстовые файлы
- Генерация ключей и IV
- Поддержка паролей с PBKDF2

### 2. Извлечение ключей шифрования
- Поиск ключей в конфигурационных файлах
- Извлечение ключей из .NET сборок через рефлексию
- Анализ процессов и памяти
- Отображение информации о ключах

### 3. Парсинг TLS/SSL протокола
- Получение информации о TLS сертификатах
- Анализ TLS handshake
- Определение версии TLS/SSL
- Просмотр cipher suites

### 4. Wireshark - Анализ трафика
- Подробное руководство по использованию Wireshark
- Примеры анализа TLS/SSL трафика
- Инструкции по извлечению ключей для расшифровки
- Полезные фильтры и техники

## Требования

- .NET 8.0 SDK
- PostgreSQL 12+ (установлен и запущен)
- Windows 10/11 (или другая ОС с поддержкой .NET)
- Wireshark (для анализа трафика, опционально)

## Установка

1. Установите PostgreSQL:
   - Windows: https://www.postgresql.org/download/windows/
   - Linux: `sudo apt-get install postgresql` (Ubuntu/Debian)
   - macOS: `brew install postgresql`

2. Создайте базу данных:
   ```sql
   CREATE DATABASE encryptiondb;
   ```

3. Клонируйте репозиторий или скачайте файлы

4. Установите .NET 8.0 SDK: https://dotnet.microsoft.com/download

5. Перейдите в директорию проекта:
   ```bash
   cd EncryptionApp
   ```

6. Восстановите зависимости:
   ```bash
   dotnet restore
   ```

7. Настройте строку подключения:
   - Установите переменную окружения: `POSTGRES_CONNECTION_STRING`
   - Или измените строку подключения в `Program.cs`
   - Пример: `Host=localhost;Port=5432;Database=encryptiondb;Username=postgres;Password=yourpassword`

8. Соберите проект:
   ```bash
   dotnet build
   ```

## Использование

### Запуск приложения

```bash
cd EncryptionApp
dotnet run
```

Приложение продемонстрирует:
- Генерацию ключей AES
- Сохранение данных в базу данных
- Сохранение данных в файлы
- Извлечение ключей из конфигурационных файлов
- Анализ TLS/SSL сертификатов

### Программное использование

#### Шифрование данных

```csharp
// Генерация ключей
var (key, iv) = AESEncryption.GenerateKeyAndIV();

// Шифрование строки
string encrypted = AESEncryption.EncryptString("Секретные данные", key, iv);

// Расшифровка
string decrypted = AESEncryption.DecryptString(encrypted, key, iv);
```

#### Работа с базой данных PostgreSQL

```csharp
string connectionString = "Host=localhost;Port=5432;Database=encryptiondb;Username=postgres;Password=yourpassword";
var dbManager = new DatabaseManager(connectionString, key, iv);

// Проверка подключения
if (dbManager.TestConnection())
{
    dbManager.SaveEncryptedData("username", "admin");
    string username = dbManager.GetDecryptedData("username");
}
```

#### Работа с файлами

```csharp
var fileManager = new FileManager(key, iv);
var data = new Dictionary<string, string> { { "key", "value" } };
fileManager.SaveEncryptedToFile("data.txt", data);
var loaded = fileManager.LoadDecryptedFromFile("data.txt");
```

#### Анализ TLS/SSL

```csharp
TLSParser.AnalyzeTLSHandshake("google.com", 443);
var certInfo = TLSParser.GetCertificateInfo("example.com");
```

#### Извлечение ключей

```csharp
var keys = KeyExtractor.FindKeysInConfigFiles("C:\\MyApp");
var assemblyKeys = KeyExtractor.ExtractKeysFromAssembly("app.dll");
```

## Структура проекта

```
EncryptionApp/
├── AESEncryption.cs          # Класс для AES шифрования
├── DatabaseManager.cs        # Работа с PostgreSQL базой данных
├── FileManager.cs            # Работа с текстовыми файлами
├── KeyExtractor.cs           # Извлечение ключей
├── TLSParser.cs              # Парсинг TLS/SSL
├── Program.cs                # Главный файл приложения
├── EncryptionApp.csproj      # Файл проекта
├── appsettings.example.json  # Пример конфигурации
└── README.md                 # Этот файл

WiresharkGuide/
└── WIRESHARK_GUIDE.md        # Руководство по Wireshark
```

## Безопасность

⚠️ **ВАЖНЫЕ ЗАМЕЧАНИЯ**:

1. **Хранение ключей**: Никогда не храните ключи шифрования в открытом виде в коде или конфигурационных файлах
2. **Пароли**: Используйте сильные пароли для генерации ключей через PBKDF2
3. **База данных**: Защитите файл базы данных от несанкционированного доступа
4. **Файлы**: Храните зашифрованные файлы в безопасном месте
5. **Этика**: Используйте инструменты извлечения ключей только на своих приложениях или с разрешения

## Примеры использования

### Пример 1: Шифрование конфиденциальных данных

```csharp
var (key, iv) = AESEncryption.GenerateKeyAndIV();
string connString = "Host=localhost;Port=5432;Database=encryptiondb;Username=postgres;Password=yourpassword";
var dbManager = new DatabaseManager(connString, key, iv);

// Проверка подключения
if (!dbManager.TestConnection())
{
    Console.WriteLine("Ошибка подключения к PostgreSQL!");
    return;
}

// Сохранение паролей
dbManager.SaveEncryptedData("db_password", "MySecretPassword123");
dbManager.SaveEncryptedData("api_key", "sk-1234567890abcdef");

// Получение паролей
string password = dbManager.GetDecryptedData("db_password");
```

### Пример 2: Анализ TLS соединения

```csharp
// Анализ сертификата сайта
TLSParser.AnalyzeTLSHandshake("github.com", 443);

// Получение детальной информации
var info = TLSParser.GetCertificateInfo("google.com");
Console.WriteLine($"Протокол: {info.Protocol}");
Console.WriteLine($"Cipher Suite: {info.CipherSuite}");
```

### Пример 3: Поиск ключей в проекте

```csharp
// Поиск ключей в конфигурационных файлах
var keys = KeyExtractor.FindKeysInConfigFiles("C:\\MyProject");
foreach (var key in keys)
{
    Console.WriteLine(key);
}
```

## Wireshark

Подробное руководство по использованию Wireshark для анализа трафика находится в файле `../WiresharkGuide/WIRESHARK_GUIDE.md`.

Основные возможности:
- Захват сетевого трафика
- Анализ TLS/SSL соединений
- Извлечение ключей для расшифровки
- Фильтрация и поиск пакетов
- Экспорт данных

## Лицензия

Этот проект создан в образовательных целях. Используйте ответственно и в соответствии с применимыми законами.

## Поддержка

При возникновении проблем:
1. Проверьте, что установлен .NET 8.0 SDK
2. Убедитесь, что все зависимости восстановлены (`dotnet restore`)
3. Проверьте логи ошибок

## Настройка PostgreSQL

Подробная инструкция по установке и настройке PostgreSQL находится в файле `POSTGRESQL_SETUP.md`.

## Дополнительные ресурсы

- [Документация .NET](https://docs.microsoft.com/dotnet/)
- [PostgreSQL Documentation](https://www.postgresql.org/docs/)
- [Npgsql Documentation](https://www.npgsql.org/doc/)
- [Wireshark Documentation](https://www.wireshark.org/docs/)
- [AES Encryption](https://en.wikipedia.org/wiki/Advanced_Encryption_Standard)
- [TLS/SSL Protocol](https://en.wikipedia.org/wiki/Transport_Layer_Security)

