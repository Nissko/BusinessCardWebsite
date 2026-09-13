using Microsoft.EntityFrameworkCore.Infrastructure;

namespace Transactions.Interfaces
{
    /// <summary>
    /// Пометка DbContext(-а) для исп. в транзакции
    /// </summary>
    public interface ITransactionalDbContext
    {
        DatabaseFacade Database { get; }
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}