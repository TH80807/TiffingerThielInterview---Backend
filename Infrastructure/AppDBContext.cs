using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Net.Http;
using System.ComponentModel.DataAnnotations;
using KlickiBunti.Controllers;
using Infrastructure.Models;

namespace Infrastructure;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<BitcoinRate> BitcoinRates => Set<BitcoinRate>();
}