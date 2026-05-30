using Microsoft.EntityFrameworkCore;
using ApiTareas.Data;
using ApiTareas.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<SentimientoService>();

builder.Services.AddHttpClient("TodosApi", client =>
{
    client.BaseAddress = new Uri("https://jsonplaceholder.typicode.com/");
    client.DefaultRequestHeaders.Add("Accept", "application/json");
});

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
                      ?? "Data Source=apitareas.db";

builder.Services.AddDbContext<ApiTareasDbContext>(options =>
    options.UseSqlite(connectionString));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();