using Bank.Transaction.Api.Application.Database;
using Bank.Transaction.Api.Persistence.Database;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<DatabaseService>(options =>
{
    options.UseSqlServer(builder.Configuration["TRANSACTIONSQLDBCONSTR"]);
});
builder.Services.AddScoped<IDatabaseService, DatabaseService>();


var app = builder.Build();

// Configure the HTTP request pipeline.

app.MapGet("/transaction", async ([FromServices] IDatabaseService _databaseService) =>
{
    var data = await _databaseService.Transaction.ToListAsync();
    return data;
});

app.Run();