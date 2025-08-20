
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Infrastructure;

namespace KlickiBunti.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BitcoinRatesController : ControllerBase
{
    private readonly AppDbContext _db;
    public BitcoinRatesController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetBitcoinRates()
    {
        var rates = await _db.BitcoinRates.OrderBy(r => r.Id).ToListAsync();
        return Ok(rates);
    }
}
