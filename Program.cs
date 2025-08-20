using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Net.Http;
using System.ComponentModel.DataAnnotations;
using KlickiBunti.Controllers;
using Infrastructure.Models;
using Infrastructure;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite($"Data Source=bitcoinrates.db"));
builder.Services.AddControllers();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseCors("AllowAll");

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();

    // If DB empty, fetch from CoinGecko and save 10 rates
    if (!db.BitcoinRates.Any())
    {
        try
        {
            using var http = new HttpClient();
            var resp = await http.GetStringAsync("https://api.coingecko.com/api/v3/exchange_rates");
            using var doc = JsonDocument.Parse(resp);
            var root = doc.RootElement;
            if (root.TryGetProperty("rates", out var rates))
            {
                int saved = 0;
                foreach (var prop in rates.EnumerateObject())
                {
                    if (saved >= 10) break;
                    var rateObj = prop.Value;
                    var name = rateObj.GetProperty("name").GetString();
                    var unit = rateObj.GetProperty("unit").GetString();
                    var value = rateObj.GetProperty("value").GetDecimal();
                    var type = rateObj.GetProperty("type").GetString();

                    var entity = new BitcoinRate
                    {
                        Code = prop.Name,
                        Name = name,
                        Unit = unit,
                        Value = value,
                        Type = type
                    };
                    db.BitcoinRates.Add(entity);
                    saved++;
                }
                await db.SaveChangesAsync();
            }
        }
        catch (Exception ex)
        {
            // on startup failure, continue but write to console
            Console.WriteLine("Failed to fetch initial rates: " + ex.Message);
        }
    }
}

// Map controllers
app.MapControllers();

app.Run();
