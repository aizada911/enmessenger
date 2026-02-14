using Microsoft.Extensions.Logging;

var builder = WebApplication.CreateBuilder(args);

// Включаем логирование
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

// Добавляем сервисы
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Настройка CORS для фронтенда
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Логирование запросов
app.Use(async (context, next) =>
{
    var logger = app.Services.GetRequiredService<ILoggerFactory>().CreateLogger("RequestLogger");
    logger.LogInformation($"Запрос: {context.Request.Method} {context.Request.Path}");
    await next();
});

// Настройка конвейера запросов
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// CORS должен быть до UseRouting
app.UseCors("AllowAll");

// Разрешаем использование статических файлов (HTML, CSS, JS)
app.UseDefaultFiles();
app.UseStaticFiles();

app.UseRouting();

// MapControllers должен быть после UseRouting
app.MapControllers();

// Fallback на index.html для SPA
app.MapFallbackToFile("index.html");

app.Run();

