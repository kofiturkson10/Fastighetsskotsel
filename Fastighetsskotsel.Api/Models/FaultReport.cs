using System.ComponentModel.DataAnnotations;

namespace Fastighetsskotsel.Api.Models;

public class FaultReport
{
    public int Id { get; set; }

    [Required]
    [MaxLength(120)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(2000)]
    public string Description { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? Location { get; set; }    // Address / Apartment

    public FaultStatus Status { get; set; } = FaultStatus.Open;

    [Required]
    public string ReporterId { get; set; } = string.Empty;

    [MaxLength(120)]
    public string? ReporterName { get; set; }

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public DateTimeOffset? UpdatedAt { get; set; }
}
