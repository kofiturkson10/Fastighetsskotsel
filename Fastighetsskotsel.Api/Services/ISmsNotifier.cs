using Fastighetsskotsel.Api.Models;

namespace Fastighetsskotsel.Api.Services;

public interface ISmsNotifier
{
    Task NotifyNewFaultReportAsync(FaultReport report);
}
