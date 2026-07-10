using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.IdentityModel.Tokens;
using MyApp.Application.Common.Interfaces;
using MyApp.Domain.Customers.Repositories;
using MyApp.Domain.Identity;
using MyApp.Domain.Orders.Repositories;
using MyApp.Domain.Products.Repositories;
using MyApp.Infrastructure.Caching.Redis;
using MyApp.Infrastructure.Common;
using MyApp.Infrastructure.Identity;
using MyApp.Infrastructure.Messaging.Inbox;
using MyApp.Infrastructure.Messaging.Kafka;
using MyApp.Infrastructure.Messaging.Outbox;
using MyApp.Infrastructure.Persistence;
using MyApp.Infrastructure.Persistence.Repositories;
using MyApp.Infrastructure.Persistence.UnitOfWork;
using MyApp.SharedKernel.Constants;
using StackExchange.Redis;

namespace MyApp.Infrastructure.DependencyInjection;

public static class InfrastructureServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<RedisOptions>(configuration.GetSection(RedisOptions.SectionName));
        services.Configure<KafkaOptions>(configuration.GetSection(KafkaOptions.SectionName));
        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));

        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        services.AddIdentity<ApplicationUser, ApplicationRole>(options =>
            {
                options.Password.RequireDigit = true;
                options.Password.RequiredLength = 8;
                options.Password.RequireUppercase = true;
                options.Password.RequireLowercase = true;
                options.User.RequireUniqueEmail = true;
            })
            .AddEntityFrameworkStores<AppDbContext>()
            .AddDefaultTokenProviders();

        JwtOptions jwtOptions = configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>() ?? new JwtOptions();
        services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtOptions.Issuer,
                    ValidAudience = jwtOptions.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.Secret))
                };
            });

        services.AddAuthorizationBuilder()
            .AddPolicy(PolicyNames.RequireAuthenticatedUser, policy => policy.RequireAuthenticatedUser())
            .AddPolicy(PolicyNames.RequireAdminRole, policy => policy.RequireRole("Admin"));

        services.AddSingleton<IConnectionMultiplexer>(_ =>
            ConnectionMultiplexer.Connect(configuration.GetSection(RedisOptions.SectionName)
                .Get<RedisOptions>()?.ConnectionString ?? "localhost:6379"));

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<ICacheService, RedisCacheService>();
        services.AddSingleton<IMessagePublisher, KafkaProducer>();
        services.AddSingleton<KafkaConsumer>();
        services.AddScoped<IOutboxWriter, OutboxWriter>();
        services.AddScoped<OutboxRepository>();
        services.AddScoped<InboxWriter>();
        services.AddScoped<InboxReader>();
        services.AddScoped<IInboxReader, InboxReader>();
        services.AddScoped<InboxRepository>();
        services.AddScoped<OutboxProcessor>();
        services.AddScoped<InboxProcessor>();
        services.AddScoped<IDateTimeProvider, DateTimeProvider>();
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<JwtTokenService>();
        services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();
        services.AddScoped<IAuthenticationService, AuthenticationService>();
        services.AddHttpContextAccessor();

        services.AddHealthChecks()
            .AddSqlServer(configuration.GetConnectionString("DefaultConnection")!)
            .AddRedis(configuration.GetSection(RedisOptions.SectionName).Get<RedisOptions>()?.ConnectionString ?? "localhost:6379")
            .AddKafka(options =>
            {
                options.BootstrapServers = configuration.GetSection(KafkaOptions.SectionName)
                    .Get<KafkaOptions>()?.BootstrapServers ?? "localhost:9092";
            });

        return services;
    }
}
