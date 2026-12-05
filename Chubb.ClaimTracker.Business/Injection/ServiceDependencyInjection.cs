using Chubb.ClaimTracker.Business.Interfaces;
using Chubb.ClaimTracker.Business.Services;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chubb.ClaimTracker.Business.Injection
{
    public static class ServiceDependencyInjection
    {
        public static IServiceCollection AddBusinessServices(
            this IServiceCollection services)
        {
            services.AddScoped<IClaimService, ClaimService>();

            return services;
        }
    }
}
