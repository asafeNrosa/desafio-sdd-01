using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using PasswordGenerator.Api.Data;
using PasswordGenerator.Api.Endpoints;
using PasswordGenerator.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=password-generator.db"));
builder.Services.AddScoped<PasswordGenerator.Api.Services.PasswordGenerator>();
builder.Services.AddScoped<PasswordService>();

var app = builder.Build();

app.MapPasswordEndpoints();

app.Run();

public partial class Program;
