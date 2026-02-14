using Microsoft.AspNetCore.Mvc;
using System.Text;

namespace EncryptionApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MessengerController : ControllerBase
    {
        private static Messenger? _messenger;
        private static MessengerDatabaseManager? _dbManager;
        private static readonly object _lock = new object();

        static MessengerController()
        {
            InitializeDatabase();
        }

        private static void InitializeDatabase()
        {
            lock (_lock)
            {
                if (_dbManager != null) return;

                try
                {
                    // Генерируем мастер-ключ для шифрования ключей пользователей
                    var (masterKey, masterIV) = AESEncryption.GenerateKeyAndIV();

                    // Получаем строку подключения
                    string connectionString = Environment.GetEnvironmentVariable("POSTGRES_CONNECTION_STRING")
                        ?? "Host=localhost;Port=5432;Database=encryptiondb;Username=postgres;Password=1234";

                    Console.WriteLine("Попытка подключения к базе данных...");
                    Console.WriteLine($"Connection string: Host=localhost;Port=5432;Database=encryptiondb;Username=postgres;Password=***");

                    _dbManager = new MessengerDatabaseManager(connectionString, masterKey, masterIV);
                    
                    // Проверяем подключение
                    if (_dbManager.TestConnection())
                    {
                        Console.WriteLine("✓ Подключение к базе данных успешно установлено");
                        _messenger = new Messenger(_dbManager);
                    }
                    else
                    {
                        Console.WriteLine("⚠️  Не удалось подключиться к базе данных");
                        // Создаем мессенджер даже если БД не подключена, чтобы API работало
                        _messenger = new Messenger(_dbManager);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ Ошибка инициализации базы данных: {ex.Message}");
                    Console.WriteLine($"Тип ошибки: {ex.GetType().Name}");
                    if (ex.InnerException != null)
                    {
                        Console.WriteLine($"Внутренняя ошибка: {ex.InnerException.Message}");
                    }
                    Console.WriteLine($"Stack trace: {ex.StackTrace}");
                    
                    // Создаем мессенджер даже если БД не подключена, чтобы API работало
                    // В реальном приложении лучше использовать сервисы и dependency injection
                    try
                    {
                        var (masterKey, masterIV) = AESEncryption.GenerateKeyAndIV();
                        string connectionString = Environment.GetEnvironmentVariable("POSTGRES_CONNECTION_STRING")
                            ?? "Host=localhost;Port=5432;Database=encryptiondb;Username=postgres;Password=1234";
                        _dbManager = new MessengerDatabaseManager(connectionString, masterKey, masterIV);
                        _messenger = new Messenger(_dbManager);
                    }
                    catch
                    {
                        // Если не удалось создать, оставляем null
                    }
                }
            }
        }

        [HttpPost("register")]
        public IActionResult Register([FromBody] RegisterRequest request)
        {
            try
            {
                if (_messenger == null || _dbManager == null)
                {
                    return StatusCode(503, new { 
                        error = "База данных не подключена. Проверьте подключение к PostgreSQL.",
                        details = "Убедитесь, что PostgreSQL запущен и база данных encryptiondb создана."
                    });
                }

                if (string.IsNullOrWhiteSpace(request?.Username) || string.IsNullOrWhiteSpace(request?.Password))
                {
                    return BadRequest(new { error = "Имя пользователя и пароль не могут быть пустыми" });
                }

                // Проверяем подключение к БД
                if (!_dbManager.TestConnection())
                {
                    return StatusCode(503, new { 
                        error = "Не удалось подключиться к базе данных",
                        details = "Проверьте настройки подключения к PostgreSQL."
                    });
                }

                if (_messenger.Register(request.Username, request.Password))
                {
                    return Ok(new { message = "Регистрация успешна" });
                }

                return BadRequest(new { error = "Пользователь уже существует" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { 
                    error = "Ошибка при регистрации",
                    message = ex.Message,
                    details = "Проверьте логи сервера для получения дополнительной информации."
                });
            }
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            try
            {
                if (_messenger == null || _dbManager == null)
                {
                    return StatusCode(503, new { 
                        error = "База данных не подключена. Проверьте подключение к PostgreSQL.",
                        details = "Убедитесь, что PostgreSQL запущен и база данных encryptiondb создана."
                    });
                }

                if (string.IsNullOrWhiteSpace(request?.Username) || string.IsNullOrWhiteSpace(request?.Password))
                {
                    return BadRequest(new { error = "Имя пользователя и пароль не могут быть пустыми" });
                }

                // Проверяем подключение к БД
                if (!_dbManager.TestConnection())
                {
                    return StatusCode(503, new { 
                        error = "Не удалось подключиться к базе данных",
                        details = "Проверьте настройки подключения к PostgreSQL."
                    });
                }

                if (_messenger.Login(request.Username, request.Password))
                {
                    return Ok(new { 
                        message = "Успешный вход",
                        username = request.Username
                    });
                }

                return Unauthorized(new { error = "Неверное имя пользователя или пароль" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { 
                    error = "Ошибка при входе",
                    message = ex.Message
                });
            }
        }

        [HttpPost("logout")]
        public IActionResult Logout()
        {
            _messenger?.Logout();
            return Ok(new { message = "Выход выполнен" });
        }

        [HttpGet("status")]
        public IActionResult GetStatus()
        {
            try
            {
                bool dbConnected = _dbManager?.TestConnection() ?? false;
                
                if (_messenger == null)
                {
                    return StatusCode(503, new { 
                        error = "Сервис не инициализирован",
                        isLoggedIn = false,
                        dbConnected = dbConnected
                    });
                }

                return Ok(new { 
                    isLoggedIn = _messenger.IsLoggedIn,
                    username = _messenger.CurrentUsername,
                    dbConnected = dbConnected
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { 
                    error = "Ошибка сервера",
                    message = ex.Message,
                    isLoggedIn = false,
                    dbConnected = false
                });
            }
        }

        [HttpPost("send")]
        public IActionResult SendMessage([FromBody] SendMessageRequest request)
        {
            if (!_messenger?.IsLoggedIn ?? true)
            {
                return Unauthorized(new { error = "Необходима авторизация" });
            }

            if (string.IsNullOrWhiteSpace(request.Recipient) || string.IsNullOrWhiteSpace(request.Content))
            {
                return BadRequest(new { error = "Получатель и содержимое сообщения не могут быть пустыми" });
            }

            if (_messenger!.SendMessage(request.Recipient, request.Content))
            {
                return Ok(new { message = "Сообщение отправлено" });
            }

            return BadRequest(new { error = "Ошибка отправки. Проверьте имя получателя" });
        }

        [HttpGet("incoming")]
        public IActionResult GetIncomingMessages()
        {
            if (!_messenger?.IsLoggedIn ?? true)
            {
                return Unauthorized(new { error = "Необходима авторизация" });
            }

            var messages = _messenger!.GetIncomingMessages();
            return Ok(new { messages = messages.Select(m => new
            {
                id = m.Id,
                sender = m.SenderUsername,
                recipient = m.RecipientUsername,
                content = m.Content,
                timestamp = m.Timestamp,
                isRead = m.IsRead
            })});
        }

        [HttpGet("outgoing")]
        public IActionResult GetOutgoingMessages()
        {
            if (!_messenger?.IsLoggedIn ?? true)
            {
                return Unauthorized(new { error = "Необходима авторизация" });
            }

            var messages = _messenger!.GetOutgoingMessages();
            return Ok(new { messages = messages.Select(m => new
            {
                id = m.Id,
                sender = m.SenderUsername,
                recipient = m.RecipientUsername,
                content = m.Content,
                timestamp = m.Timestamp,
                isRead = m.IsRead
            })});
        }

        [HttpGet("users")]
        public IActionResult GetAllUsers()
        {
            if (!_messenger?.IsLoggedIn ?? true)
            {
                return Unauthorized(new { error = "Необходима авторизация" });
            }

            // В реальном приложении нужно добавить метод в DatabaseManager
            return Ok(new { users = new string[0] });
        }
    }

    public class RegisterRequest
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class LoginRequest
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class SendMessageRequest
    {
        public string Recipient { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
    }
}

