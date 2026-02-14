# Настройка базы данных PostgreSQL

## Быстрая настройка

### 1. Установка PostgreSQL

**Windows:**
- Скачайте установщик с https://www.postgresql.org/download/windows/
- Установите PostgreSQL
- Запомните пароль для пользователя `postgres`

**Linux (Ubuntu/Debian):**
```bash
sudo apt-get update
sudo apt-get install postgresql postgresql-contrib
```

**macOS:**
```bash
brew install postgresql
brew services start postgresql
```

### 2. Создание базы данных

Откройте командную строку или терминал и выполните:

```bash
# Подключитесь к PostgreSQL
psql -U postgres

# В консоли PostgreSQL выполните:
CREATE DATABASE encryptiondb;

# Проверьте создание
\l

# Выйдите
\q
```

### 3. Настройка строки подключения

#### Вариант 1: Переменная окружения (рекомендуется)

**Windows PowerShell:**
```powershell
$env:POSTGRES_CONNECTION_STRING="Host=localhost;Port=5432;Database=encryptiondb;Username=postgres;Password=ВАШ_ПАРОЛЬ"
```

**Windows CMD:**
```cmd
set POSTGRES_CONNECTION_STRING=Host=localhost;Port=5432;Database=encryptiondb;Username=postgres;Password=ВАШ_ПАРОЛЬ
```

**Linux/macOS:**
```bash
export POSTGRES_CONNECTION_STRING="Host=localhost;Port=5432;Database=encryptiondb;Username=postgres;Password=ВАШ_ПАРОЛЬ"
```

#### Вариант 2: Изменить в коде

Откройте файл `Controllers/MessengerController.cs` и измените строку 32:

```csharp
string connectionString = Environment.GetEnvironmentVariable("POSTGRES_CONNECTION_STRING")
    ?? "Host=localhost;Port=5432;Database=encryptiondb;Username=postgres;Password=ВАШ_ПАРОЛЬ";
```

### 4. Проверка подключения

Запустите приложение:
```bash
dotnet run
```

В консоли должны появиться сообщения:
```
Попытка подключения к базе данных...
✓ Подключение к базе данных успешно установлено
```

Если видите ошибку, см. раздел "Устранение проблем" ниже.

## Устранение проблем

### Ошибка: "Не удалось подключиться к серверу"

**Причины:**
1. PostgreSQL не запущен
2. Неправильный порт (по умолчанию 5432)
3. Неправильный хост

**Решение:**
```bash
# Проверьте, запущен ли PostgreSQL
# Windows
Get-Service postgresql*

# Linux
sudo systemctl status postgresql

# macOS
brew services list
```

### Ошибка: "База данных не существует"

**Решение:**
```sql
-- Подключитесь к PostgreSQL
psql -U postgres

-- Создайте базу данных
CREATE DATABASE encryptiondb;

-- Проверьте
\l
```

### Ошибка: "Ошибка аутентификации"

**Причины:**
1. Неправильный пароль
2. Пользователь не существует

**Решение:**
```sql
-- Подключитесь к PostgreSQL
psql -U postgres

-- Измените пароль
ALTER USER postgres WITH PASSWORD 'новый_пароль';
```

### Ошибка: "Отказано в доступе"

**Решение:**
Проверьте файл `pg_hba.conf` в директории PostgreSQL:
```
# Добавьте или измените строку:
host    all             all             127.0.0.1/32            md5
```

Перезапустите PostgreSQL после изменения.

## Проверка через psql

```bash
# Подключение
psql -U postgres -d encryptiondb

# Проверка таблиц
\dt

# Должны быть таблицы:
# - Users
# - Messages

# Выход
\q
```

## Удаление и пересоздание базы данных

Если нужно начать заново:

```sql
-- Подключитесь к PostgreSQL
psql -U postgres

-- Удалите базу данных
DROP DATABASE IF EXISTS encryptiondb;

-- Создайте заново
CREATE DATABASE encryptiondb;
```

При следующем запуске приложения таблицы создадутся автоматически.

## Альтернатива: SQLite (для тестирования)

Если PostgreSQL недоступен, можно временно использовать SQLite для тестирования (требует изменения кода).

## Полезные команды

```bash
# Запуск PostgreSQL
# Windows
net start postgresql-x64-14

# Linux
sudo systemctl start postgresql

# macOS
brew services start postgresql

# Остановка PostgreSQL
# Windows
net stop postgresql-x64-14

# Linux
sudo systemctl stop postgresql

# macOS
brew services stop postgresql
```

