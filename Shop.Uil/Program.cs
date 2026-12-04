using Microsoft.OpenApi; // Для OpenApiSpecVersion (при использовании Swashbuckle 7+)
using Core;
using Shop.Bll.Services;
using Shop.Dal.Daos;
using Shop.Dal.Repositories.Json;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// 1. Регистрация контроллеров
builder.Services.AddControllers();

// Настройка CORS для React-приложения
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp",
        policy => policy.WithOrigins("http://localhost:3000")
                        .AllowAnyHeader()
                        .AllowAnyMethod());
});

// 2. Настройка OpenAPI 3.1 (Вариант для .NET 9+ через встроенный Microsoft.AspNetCore.OpenApi)
builder.Services.AddOpenApi(options =>
{
    options.OpenApiVersion = OpenApiSpecVersion.OpenApi3_1;
    options.AddDocumentTransformer((document, context, cancellationToken) =>
    {
        document.Info = new()
        {
            Title = "Shop Management API",
            Version = "v1",
            Description = "REST API для управления магазинами, товарами и клиентами (Лабораторная работа)"
        };
        return Task.CompletedTask;
    });
});

// TODO: Здесь зарегистрируйте ваши сервисы BLL и репозитории DAL через builder.Services.AddScoped<...>();
// Регистрация репозиториев DAL (используем JSON)
builder.Services.AddScoped<IRepository<ShopDao>, ShopDaoJsonRepository>();
builder.Services.AddScoped<IRepository<GoodDao>, GoodDaoJsonRepository>();
builder.Services.AddScoped<IRepository<ClientDao>, ClientDaoJsonRepository>();

// Регистрация сервисов BLL
builder.Services.AddScoped<IShopService, ShopService>();
builder.Services.AddScoped<IGoodService, GoodService>();
builder.Services.AddScoped<IClientService, ClientService>();

var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    // Генерация JSON-схемы OpenAPI 3.1 по адресу /openapi/v1.json
    app.MapOpenApi();

    // Подключение визуального интерфейса Swagger UI поверх схемы OpenAPI 3.1
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "Shop API v1 (OpenAPI 3.1)");
    });
}

app.UseCors("AllowReactApp"); //

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
