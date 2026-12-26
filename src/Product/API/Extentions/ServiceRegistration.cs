﻿using BookStore.Common.Caching;
using BookStore.Common.Messaging.Services;
using BookStore.Common.Routing;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Product.Application.Interfaces;
using Product.Application.Services;
using Product.Domain.Interfaces;
using Product.Infrastructure.BackgroundJobs;
using Product.Infrastructure.Data;
using Product.Infrastructure.Repository;

namespace Product.API.Extentions
{
    public static class ServiceRegistration
    {
        /// <summary>
        /// Registers infrastructure services: DbContext and repositories.
        /// </summary>
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("ProductConnection");
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException("Connection string 'ProductConnection' is required.");
            }

            // Configure EF Core DbContext
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(connectionString));

            // register redis cache services
            services.AddSharedRedis(configuration);

            services.AddRabbitMqMessaging();

            // Repository registrations
            services.AddScoped<IAuthorRepository, AuthorRepository>();
            services.AddScoped<IBookRepository, BookRepository>();
            services.AddScoped<IGenreRepository, GenreRepository>();

            return services;
        }

        /// <summary>
        /// Registers application services: AutoMapper profiles and business services.
        /// </summary>
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            // AutoMapper configuration
            //services.AddAutoMapper(cfg =>
            //{
            //    cfg.AddProfile<MappingProfile>();
            //});

            // Service registrations
            services.AddScoped<IAuthorService, AuthorService>();
            services.AddScoped<IBookService, BookService>();
            services.AddScoped<IGenreService, GenreService>();

            return services;
        }

        /// <summary>
        /// Registers Web API specific services: controllers, Swagger, API behavior.
        /// </summary>
        public static IServiceCollection AddWebApi(this IServiceCollection services)
        {
            services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen();
            services.AddLowercaseRouting();

            return services;
        }
        /// <summary>
        /// Registers Web API specific services: controllers, Swagger, API behavior.
        /// </summary>
        public static IServiceCollection AddAuthenticationService(this IServiceCollection services, IConfiguration configuration)
        {
            var authAuthority = configuration["Authentication:Authority"];
            var validAudience = configuration["Jwt:Audience"];

            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.Authority = authAuthority;
                    options.RequireHttpsMetadata = true;
                    options.MapInboundClaims = false;

                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidIssuer = authAuthority,
                        ValidateAudience = true,
                        ValidAudience = validAudience,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ClockSkew = TimeSpan.FromSeconds(15)
                    };

                    options.Events = new JwtBearerEvents
                    {
                        OnMessageReceived = context =>
                        {
                            if (string.IsNullOrEmpty(context.Token) && context.Request.Cookies.TryGetValue("access_token", out var accessToken))
                            {
                                context.Token = accessToken;
                            }
                            return Task.CompletedTask;
                        }
                    };

                });

            services.AddAuthorization();
            return services;
        }
        /// <summary>
        /// Registers Custom CORS services.
        /// </summary>
        //public static IServiceCollection AddCustomCors(this IServiceCollection services, IConfiguration configuration)
        //{
        //    var allowedOrigins = configuration.GetSection("AllowedOrigins").Get<string[]>() ?? Array.Empty<string>();
        //    services.AddCors(options =>
        //    {
        //        options.AddPolicy("GlobalCorsPolicy", builder =>
        //        {
        //            builder.WithOrigins(allowedOrigins)
        //                   .AllowAnyMethod()
        //                   .AllowAnyHeader()
        //                   .AllowCredentials();
        //        });
        //    });
        //    return services;
        //}

        /// <summary>
        /// Registers background services: hosted services for periodic tasks.
        /// </summary>
        public static IServiceCollection AddBackgroundServices(this IServiceCollection services)
        {
            services.AddHostedService<BookCountUpdateBackgroundService>();

            return services;
        }
        /// <summary>
        /// Centralized method to register all layers in correct order.
        /// </summary>
        public static IServiceCollection AddServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddInfrastructure(configuration)
                    .AddApplication()
                    .AddWebApi()
                    .AddAuthenticationService(configuration)
                    .AddBackgroundServices();
                    //.AddCustomCors(configuration);

            return services;
        }
    }
}
