using System.Net;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nightpike.Api.Data;
using Nightpike.Api.Models;
using Nightpike.Api.Services;
using Npgsql;

namespace Nightpike.Api.Controllers;

[ApiController]
[Route("api/events")]
public class EventsController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly BruteForceDetector _detector;

    public EventsController(AppDbContext db, BruteForceDetector detector)
    {
        _db = db;
        _detector = detector;
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateEventRequest request)
    {
        if (!IPAddress.TryParse(request.SourceIp, out var ip))
        {
            return BadRequest(new { error = "Invalid source IP address." });
        }

        var ev = new Event
        {
            OccurredAt = request.OccurredAt.ToUniversalTime(),
            ReceivedAt = DateTimeOffset.UtcNow,
            EventType = request.EventType,
            Username = request.Username,
            SourceIp = ip,
            InvalidUser = request.InvalidUser,
            Host = request.Host,
            RawLine = request.RawLine
        };

        _db.Events.Add(ev);
        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException
        {
            SqlState: PostgresErrorCodes.UniqueViolation
        })
        {
            return Ok();
        }
        await _detector.CheckAsync(ev);

        return Created($"/api/events/{ev.Id}", new { id = ev.Id });
    }
}
