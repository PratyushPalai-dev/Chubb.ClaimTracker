using Chubb.ClaimTracker.DataAccess.Context;
using Chubb.ClaimTracker.DataAccess.Interfaces;
using Chubb.ClaimTracker.DataAccess.Repositories;
using Chubb.ClaimTracker.DataAccess.UnitOfWork;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Chubb.ClaimTracker.DataAccess.injection
{
    public static class DependencyInjectionRegister
    {
        public static IServiceCollection AddDataAccessServices(
            this IServiceCollection services,
            string connectionString)
        {
            // Database Registration
            services.AddDbContext<ClaimDbContext>(options =>
                options.UseSqlServer(connectionString));

            // Repository Registration
            services.AddScoped<IClaimRepository,
                ClaimRepository>();

            services.AddScoped<IClaimStatusHistoryRepository,
                ClaimStatusHistoryRepository>();

            services.AddScoped<INotificationRepository,
                NotificationRepository>();

            // Unit of Work Registration
            services.AddScoped<IUnitOfWork, UnitOfWork.UnitOfWork>();
            services.AddScoped<IVendorMessageReceiptRepository,
                   VendorMessageReceiptRepository>();

            return services;
        }
    }
}