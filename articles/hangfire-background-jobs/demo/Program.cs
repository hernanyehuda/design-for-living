// Call the job locally without running a scheduler or database.
await new ReportJob(new ConsoleReport()).RunAsync(Guid.NewGuid());

public interface IReportGenerator
{
    Task GenerateAndStoreAsync(Guid reportId);
}

sealed class ConsoleReport : IReportGenerator
{
    public Task GenerateAndStoreAsync(Guid reportId)
    {
        Console.WriteLine($"Simulated report: {reportId}");
        return Task.CompletedTask;
    }
}

public class ReportJob
{
    private readonly IReportGenerator _reportGenerator;

    public ReportJob(IReportGenerator reportGenerator)
    {
        _reportGenerator = reportGenerator;
    }

    public async Task RunAsync(Guid reportId)
    {
        await _reportGenerator.GenerateAndStoreAsync(reportId);
    }
}
