using EstiMateDB.Data;
using EstiMateDB.Mappers;
using EstiMateDB.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using System.Text.Json.Serialization;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<EstiMateDB.Data.EstiMateDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("EstiMateDBContext") ?? throw new InvalidOperationException("Connection string 'EstiMateDBContext' not found.")));

// Add services
builder.Services.AddScoped<ProjectService>();
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<BidService>();
builder.Services.AddScoped<ContractService>();

// Add mappers
builder.Services.AddScoped<UserMapper>();
builder.Services.AddScoped<ProjectMapper>();
builder.Services.AddScoped<BidMapper>();
builder.Services.AddScoped<ContractMapper>();

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // Handle potential reference loops
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    });

builder.Services.AddCors(options =>
{
    options.AddPolicy(name: "AllowReactApp",
        builder =>
        {
            builder.WithOrigins("http://localhost:5173", "https://localhost:5175")
                   .AllowAnyHeader()
                   .AllowAnyMethod();
        });
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowReactApp");

app.UseAuthorization();

app.MapControllers();

app.Run();
