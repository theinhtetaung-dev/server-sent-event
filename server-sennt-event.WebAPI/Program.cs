using Microsoft.EntityFrameworkCore;
using server_sent_event.DataAccess.AppDbContextModels;
using server_sent_event.Domain.Products;
using server_sennt_event.WebAPI.Realtime;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

string connectionString = builder.Configuration.GetConnectionString("SseDatabase")
    ?? throw new InvalidOperationException("Connection string 'SseDatabase' was not found.");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddSingleton<ProductEventBroker>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowMvcUi", policy =>
    {
        policy.WithOrigins("http://localhost:5277", "https://localhost:7146")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors("AllowMvcUi");

app.MapControllers();

app.Run();
