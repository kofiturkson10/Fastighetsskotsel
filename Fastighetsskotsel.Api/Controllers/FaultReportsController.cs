using Fastighetsskotsel.Api.Data;
using Fastighetsskotsel.Api.Dtos;
using Fastighetsskotsel.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Fastighetsskotsel.Api.Services;

namespace Fastighetsskotsel.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class FaultReportsController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly ISmsNotifier _smsNotifier;

    public FaultReportsController(AppDbContext db, ISmsNotifier smsNotifier)
    {
        _db = db;
        _smsNotifier = smsNotifier;
    }


    [Authorize(Roles = "Reporter,PropertyManager")]
    [HttpPost]
    public async Task<ActionResult<FaultReportDto>> Create(CreateFaultReportDto dto)
    {
        var reporterId = User.FindFirstValue("oid");
        var reporterName = User.FindFirstValue("oid");

        if (string.IsNullOrEmpty(reporterId))
            return Forbid();

        var report = new FaultReport
        {
            Title = dto.Title,
            Description = dto.Description,
            Location = dto.Location,
            Status = FaultStatus.Open,
            ReporterId = reporterId,
            ReporterName = reporterName ?? "Unknown",
            CreatedAt = DateTimeOffset.UtcNow
        };

        _db.FaultReports.Add(report);
        await _db.SaveChangesAsync();
        await _smsNotifier.NotifyNewFaultReportAsync(report);

        // Returnerar 201 Created med en Location-header till den nya resursen
        return CreatedAtAction(nameof(GetById), new { id = report.Id }, ToDto(report));
    }

    // GET: 
    [Authorize(Roles = "Reporter,PropertyManager")]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<FaultReportDto>>> GetAll()
    {
        var query = _db.FaultReports.AsQueryable();

        if (User.IsInRole("Reporter") &&
            !User.IsInRole("PropertyManager"))
        {
            var reporterId = User.FindFirstValue("oid");

            if (string.IsNullOrEmpty(reporterId))
                return Forbid();

            query = query.Where(f => f.ReporterId == reporterId);
        }

        var reports = await query
            .OrderByDescending(f => f.CreatedAt)
            .ToListAsync();

        return Ok(reports.Select(ToDto));
    }


    // GET: api/faultreports/1
    [Authorize(Roles = "Reporter,PropertyManager")]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<FaultReportDto>> GetById(int id)
    {

        var report = await _db.FaultReports.FindAsync(id);

        if (report is null)
            return NotFound();

        if (User.IsInRole("Reporter") &&
        !User.IsInRole("Property Manager"))

        {
            var reporterId = User.FindFirstValue("oid");

            if (string.IsNullOrEmpty(reporterId))
                return Forbid();

            if (report.ReporterId != reporterId)
                return NotFound();
        }

        return Ok(ToDto(report));
    }


    // PUT: api/faultreports/5
    [Authorize(Roles = "PropertyManager")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateFaultReportDto dto)
    {
        var report = await _db.FaultReports.FindAsync(id);
        if (report is null)
            return NotFound();

        report.Title = dto.Title;
        report.Description = dto.Description;
        report.Location = dto.Location;
        report.Status = dto.Status;
        report.UpdatedAt = DateTimeOffset.UtcNow;

        await _db.SaveChangesAsync();
        return NoContent();    //204
    }

    // DELETE: api/faultreports/5
    [Authorize(Roles = "PropertyManager")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var report = await _db.FaultReports.FindAsync(id);
        if (report is null)
            return NotFound();

        _db.FaultReports.Remove(report);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    private static FaultReportDto ToDto(FaultReport f) =>
        new(f.Id, f.Title, f.Description, f.Location, f.Status,
            f.ReporterId, f.ReporterName, f.CreatedAt, f.UpdatedAt);
}
