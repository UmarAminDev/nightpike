using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nightpike.Api.Data;
using Nightpike.Api.Models;

namespace Nightpike.Api.Controllers;

[ApiController]
[Route("api/alerts")]
public class AlertsController : ControllerBase
{
    private readonly AppDbContext _db;

    public AlertsController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var alerts = await _db.Alerts
            .OrderByDescending(a => a.LastSeen)
            .ToListAsync();

        var response = alerts.Select(a => new AlertResponse(
            a.Id,
            a.AttackType,
            a.SourceIp.ToString(),
            a.Severity,
            a.Status,
            a.FirstSeen,
            a.LastSeen,
            a.EventCount,
            a.CreatedAt));

        return Ok(response);
    }

    [HttpPatch("{id}/resolve")]
    public async Task<IActionResult> Resolve(long id)
    {
        var alert = await _db.Alerts.FindAsync(id);
        if (alert is null)
        {
            return NotFound();
        }

        alert.Status = "resolved";
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
