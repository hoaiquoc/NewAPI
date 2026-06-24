namespace WebAPI.Models;

public sealed class TransactionItem
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Title { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public string Type { get; set; } = "Expense";

    public DateTime TransactionDate { get; set; } = DateTime.UtcNow;

    public string? Note { get; set; }
}
