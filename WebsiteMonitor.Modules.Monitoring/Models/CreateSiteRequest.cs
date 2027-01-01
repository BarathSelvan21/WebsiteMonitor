using System.ComponentModel.DataAnnotations;

namespace WebsiteMonitor.Modules.Monitoring.Models;

public sealed class CreateSiteRequest
{
    [Required]
    public string Url { get; set; } = string.Empty;

    [Range(30, 86400)]
    public int IntervalSeconds { get; set; } = 60;
}
