using Chubb.ClaimTracker.Business.Clients;
using Chubb.ClaimTracker.Business.Interfaces;
using Chubb.ClaimTracker.Business.Options;
using Chubb.ClaimTracker.Business.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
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
            this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IClaimService, ClaimService>();
            services.AddScoped<IMessagingVendorStubService,
                   MessagingVendorStubService>();
            services.AddSingleton<IVendorRateLimiter, VendorRateLimiter>();
            services.AddOptions<MessagingVendorOptions>()
    .Bind(configuration.GetSection(
        MessagingVendorOptions.SectionName))
    .Validate(options =>
        Uri.TryCreate(
            options.BaseUrl,
            UriKind.Absolute,
            out var uri) &&
        (uri.Scheme == Uri.UriSchemeHttp ||
         uri.Scheme == Uri.UriSchemeHttps) &&
        options.BaseUrl.EndsWith("/") &&
        options.TimeoutSeconds > 0,
        "Invalid messaging vendor configuration.")
    .ValidateOnStart();

            services.AddHttpClient<IMessagingVendor, MessagingVendorClient>(
                (serviceProvider, client) =>
                {
                    var options = serviceProvider
                        .GetRequiredService<IOptions<MessagingVendorOptions>>()
                        .Value;

                    client.BaseAddress = new Uri(options.BaseUrl);

                    client.Timeout =
                        TimeSpan.FromSeconds(options.TimeoutSeconds);
                });
            services.AddOptions<NotificationProcessingOptions>()
    .Bind(configuration.GetSection(
        NotificationProcessingOptions.SectionName))
    .Validate(options =>
        options.BatchSize > 0 &&
        options.PollingIntervalSeconds > 0 &&
        options.InitialRetryDelaySeconds > 0 &&
        options.MaxRetryDelaySeconds >=
            options.InitialRetryDelaySeconds &&
        options.MaxRetryWindowHours > 0 &&
        options.MaxRetryWindowHours <= 23,
        "Invalid notification processing configuration.")
    .ValidateOnStart();
            services.AddSingleton<INotificationRetryPolicy,
                      NotificationRetryPolicy>();
            services.AddScoped<INotificationProcessingService,
                   NotificationProcessingService>();

            return services;
        }
    }
}
