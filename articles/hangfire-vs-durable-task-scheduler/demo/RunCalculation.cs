using Microsoft.DurableTask;

public record CalculationKey(Guid TenantId, Guid OperationId);

public enum Outcome
{
    Completed,
    InsufficientCredit,
    IndexUnavailable
}

public class RunCalculation :
    TaskOrchestrator<CalculationKey, Outcome>
{
    public override async Task<Outcome> RunAsync(
        TaskOrchestrationContext context,
        CalculationKey key)
    {
        var retry = TaskOptions.FromRetryPolicy(
            new RetryPolicy(
                maxNumberOfAttempts: 3,
                firstRetryInterval: TimeSpan.FromSeconds(5)));

        bool reserved = await context.CallActivityAsync<bool>(
            "ReserveCredit", key, retry);

        if (!reserved)
            return Outcome.InsufficientCredit;

        bool calculated = await context.CallActivityAsync<bool>(
            "CalculateAndSave", key, retry);

        if (!calculated)
        {
            await context.CallActivityAsync(
                "ReleaseCredit", key, retry);

            return Outcome.IndexUnavailable;
        }

        await context.CallActivityAsync(
            "CommitCharge", key, retry);

        return Outcome.Completed;
    }
}
