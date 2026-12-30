using System.Net;
using Microsoft.EntityFrameworkCore;
using Nightpike.Api.Data;
using Nightpike.Api.Models;
using Nightpike.Api.Services;

namespace Nightpike.Api.Tests;

public class BruteForceDetectorTests
{
    private static AppDbContext CreateDb()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }

    private static Event FailedLogin(DateTimeOffset time)
    {
        return new Event
        {
            EventType = "ssh_failed_login",
            SourceIp = IPAddress.Parse("45.83.64.12"),
            OccurredAt = time
        };
    }

    [Fact]
    public async Task Five_failed_logins_create_one_alert()
    {
        var db = CreateDb();
        var detector = new BruteForceDetector(db);
        var start = DateTimeOffset.UtcNow;

        // Act
        for (var i = 0; i < 5; i++)
        {
            var ev = FailedLogin(start.AddSeconds(i * 3));
            db.Events.Add(ev);
            await db.SaveChangesAsync();
            await detector.CheckAsync(ev);
        }

        // Assert
        var alerts = await db.Alerts.ToListAsync();
        var alert = Assert.Single(alerts);
        Assert.Equal(5, alert.EventCount);
    }




    [Fact]
    public async Task One_failed_login_no_alert()
    {
        var db = CreateDb();
        var detector = new BruteForceDetector(db);
        var start = DateTimeOffset.UtcNow;

        // Act
        var ev = FailedLogin(start);
        db.Events.Add(ev);
        await db.SaveChangesAsync();
        await detector.CheckAsync(ev);


        // Assert
        var alerts = await db.Alerts.ToListAsync();
        Assert.Empty(alerts);
    }



    [Fact]
    public async Task Sixth_login_updates_count()
    {
        var db = CreateDb();
        var detector = new BruteForceDetector(db);
        var start = DateTimeOffset.UtcNow;

        // Act
        for (var i = 0; i < 6; i++)
        {
            var ev = FailedLogin(start.AddSeconds(i * 3));
            db.Events.Add(ev);
            await db.SaveChangesAsync();
            await detector.CheckAsync(ev);
        }

        // Assert
        var alerts = await db.Alerts.ToListAsync();
        var alert = Assert.Single(alerts);
        Assert.Equal(6, alert.EventCount);
    }

    [Fact]
    public async Task Twenty_failed_logins_are_medium()
    {
        var db = CreateDb();
        var detector = new BruteForceDetector(db);
        var start = DateTimeOffset.UtcNow;

        for (var i = 0; i < 20; i++)
        {
            var ev = FailedLogin(start.AddSeconds(i * 3));
            db.Events.Add(ev);
            await db.SaveChangesAsync();
            await detector.CheckAsync(ev);
        }

        var alert = Assert.Single(await db.Alerts.ToListAsync());
        Assert.Equal("medium", alert.Severity);
    }

}