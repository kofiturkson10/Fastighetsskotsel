using System.ComponentModel.DataAnnotations;
using Fastighetsskotsel.Api.Models;

namespace Fastighetsskotsel.Api.Dtos;

// Indata vid skapande – klienten får BARA styra dessa fält
public record CreateFaultReportDto(
    [Required, MaxLength(120)] string Title,
    [Required, MaxLength(2000)] string Description,
    [MaxLength(200)] string? Location);

// Indata vid uppdatering
public record UpdateFaultReportDto(
    [Required, MaxLength(120)] string Title,
    [Required, MaxLength(2000)] string Description,
    [MaxLength(200)] string Location,
    [Required] FaultStatus Status);

// Utdata – returnerar till klienten
public record FaultReportDto(
    int Id,
    string Title,
    string Description,
    string? Location,
    FaultStatus Status,
    string ReporterId,
    string? ReporterName,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt);
