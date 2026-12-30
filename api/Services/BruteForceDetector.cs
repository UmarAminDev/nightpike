using Microsoft.EntityFrameworkCore;
using Nightpike.Api.Data;
using Nightpike.Api.Models;

namespace Nightpike.Api.Services;

public class BruteForceDetector
{
    private const int Threshold = 5;
    private static readonly TimeSpan Window = TimeSpan.FromMinutes(2);

    private readonly AppDbContext _db;

    public BruteForceDetector(AppDbContext db)
    {
        _db = db;
    }

    public async Task CheckAsync(Event ev)
    {
        if (ev.EventType != "ssh_failed_login")
        {
            return;
        }

        var windowStart = ev.OccurredAt - Window;

        var failures = _db.Events.Where(e =>
            e.EventType == "ssh_failed_login" &&
            e.SourceIp == ev.SourceIp &&
            e.OccurredAt >= windowStart &&
            e.OccurredAt <= ev.OccurredAt);

        var count = await failures.CountAsync();

        if (count < Threshold)
        {
            return;
        }

        var alert = await _db.Alerts.FirstOrDefaultAsync(a =>
            a.SourceIp == ev.SourceIp &&
            a.AttackType == "ssh_brute_force" &&
            a.Status == "open");

        if (alert == null)
        {
            alert = new Alert
            {
                AttackType = "ssh_brute_force",
                SourceIp = ev.SourceIp,
                Severity = PickSeverity(count),
                Status = "open",
                EventCount = count,
                FirstSeen = await failures.MinAsync(e => e.OccurredAt),
                LastSeen = ev.OccurredAt,
                CreatedAt = DateTimeOffset.UtcNow
            };
            _db.Alerts.Add(alert);
        }
        else
        {
            alert.EventCount += 1;
            alert.LastSeen = ev.OccurredAt;
            alert.Severity = PickSeverity(alert.EventCount);
        }

        await _db.SaveChangesAsync();
    }

    private static string PickSeverity(int count)
    {
        if (count >= 50)
        {
            return "high";
        }

        if (count >= 20)
        {
            return "medium";
        }

        return "low";
    }

}
