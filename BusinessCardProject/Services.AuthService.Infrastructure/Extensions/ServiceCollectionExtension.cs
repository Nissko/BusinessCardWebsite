using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Services.AuthService.Application.Application.Extensions;
using Services.AuthService.Application.Application.GrpcClients;
using Services.AuthService.Application.Common.Interfaces;
using Services.AuthService.Application.Common.Interfaces.GrpcClients;
using Services.AuthService.Infrastructure.Repositories;
using Transactions.Interfaces;
using Transactions.Providers;

namespace Services.AuthService.Infrastructure.Extensions
{
    public static class ServiceCollectionExtension
    {
        public static IServiceCollection AddCollectionInfrastructure(this IServiceCollection services,
            IConfiguration configuration)
        {
            if (services == null)
                throw new ArgumentNullException(nameof(services));

            services.AddDbContext<AuthDbContext>(options =>
                options.UseNpgsql(
                    configuration.GetConnectionString("PostgreSql"),
                    npgsqlOptions => npgsqlOptions.UseNodaTime()
                ).UseLazyLoadingProxies());
            
            services.AddScoped<IAuthDbContext>(sp => 
                sp.GetRequiredService<AuthDbContext>());
        
            services.AddScoped<ITransactionalDbContext>(sp => 
                sp.GetRequiredService<AuthDbContext>());

            //Репозитории
            services.AddScoped<IAccountVerificationRepository, AccountVerificationRepository>();
            services.AddScoped<IAuditLogRepository, AuditLogRepository>();
            services.AddScoped<IFailedLoginAttemptRepository, FailedLoginAttemptRepository>();
            services.AddScoped<IPasswordResetRepository, PasswordResetRepository>();
            services.AddScoped<IRefreshToken, RefreshTokenRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IUserSettingsRepository, UserSettingsRepository>();
            
            //Клиенты
            services.AddScoped<ICoreGrpcServiceClient, CoreGrpcServiceClient>();
            services.AddScoped<IMailServiceGrpcServiceClient, MailServiceGrpcServiceClient>();

            // Транзакции
            services.AddTransactionPipeline();
            
            services.AddApplication();

            return services;
        }
    }
}