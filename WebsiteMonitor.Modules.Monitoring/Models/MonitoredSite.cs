using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace WebsiteMonitor.Modules.Monitoring.Models;

public sealed class MonitoredSite
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = ObjectId.GenerateNewId().ToString();
    public string Url { get; set; } = string.Empty;
    public int IntervalSeconds { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? LastCheckedAtUtc { get; set; }
    public bool? IsUp { get; set; }
    public long? ResponseTimeMs { get; set; }
}
