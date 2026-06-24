using Microsoft.AspNetCore.Mvc;
using WebAPI.Interfaces;
using WebAPI.Models;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class TransactionsController(ITransactionRepository transactionRepository) : ControllerBase
{
    [HttpGet]
    public ActionResult<IReadOnlyList<TransactionItem>> GetAll()
    {
        return Ok(transactionRepository.GetAll());
    }

    [HttpGet("{id:guid}")]
    public ActionResult<TransactionItem> GetById(Guid id)
    {
        var transaction = transactionRepository.GetById(id);
        if (transaction is null)
        {
            return NotFound();
        }

        return Ok(transaction);
    }

    [HttpPost]
    public ActionResult<TransactionItem> Create(TransactionItem transaction)
    {
        var created = transactionRepository.Add(transaction);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:guid}")]
    public IActionResult Update(Guid id, TransactionItem transaction)
    {
        var updated = transactionRepository.Update(id, transaction);
        if (!updated)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public IActionResult Delete(Guid id)
    {
        var deleted = transactionRepository.Delete(id);
        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}
