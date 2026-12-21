using System.ComponentModel.DataAnnotations.Schema;
using System.Net;

namespace Nightpike.Api.Models;

[Table("alerts")]
public class Alert
{
    [Column("id")]
    public long Id { get; set; }

    [Column("attack_type")]
    public string AttackType { get; set; } = "";

    [Column("source_ip")]
    public IPAddress SourceIp { get; set; } = IPAddress.None;

    [Column("severity")]
    public string Severity { get; set; } = "";

    [Column("status")]
    public string Status { get; set; } = "";
    
    [Column("first_seen")]
    public DateTimeOffset FirstSeen { get; set; }

    [Column("last_seen")]
    public DateTimeOffset LastSeen { get; set; }

    [Column("event_count")]
    public int EventCount { get; set; }

    [Column("created_at")]
    public DateTimeOffset CreatedAt { get; set; }
}