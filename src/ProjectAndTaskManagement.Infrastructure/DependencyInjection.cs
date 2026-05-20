using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using ProjectAndTaskManagement.Application.Configurations;
using ProjectAndTaskManagement.Application.Interfaces;
using ProjectAndTaskManagement.Domain.Interfaces;
using ProjectAndTaskManagement.Infrastructure.Data;
using ProjectAndTaskManagement.Infrastructure.Repositories;
using ProjectAndTaskManagement.Infrastructure.Services;
using StackExchange.Redis;

namespace ProjectAndTaskManagement.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Add HttpContextAccessor for accessing user information in CurrentUserService
        services.AddHttpContextAccessor();
        
        // Bind configuration sections to strongly-typed classes
        var jwtConfigs = new JwtConfigurations();
        configuration.Bind(JwtConfigurations.SectionName, jwtConfigs);
        services.AddSingleton(jwtConfigs);
        
        var redisConfigs = new RedisConfigurations();
        configuration.Bind(RedisConfigurations.SectionName, redisConfigs);
        services.AddSingleton(redisConfigs);
        
        // Register DbContext
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("Default")));

        // Register ASP.NET Core Identity   
        services.AddIdentity<IdentityUser<Guid>, IdentityRole<Guid>>(options =>
        {
            options.User.RequireUniqueEmail = true;
            // password settings to enforce strong passwords
            options.Password.RequireDigit = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireUppercase = true;
            options.Password.RequireNonAlphanumeric = true;
            options.Password.RequiredLength = 6;
            // Lockout settings to mitigate brute-force attacks
            options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
            options.Lockout.MaxFailedAccessAttempts = 5;
            options.Lockout.AllowedForNewUsers = true;
        })
        .AddEntityFrameworkStores<ApplicationDbContext>()
        .AddDefaultTokenProviders();
        
        // Add Redis Cache
        services.AddStackExchangeRedisCache(options =>
        {
            options.Configuration = configuration["Redis:Configuration"];
            options.InstanceName = configuration["Redis:InstanceName"] ?? "ProjectAndTaskManagement_";
        });

        services.AddSingleton<IConnectionMultiplexer>(_ =>
            ConnectionMultiplexer.Connect(configuration["Redis:Configuration"]!));
        
        
        // Register Cache Service
        services.AddScoped<ICacheService, RedisCacheService>();
        
        // Register TokenService
        services.AddScoped<ITokenService, TokenService>();
        
        // Register CurrentUserService
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        
        //Register Repositories and Unit of Work
        services.AddScoped(typeof(IGenericRepository<,>), typeof(GenericRepository<,>));
        services.AddScoped<IProjectRepository, ProjectRepository>();
        services.AddScoped<IProjectTaskRepository, ProjectTaskRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Register JWT Authentication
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
                    ValidIssuer = jwtConfigs.Issuer,
                    ValidAudience = jwtConfigs.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtConfigs.Key)),
                };
                options.Events = new JwtBearerEvents
                {
                    OnChallenge = context =>
                    {
                        context.HandleResponse();
                        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                        context.Response.ContentType = "application/json";
                        context.Response.WriteAsync("{\"error\": \"Unauthorized\"}");
                        return Task.CompletedTask;
                    },
                    OnForbidden = context =>
                    {
                        context.Response.StatusCode = StatusCodes.Status403Forbidden;
                        context.Response.ContentType = "application/json";
                        context.Response.WriteAsync("{\"error\": \"Forbidden\"}");
                        return Task.CompletedTask;
                    }
                };
            });
        
        return services;
    }
}
