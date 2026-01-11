using WebApi.Repositories;
using WebApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<DatabaseService>();
builder.Services.AddSingleton<ICarEventPublisher, RabbitMqCarEventPublisher>();
builder.Services.AddSingleton<ICarRepository>(sp =>
{
    var db = sp.GetRequiredService<DatabaseService>();
    var publisher = sp.GetRequiredService<ICarEventPublisher>();
    return new CarEventsRepositoryDecorator(db, publisher);
});

builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        // Приводим имена свойств к camelCase, чтобы соответствовать ожиданиям фронтенда
        options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
    });
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapControllers();

app.Run();
