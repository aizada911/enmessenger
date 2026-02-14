# Быстрый старт

## Шаг 1: Установка PostgreSQL

Установите PostgreSQL и создайте базу данных:

```sql
CREATE DATABASE encryptiondb;
```

Скачайте PostgreSQL: https://www.postgresql.org/download/

## Шаг 2: Установка .NET SDK

Скачайте и установите .NET 8.0 SDK с официального сайта:
https://dotnet.microsoft.com/download

## Шаг 3: Настройка подключения

Установите переменную окружения или измените строку подключения в `Program.cs`:

```bash
# Windows PowerShell
$env:POSTGRES_CONNECTION_STRING="Host=localhost;Port=5432;Database=encryptiondb;Username=postgres;Password=yourpassword"

# Linux/macOS
export POSTGRES_CONNECTION_STRING="Host=localhost;Port=5432;Database=encryptiondb;Username=postgres;Password=yourpassword"
```

## Шаг 4: Восстановление зависимостей

```bash
cd EncryptionApp
dotnet restore
```

## Шаг 5: Сборка проекта

```bash
dotnet build
```

## Шаг 6: Запуск

```bash
dotnet run
```

## Что делает приложение?

При запуске приложение демонстрирует:

1. **Генерацию ключей AES-256** - создает криптографически стойкие ключи
2. **Сохранение в базу данных** - сохраняет зашифрованные данные в PostgreSQL
3. **Сохранение в файлы** - сохраняет зашифрованные данные в текстовые файлы
4. **Извлечение ключей** - ищет ключи в конфигурационных файлах
5. **Анализ TLS/SSL** - анализирует TLS сертификаты удаленных серверов

## Примеры использования в коде

### Шифрование данных

```csharp
using EncryptionApp;

// Генерация ключей
var (key, iv) = AESEncryption.GenerateKeyAndIV();

// Шифрование
string encrypted = AESEncryption.EncryptString("Секретные данные", key, iv);

// Расшифровка
string decrypted = AESEncryption.DecryptString(encrypted, key, iv);
```

### Работа с базой данных PostgreSQL

```csharp
string connString = "Host=localhost;Port=5432;Database=encryptiondb;Username=postgres;Password=yourpassword";
var dbManager = new DatabaseManager(connString, key, iv);

if (dbManager.TestConnection())
{
    dbManager.SaveEncryptedData("password", "MyPassword123");
    string password = dbManager.GetDecryptedData("password");
}
```

### Анализ TLS

```csharp
TLSParser.AnalyzeTLSHandshake("google.com", 443);
```

## Дополнительная информация

- Полная документация: `README.md`
- Руководство по Wireshark: `../WiresharkGuide/WIRESHARK_GUIDE.md`

