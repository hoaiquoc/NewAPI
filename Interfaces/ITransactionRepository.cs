using WebAPI.Models;

namespace WebAPI.Interfaces;

public interface ITransactionRepository
{
    IReadOnlyList<TransactionItem> GetAll();

    TransactionItem? GetById(Guid id);

    TransactionItem Add(TransactionItem transaction);

    bool Update(Guid id, TransactionItem transaction);

    bool Delete(Guid id);
}
