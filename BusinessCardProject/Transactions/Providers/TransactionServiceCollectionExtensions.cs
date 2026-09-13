using Microsoft.Extensions.DependencyInjection;
using MediatR;

namespace Transactions.Providers
{
    public static class TransactionServiceCollectionExtensions
    {
        /// <summary>
        /// Добавление транзакционного пайплайна
        /// </summary>
        public static IServiceCollection AddTransactionPipeline(this IServiceCollection services)
        {
            services.AddScoped(typeof(IPipelineBehavior<,>), typeof(TransactionPipelineBehavior<,>));
            return services;
        }
    }
}