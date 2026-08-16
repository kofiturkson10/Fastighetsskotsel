using Fastighetsskotsel.Api.Data;
using Fastighetsskotsel.Api.Dtos;
using Fastighetsskotsel.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Fastighetsskotsel.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class FaultReportsController : ControllerBase
{
    private readonly AppDbContext _db;

    public FaultReportsController(AppDbContext db)
    {
        _db = db;
    }

    // Temporär platshållare tills vi hämtar oid-claimen i steg 6
    private const string TempReporterId = "local-dev-user";


    // POST: api/faultreports
    [HttpPost]
    public async Task<ActionResult<FaultReportDto>> Create(CreateFaultReportDto dto)
    {
        var report = new FaultReport
        {
            Title = dto.Title,
            Description = dto.Description,
            Location = dto.Location,
            Status = FaultStatus.Open,
            ReporterId = TempReporterId,   // ← ersätts av oid-claimen i steg 6
            ReporterName = "Local Dev",
            CreatedAt = DateTimeOffset.UtcNow
        };

        _db.FaultReports.Add(report);
        await _db.SaveChangesAsync();

        // Returnerar 201 Created med en Location-header till den nya resursen
        return CreatedAtAction(nameof(GetById), new { id = report.Id }, ToDto(report));
    }


    [HttpGet]
    public async Task<ActionResult<IEnumerable<FaultReportDto>>> GetAll()
    {
        var reports = await _db.FaultReports
            .OrderByDescending(f => f.CreatedAt)
            .ToListAsync();

        return Ok(reports.Select(ToDto));
    }


    // GET: api/faultreports
    [HttpGet("{id:int}")]
    public async Task<ActionResult<FaultReportDto>> GetById(int id)
    {
        var report = await _db.FaultReports.FindAsync(id);
        if (report is null)
            return NotFound();

        return Ok(ToDto(report));
    }


    // PUT: api/faultreports/5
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
