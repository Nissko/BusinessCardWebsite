using MediatR;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging;
using Transactions.Interfaces;

namespace Transactions.Providers
{
    public class TransactionPipelineBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
        where TRequest : IRequest<TResponse>
    {
        private readonly ILogger<TransactionPipelineBehavior<TRequest, TResponse>> _logger;
        private readonly IEnumerable<ITransactionalDbContext> _dbContexts;

        public TransactionPipelineBehavior(
            ILogger<TransactionPipelineBehavior<TRequest, TResponse>> logger,
            IEnumerable<ITransactionalDbContext> dbContexts)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _dbContexts = dbContexts ?? throw new ArgumentNullException(nameof(dbContexts));
        }

        public async Task<TResponse> Handle(TRequest? request, RequestHandlerDelegate<TResponse> next,
            CancellationToken cancellationToken = default)
        {
            var requestType = request!.GetType();
            var isWriteCommand = requestType.GetInterfaces()
                .Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IWriteCommand<>));

            if (!isWriteCommand)
            {
                return await next();
            }

            _logger.LogInformation("Начало транзакции для команды: {CommandName}", typeof(TRequest).Name);

            var transactions = new List<IDbContextTransaction>();

            try
            {
                foreach (var dbContext in _dbContexts)
                {
                    var tx = await dbContext.Database.BeginTransactionAsync(cancellationToken);
                    transactions.Add(tx);
                }

                var response = await next();

                foreach (var dbContext in _dbContexts)
                {
                    try
                    {
                        var howSaveChanges = await dbContext.SaveChangesAsync(cancellationToken);
                        _logger.LogInformation(
                            "DbContext {DbContextName} сохранил {ChangesCount} изменений",
                            dbContext.GetType().Name, howSaveChanges);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex,
                            "Не удалось сохранить изменения для DbContext {DbContextName}",
                            dbContext.GetType().Name);

                        throw;
                    }
                }

                foreach (var tx in transactions)
                {
                    await tx.CommitAsync(cancellationToken);
                }

                _logger.LogInformation(
                    "Транзакция завершена успешно для команды: {CommandName}, тип ответа: {ResponseType}",
                    typeof(TRequest).Name, typeof(TResponse).Name);

                return response;
            }
            catch (OperationCanceledException)
            {
                foreach (var tx in transactions)
                {
                    try
                    {
                        await tx.RollbackAsync(cancellationToken);
                    }
                    catch
                    {
                        // ignored
                    }
                }

                throw;
            }
            catch (Exception ex)
            {
                foreach (var tx in transactions)
                {
                    try
                    {
                        await tx.RollbackAsync(cancellationToken);
                    }
                    catch
                    {
                        // ignored
                    }
                }

                _logger.LogError(ex, "Выполнен откат транзакции для команды: {CommandName}",
                    typeof(TRequest).Name);
                throw;
            }
        }
    }
}