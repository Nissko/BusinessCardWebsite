using Microsoft.EntityFrameworkCore;
using Services.AuthService.Application.Common.Interfaces;
using Services.AuthService.Domain.Entities;
using Services.AuthService.Infrastructure.Configurations;
using Transactions.Interfaces;

namespace Services.AuthService.Infrastructure
{
    public class AuthDbContext : DbContext, IAuthDbContext, ITransactionalDbContext
    {
        private readonly string _defaultSchema = "bytecode_auth";

        public AuthDbContext(DbContextOptions<AuthDbContext> options)
            : base(options)
        {
        }

        public DbSet<UserEntity> User { get; set; }
        public DbSet<UserRolesEntity>  UserRole { get; set; }
        public DbSet<RefreshTokenEntity> RefreshToken { get; set; }
        public DbSet<AccountActivationEntity> AccountVerification { get; set; }
        public DbSet<FailedLoginAttemptEntity> FailedLoginAttempts { get; set; }
        public DbSet<PasswordResetEntity> PasswordResets { get; set; }
        public DbSet<AuditLogEntity> AuditLogs { get; set; }
        public DbSet<UserSettingEntity> UserSettings { get; set; }

        public void Migrate()
        {
            Database.Migrate();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema(_defaultSchema);

            #region user

            modelBuilder.ApplyConfiguration(new AccountActivationConfiguration());
            modelBuilder.ApplyConfiguration(new AuditLogConfiguration());
            modelBuilder.ApplyConfiguration(new FailedLoginAttemptConfiguration());
            modelBuilder.ApplyConfiguration(new PasswordResetConfiguration());
            modelBuilder.ApplyConfiguration(new RefreshTokenConfiguration());
            modelBuilder.ApplyConfiguration(new UserConfiguration());
            modelBuilder.ApplyConfiguration(new UserRoleConfiguration());
            modelBuilder.ApplyConfiguration(new UserSettingsConfiguration());

            #endregion

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AuthDbContext).Assembly);
        }
    }
}