# Настройка PostgreSQL

## Установка PostgreSQL

### Windows

1. Скачайте установщик с официального сайта: https://www.postgresql.org/download/windows/
2. Запустите установщик и следуйте инструкциям
3. Запомните пароль для пользователя `postgres` (будет использоваться при установке)
4. Порт по умолчанию: `5432`

### Linux (Ubuntu/Debian)

```bash
sudo apt-get update
sudo apt-get install postgresql postgresql-contrib
sudo systemctl start postgresql
sudo systemctl enable postgresql
```

### macOS

```bash
brew install postgresql
brew services start postgresql
```

## Создание базы данных

### Через psql (командная строка)

1. Подключитесь к PostgreSQL:
   ```bash
   # Windows (если PostgreSQL в PATH)
   psql -U postgres
   
   # Linux/macOS
   sudo -u postgres psql
   ```

2. Создайте базу данных:
   ```sql
   CREATE DATABASE encryptiondb;
   ```

3. (Опционально) Создайте отдельного пользователя:
   ```sql
   CREATE USER encryptionuser WITH PASSWORD 'your_secure_password';
   GRANT ALL PRIVILEGES ON DATABASE encryptiondb TO encryptionuser;
   ```

4. Выйдите из psql:
   ```sql
   \q
   ```

### Через pgAdmin (графический интерфейс)

1. Откройте pgAdmin
2. Подключитесь к серверу PostgreSQL
3. Правой кнопкой на "Databases" → "Create" → "Database"
4. Введите имя: `encryptiondb`
5. Нажмите "Save"

## Настройка строки подключения

### Вариант 1: Переменная окружения (рекомендуется)

**Windows PowerShell:**
```powershell
$env:POSTGRES_CONNECTION_STRING="Host=localhost;Port=5432;Database=encryptiondb;Username=postgres;Password=yourpassword"
```

**Windows CMD:**
```cmd
set POSTGRES_CONNECTION_STRING=Host=localhost;Port=5432;Database=encryptiondb;Username=postgres;Password=yourpassword
```

**Linux/macOS:**
```bash
export POSTGRES_CONNECTION_STRING="Host=localhost;Port=5432;Database=encryptiondb;Username=postgres;Password=yourpassword"
```

### Вариант 2: Изменение в коде

Откройте `Program.cs` и измените строку подключения:

```csharp
string connectionString = "Host=localhost;Port=5432;Database=encryptiondb;Username=postgres;Password=yourpassword";
```

### Вариант 3: Файл конфигурации

Создайте файл `appsettings.json` (скопируйте из `appsettings.example.json`):

```json
{
  "ConnectionStrings": {
    "PostgreSQL": "Host=localhost;Port=5432;Database=encryptiondb;Username=postgres;Password=yourpassword"
  }
}
```

## Формат строки подключения

```
Host=localhost;Port=5432;Database=encryptiondb;Username=postgres;Password=yourpassword
```

Параметры:
- `Host` - адрес сервера (localhost для локальной установки)
- `Port` - порт PostgreSQL (по умолчанию 5432)
- `Database` - имя базы данных
- `Username` - имя пользователя
- `Password` - пароль пользователя

Дополнительные параметры (опционально):
- `Timeout=30` - таймаут подключения в секундах
- `Pooling=true` - включить пул соединений
- `SSL Mode=Require` - требовать SSL соединение

## Проверка подключения

### Через приложение

При запуске приложение автоматически проверит подключение к базе данных.

### Через psql

```bash
psql -U postgres -d encryptiondb
```

Если подключение успешно, вы увидите приглашение:
```
encryptiondb=#
```

## Устранение проблем

### Ошибка: "connection refused"

- Убедитесь, что PostgreSQL запущен:
  - Windows: Проверьте службу "postgresql-x64-XX" в Services
  - Linux: `sudo systemctl status postgresql`
  - macOS: `brew services list`

### Ошибка: "password authentication failed"

- Проверьте правильность пароля
- Если забыли пароль, сбросьте его:
  ```bash
  # Linux
  sudo -u postgres psql
  ALTER USER postgres PASSWORD 'newpassword';
  ```

### Ошибка: "database does not exist"

- Создайте базу данных (см. раздел "Создание базы данных")

### Ошибка: "role does not exist"

- Проверьте имя пользователя в строке подключения
- Создайте пользователя или используйте существующего (например, `postgres`)

## Безопасность

⚠️ **Важные рекомендации:**

1. **Не храните пароли в коде** - используйте переменные окружения или файлы конфигурации
2. **Используйте сильные пароли** для пользователей базы данных
3. **Ограничьте доступ** - создайте отдельного пользователя с минимальными правами
4. **Используйте SSL** для удаленных подключений
5. **Регулярно обновляйте PostgreSQL** для получения исправлений безопасности

## Дополнительные ресурсы

- Официальная документация: https://www.postgresql.org/docs/
- Npgsql документация: https://www.npgsql.org/doc/

