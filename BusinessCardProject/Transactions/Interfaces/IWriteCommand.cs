namespace Transactions.Interfaces
{
    /// <summary>
    /// Пометка Command для исп. в транзакции
    /// </summary>
    public interface IWriteCommand<out TResponse> { }
}