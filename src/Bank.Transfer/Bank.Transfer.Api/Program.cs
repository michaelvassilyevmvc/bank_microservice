using Bank.Transfer.Api.Application.Database;
using Bank.Transfer.Api.Persistence.Database;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<DatabaseService>(options =>
{
    options.UseSqlServer(builder.Configuration["TRANSFERSQLDBCONSTR"]);
});

builder.Services.AddScoped<IDatabaseService, DatabaseService>();

var app = builder.Build();

// Configure the HTTP request pipeline.

app.MapGet("/transfer", async ([FromServices] IDatabaseService _databaseService) =>
{
    var data = await _databaseService.Transfer.ToListAsync();
    return data;
});

app.Run();