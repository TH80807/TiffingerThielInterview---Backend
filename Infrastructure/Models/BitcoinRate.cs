using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Net.Http;
using System.ComponentModel.DataAnnotations;
using KlickiBunti.Controllers;
using Infrastructure.Models;
using Infrastructure;

namespace Infrastructure.Models;

public class BitcoinRate
{
    [Key]
    public int Id { get; set; }
    public string Code { get; set; }
    public string Name { get; set; }
    public string Unit { get; set; }
    public decimal Value { get; set; }
    public string Type { get; set; }
}
