using Microsoft.EntityFrameworkCore;
using RedisProject.Contexts;
using RedisProject.Interfaces;
using RedisProject.Repositories;
using RedisProject.Services;
using StackExchange.Redis;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddDbContext<AppDbContext>(opts => 
    opts.UseInMemoryDatabase("ShoppingCartDb"));

var redisConfiguration = builder.Configuration.GetConnectionString("Redis") ?? "localhost:6379";
builder.Services.AddSingleton<IConnectionMultiplexer>(ConnectionMultiplexer.Connect(redisConfiguration));    

builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<ICartRepository, CartRepository>();
builder.Services.AddScoped<CartService>();

var app = builder.Build();

app.UseHttpsRedirection();
app.MapControllers();
app.Run();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
