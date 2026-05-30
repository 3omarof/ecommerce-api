using FluentValidation;
using FluentValidation.AspNetCore;
using Hangfire;
using Infrastructure.Services.Payment;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;
using Talabat.core.Repositories.contract;
using Talabat.core.Services.contract;
using Talabat.core.Settings;
using Talabat.Repos;
using Talabat.Repos.Data;
using Talabat.Repos.Identity;
using Talabat.Services.Auth;
using Talabat.Services.Chat;
using Talabat.Services.Orders;
using Talabat.Services.Payments;
using Talabat.Services.Resilience;
using Talabat.Services.Reviews;
using Talabat.Services.Wishlist;
using TalabatAPI.Errors;
using TalabatAPI.Jobs;

namespace TalabatAPI.Extensions
{
    public static class ApplicationServicesExtensions
    {
        public static IServiceCollection AddDbContexts(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<StoreDbContext>(options =>
    options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"))
           .LogTo(Console.WriteLine, LogLevel.Information)
           .EnableSensitiveDataLogging());

            services.AddDbContext<AppIdentityDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("IdentityConnection")));

            return services;
        }

        public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.AddScoped<IBasketRepository, BasketRepository>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            services.AddScoped<ITokenService, TokenService>();
            services.AddScoped<IAccountService, AccountService>();
            services.AddScoped<IEmailService, EmailService>();
            services.AddScoped<IChatService, ChatService>();
            services.AddScoped<IOrderService, OrderService>();
            services.AddScoped<IOrderStateService, OrderStateService>();
            services.AddScoped<ITaxCalculator, Talabat.Services.DefaultTaxCalculator>();
            services.AddScoped<IProductCatalogService, Talabat.Services.Catalog.ProductCatalogService>();
            services.AddScoped<IBasketService, Talabat.Services.Basket.BasketService>();
            services.AddScoped<IWishlistService, WishlistService>();
            services.AddScoped<IReviewService, ReviewService>();

            services.AddHttpClient();
            services.Configure<FawaterakSettings>(configuration.GetSection(FawaterakSettings.SectionName));
            services.AddScoped<IPaymentService, FawaterakPaymentService>();
            services.AddScoped<IPaymentWebhookService, PaymentWebhookService>();
            services.AddScoped<IPaymentHandlerService, PaymentHandlerService>();
            services.AddScoped<PaymentWebhookReconciliationService>();

            services.AddScoped<ConcurrencyRetryPolicy>();
            services.AddScoped<DatabaseCleanupJob>();
            services.AddScoped<ProductTrendsJob>();
            services.AddScoped<PendingPaymentAutoCancellationJob>();
            services.AddScoped<PaymentReconciliationJob>();

            services.AddAutoMapper(typeof(Program));

            services.Configure<ApiBehaviorOptions>(options =>
            {
                options.InvalidModelStateResponseFactory = actionContext =>
                {
                    var errors = actionContext.ModelState
                        .Where(e => e.Value!.Errors.Count > 0)
                        .SelectMany(x => x.Value!.Errors)
                        .Select(x => x.ErrorMessage)
                        .ToArray();

                    var response = new ApiValidationResponse { Errors = errors };
                    return new BadRequestObjectResult(response);
                };
            });

            return services;
        }

        public static IServiceCollection AddFluentValidationServices(this IServiceCollection services)
        {
            services.AddFluentValidationAutoValidation();
            services.AddValidatorsFromAssemblyContaining<Program>();
            return services;
        }

        public static IServiceCollection AddSwaggerServices(this IServiceCollection services)
        {
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen();
            return services;
        }

        public static IServiceCollection AddRedisService(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddSingleton<IConnectionMultiplexer>(s =>
            {
                var connectionString = configuration.GetConnectionString("Redis");
                var options = ConfigurationOptions.Parse(connectionString!, true);
                options.AbortOnConnectFail = false;
                options.ConnectRetry = 3;

                options.SyncTimeout = 5000;
                options.ReconnectRetryPolicy = new ExponentialRetry(5000);
                return ConnectionMultiplexer.Connect(options);
            });

            return services;
        }

        public static IServiceCollection AddHangfireService(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddHangfire(config => config
                .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
                .UseSimpleAssemblyNameTypeSerializer()
                .UseRecommendedSerializerSettings()
                .UseSqlServerStorage(configuration.GetConnectionString("DefaultConnection")));
            services.AddHangfireServer();
            return services;
        }
    }
}