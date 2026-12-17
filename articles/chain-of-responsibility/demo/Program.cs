IExpenseHandler director =
    new ExpenseApprover("Director", 20_000m);

IExpenseHandler departmentManager =
    new ExpenseApprover("Department Manager", 5_000m, director);

IExpenseHandler approvalChain =
    new ExpenseApprover("Team Lead", 1_000m, departmentManager);

var requests = new[]
{
    new ExpenseRequest(1, 800m),
    new ExpenseRequest(2, 3_200m),
    new ExpenseRequest(3, 12_000m),
    new ExpenseRequest(4, 25_000m)
};

foreach (var request in requests)
{
    ApprovalResult result = approvalChain.Handle(request);

    Console.WriteLine(
        $"{request.Id}: {result.Status}, " +
        $"{result.ApprovedBy ?? "No approver"}");
}

public record ExpenseRequest(int Id, decimal Amount);

public enum ApprovalStatus
{
    Approved,
    Unhandled
}

public record ApprovalResult(
    ApprovalStatus Status,
    string? ApprovedBy = null);

public interface IExpenseHandler
{
    ApprovalResult Handle(ExpenseRequest request);
}

public sealed class ExpenseApprover : IExpenseHandler
{
    private readonly string _name;
    private readonly decimal _limit;
    private readonly IExpenseHandler? _next;

    public ExpenseApprover(
        string name,
        decimal limit,
        IExpenseHandler? next = null)
    {
        _name = name;
        _limit = limit;
        _next = next;
    }

    public ApprovalResult Handle(ExpenseRequest request)
    {
        if (request.Amount <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(request.Amount),
                "Amount must be positive.");
        }

        if (request.Amount <= _limit)
        {
            return new ApprovalResult(
                ApprovalStatus.Approved,
                _name);
        }

        if (_next is not null)
        {
            return _next.Handle(request);
        }

        return new ApprovalResult(ApprovalStatus.Unhandled);
    }
}
