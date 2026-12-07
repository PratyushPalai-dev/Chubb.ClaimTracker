
using Chubb.ClaimTracker.API.BackgroundServices;
using Chubb.ClaimTracker.API.GlobalExceptionHandler;
using Chubb.ClaimTracker.Business.Injection;
using Chubb.ClaimTracker.DataAccess.injection;
using Microsoft.EntityFrameworkCore;

namespace Chubb.ClaimTracker.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")?? throw new InvalidOperationException(
             "DefaultConnection is not configured.");
            builder.Services.AddDataAccessServices(connectionString);
            builder.Services.AddBusinessServices(builder.Configuration);
            builder.Services.AddExceptionHandler<GlobalException>();
            builder.Services.AddProblemDetails();
            builder.Services.AddHostedService<NotificationBackgroundService>();
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AngularClient", policy =>
                {
                    policy.WithOrigins("http://localhost:4200")
                          .AllowAnyHeader()
                          .AllowAnyMethod();
                });
            });
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }
            app.UseExceptionHandler();
            app.UseHttpsRedirection();
            app.UseRouting();
            app.UseCors("AngularClient");
            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
