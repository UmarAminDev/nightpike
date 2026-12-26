namespace Nightpike.Api.Models;

public record AlertResponse(
    long Id,
    string AttackType,
    string SourceIp,
    string Severity,
    string Status,
    DateTimeOffset FirstSeen,
    DateTimeOffset LastSeen,
    int EventCount,
    DateTimeOffset CreatedAt);