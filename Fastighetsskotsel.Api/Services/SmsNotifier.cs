using Fastighetsskotsel.Api.Models;

namespace Fastighetsskotsel.Api.Services;

public class SmsNotifier : ISmsNotifier
{
    private readonly IConfiguration _config;
    private readonly ILogger<SmsNotifier> _logger;

    public SmsNotifier(IConfiguration config, ILogger<SmsNotifier> logger)
    {
        _config = config;
        _logger = logger;
    }

    public Task NotifyNewFaultReportAsync(FaultReport report)
    {
        var apiKey = _config["SmsApiKey"];

        if (string.IsNullOrWhiteSpace(apiKey))
        {
            _logger.LogWarning("SmsApiKey saknas – kan inte skicka SMS-notifiering.");
            return Task.CompletedTask;
        }

        _logger.LogInformation(
            "SMS till fastighetsskötaren: ny felanmälan \"{Title}\" (id {Id}) på {Location}. " +
            "API-nyckel hämtad (längd {KeyLength}).",
            report.Title, report.Id, report.Location, apiKey.Length);

        return Task.CompletedTask;

    }
}