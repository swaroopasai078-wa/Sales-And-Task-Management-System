using Microsoft.EntityFrameworkCore;
using SalesAndTasksManagement.API.Data;
using SalesAndTasksManagement.API.Repositories.Interfaces;
using SalesAndTasksManagement.API.Repositories.Implementations;
using SalesAndTasksManagement.API.Services.Interfaces;
using SalesAndTasksManagement.API.Services.Implementations;

var builder = WebApplication.CreateBuilder(args);

// DB
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Mongo
builder.Services.AddSingleton<MongoDbService>();

// Repository
builder.Services.AddScoped<ISaleRepository, SaleRepository>();

// Service
builder.Services.AddScoped<ISaleService, SaleService>();

builder.Services.AddControllers();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();