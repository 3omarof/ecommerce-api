using Hangfire;
using Newtonsoft.Json;
using Serilog;
using Talabat.core.Settings;
using Talabat.Services.Auth;
using TalabatAPI.Extensions;

namespace TalabatAPI
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var configuration = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json")
                .Build();

            Log.Logger = new LoggerConfiguration()
                .ReadFrom.Configuration(configuration)
                .CreateLogger();

            try
            {
                Log.Information("Talabat API starting up.");

                var builder = WebApplication.CreateBuilder(args);
                builder.Services
     .AddControllers()
     .AddNewtonsoftJson(options =>
     {
         options.SerializerSettings.NullValueHandling = NullValueHandling.Ignore;
         options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
         options.SerializerSettings.Formatting = Formatting.Indented;
     });
                builder.Host.UseSerilog();

                builder.Services.AddDbContexts(builder.Configuration);
                builder.Services.AddDistributedMemoryCache();
                builder.Services.AddRedisService(builder.Configuration);
                builder.Services.AddHangfireService(builder.Configuration);

                builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection(JwtOptions.SectionName));
                builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection(EmailSettings.SectionName));

                builder.Services.AddIdentityServices(builder.Configuration);
                builder.Services.AddApplicationServices(builder.Configuration);
                builder.Services.AddFluentValidationServices();
                builder.Services.AddSwaggerServices();

                builder.Services.AddSignalR();

                builder.Services.AddCors(options =>
                {
                    options.AddPolicy("AllowAll", policy =>
                        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
                });

                var app = builder.Build();

                await app.SeedDatabaseAsync();

                app.UseSwagger();
                app.UseSwaggerUI();

                app.UseGlobalExceptionMiddleware();

                app.UseHttpsRedirection();
                app.UseStatusCodePagesWithRedirects("/errors/{0}");
                app.UseStaticFiles();
                app.UseRouting();
                app.UseCors("AllowAll");
                app.UseAuthentication();
                app.UseJwtAuthenticationMiddleware();
                app.UseAuthorization();
                app.UseSerilogRequestLogging();
                app.MapControllers();
                app.MapHub<TalabatAPI.Hubs.ChatHub>("/chat-hub");
                app.UseHangfireDashboard("/hangfire");

                ConfigureJobs();

                app.Run();
            }
            catch (Exception ex)
            {
                Log.Fatal(ex, "Talabat API terminated unexpectedly.");
            }
            finally
            {
                Log.CloseAndFlush();
            }
        }

        private static void ConfigureJobs()
        {
            RecurringJob.AddOrUpdate<TalabatAPI.Jobs.DatabaseCleanupJob>("db-cleanup", job => job.CleanArchivedOrdersAsync(), Cron.Monthly);
            RecurringJob.AddOrUpdate<TalabatAPI.Jobs.ProductTrendsJob>("product-trends", job => job.CalculateTrendingProductsAsync(), Cron.Daily);
            RecurringJob.AddOrUpdate<TalabatAPI.Jobs.PendingPaymentAutoCancellationJob>("pending-payment-cancellation", job => job.AutoCancelPendingPaymentsAsync(), Cron.Hourly);
            RecurringJob.AddOrUpdate<TalabatAPI.Jobs.PaymentReconciliationJob>("payment-reconciliation", job => job.ReconcilePendingPaymentsAsync(), Cron.MinuteInterval(1));
        }
    }
}