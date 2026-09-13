using ByteCodePlatform.Application.Application.Extensions;
using ByteCodePlatform.Application.Application.GrpcClients;
using ByteCodePlatform.Application.Common.Interfaces;
using ByteCodePlatform.Application.Common.Interfaces.GrpcClients;
using ByteCodePlatform.Application.Common.Interfaces.Repositories;
using ByteCodePlatform.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Transactions.Interfaces;
using Transactions.Providers;

namespace ByteCodePlatform.Infrastructure.Extensions
{
    public static class ServiceCollectionExtension
    {
        public static IServiceCollection AddCollectionInfrastructure(this IServiceCollection services,
            IConfiguration configuration)
        {
            if (services == null)
                throw new ArgumentNullException(nameof(services));

            services.AddDbContext<ByteCodeCoreDbContext>(options =>
                options.UseNpgsql(
                    configuration.GetConnectionString("PostgreSql"),
                    npgsqlOptions => npgsqlOptions.UseNodaTime()
                ).UseLazyLoadingProxies());
            
            services.AddScoped<IByteCodeCoreDbContext>(sp => 
                sp.GetRequiredService<ByteCodeCoreDbContext>());
        
            services.AddScoped<ITransactionalDbContext>(sp => 
                sp.GetRequiredService<ByteCodeCoreDbContext>());
            
            // Репозитории
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<ICourseRepository, CourseRepository>();
            
            // Клиенты
            services.AddScoped<IAuthGrpcService, AuthServiceGrpcServiceClient>();
            
            // Транзакции
            services.AddTransactionPipeline();
            
            services.AddApplication();

            return services;
        }
    }
}