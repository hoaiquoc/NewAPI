using WebAPI.Interfaces;
using WebAPI.Models;

namespace WebAPI.Repositories;

public sealed class TransactionRepository : ITransactionRepository
{
    private readonly List<TransactionItem> _transactions =
    [
        new()
        {
            Title = "An sang",
            Amount = 45000,
            Type = "Expense",
            TransactionDate = DateTime.UtcNow.Date,
            Note = "Banh mi va ca phe"
        },
        new()
        {
            Title = "Luong thang",
            Amount = 15000000,
            Type = "Income",
            TransactionDate = DateTime.UtcNow.Date.AddDays(-1),
            Note = "Chuyen khoan"
        }
    ];

    public IReadOnlyList<TransactionItem> GetAll()
    {
        return _transactions
            .OrderByDescending(x => x.TransactionDate)
            .ToList();
    }

    public TransactionItem? GetById(Guid id)
    {
        return _transactions.FirstOrDefault(x => x.Id == id);
    }

    public TransactionItem Add(TransactionItem transaction)
    {
        transaction.Id = Guid.NewGuid();
        _transactions.Add(transaction);
        return transaction;
    }

    public bool Update(Guid id, TransactionItem transaction)
    {
        var existing = _transactions.FirstOrDefault(x => x.Id == id);
        if (existing is null)
        {
            return false;
        }

        existing.Title = transaction.Title;
        existing.Amount = transaction.Amount;
        existing.Type = transaction.Type;
        existing.TransactionDate = transaction.TransactionDate;
        existing.Note = transaction.Note;
        return true;
    }

    public bool Delete(Guid id)
    {
        var existing = _transactions.FirstOrDefault(x => x.Id == id);
        if (existing is null)
        {
            return false;
        }

        _transactions.Remove(existing);
        return true;
    }
}
