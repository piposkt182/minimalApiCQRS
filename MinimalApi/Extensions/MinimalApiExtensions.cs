using Application.Abstractions;
using Application.Abstractions.DispatcherCommand;
using Application.Abstractions.DispatcherCommand.Interfaces;
using Application.Abstractions.DispatcherQuery;
using Application.Abstractions.DispatcherQuery.Interfaz;
using Application.Cities.CommandHandler;
using Application.Cities.Commands;
using Application.Cities.Queries;
using Application.Cities.QueryHandler;
using Application.Posts.Commands;
using DataAccess;
using DataAccess.Repositories;
using Domain.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MinimalApi.Abstractions;
using System.Text;

namespace MinimalApi.Extensions
{
    public static class MinimalApiExtensions
    {
        public static void RegisterServices(this WebApplicationBuilder builder)
        {
            var cs = builder.Configuration.GetConnectionString("Default");
            builder.Services.AddDbContext<SocialDbContext>(opt => opt.UseSqlServer(cs));
            builder.Services.AddScoped<IPostRepository, PostRepository>();
            builder.Services.AddScoped<ITokenProvider, TokenProvider>();
            builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblyContaining<CreatePost>());
            builder.Services.AddScoped<IUserRepository, UserRepository>();
            builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            builder.Services.AddScoped<IQueryDispatcher, QueryDispatcher>();
            builder.Services.AddScoped<IQueryHandler<GetAllCitiesQuery, IEnumerable<City>>, GetAllCitiesHandler>();
            builder.Services.AddScoped<IRepository<City>, Repository<City>>();
            builder.Services.AddScoped<ICommandDispatcher, CommandDispatcher>();
            builder.Services.AddScoped<ICommandHandler<CreateCityCommand, City>, CreateCityHandler>();
            builder.Services.AddScoped<IQueryHandler<GetCityByIdQuery, City>, GetCityByIdHandler>();
            builder.Services.AddScoped<ICommandHandler<DeleteCityCommand>, DeleteCityHandler>();
            builder.Services.AddScoped<ICommandHandler<UpdateCityCommand, City>, UpdateCityHandler>();

            builder.Services.AddDbContext<SocialDbContext>(opt => opt.UseSqlServer(cs)
           .EnableSensitiveDataLogging() // 👈 esto muestra valores reales en el log
           .LogTo(Console.WriteLine, LogLevel.Information));

            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
     .AddJwtBearer(o =>
     {
         o.RequireHttpsMetadata = false; // solo para desarrollo
         o.TokenValidationParameters = new TokenValidationParameters
         {
             ValidateIssuer = true,
             ValidateAudience = true,
             ValidateLifetime = true,
             ValidateIssuerSigningKey = true,
             ClockSkew = TimeSpan.Zero, // sin tolerancia extra

             ValidIssuer = builder.Configuration["Jwt:Issuer"],
             ValidAudience = builder.Configuration["Jwt:Audience"],
             IssuerSigningKey = new SymmetricSecurityKey(
                 Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Secret"]!))
         };
     });
            builder.Services.AddAuthorization();
        }

        public static void RegisterEndpointDefinitions(this WebApplication app)
        {
            var endpointDefinitions = typeof(Program).Assembly
                .GetTypes()
                .Where(t => t.IsAssignableTo(typeof(IEndpointDefinition)) && !t.IsAbstract && !t.IsInterface)
                .Select(Activator.CreateInstance)
                .Cast<IEndpointDefinition>();

            foreach (var endpointDef in endpointDefinitions)
            {
                endpointDef.RegisterEndpoints(app);
            }
        }

        public static void RegisterUserEndpointDefinitions(this WebApplication app)
        {
            var endpointDefinitions = typeof(Program).Assembly
                .GetTypes()
                .Where(t => t.IsAssignableTo(typeof(IUserEndpointDefinition)) && !t.IsAbstract && !t.IsInterface)
                .Select(Activator.CreateInstance)
                .Cast<IUserEndpointDefinition>();

            foreach (var endpointDef in endpointDefinitions)
            {
                endpointDef.RegisterUserEndpoint(app);
            }
        }

        public static void RegisterCityEndpointDefinitions(this WebApplication app)
        {
            var endpointDefinitions = typeof(Program).Assembly.GetTypes()
                .Where(c => c.IsAssignableTo(typeof(ICityEndpointDefinition)) && !c.IsAbstract && !c.IsInterface)
                .Select(Activator.CreateInstance)
                .Cast<ICityEndpointDefinition>();

            foreach (var endpointDef in endpointDefinitions)
            {
                endpointDef.RegisterCityEndpoint(app);
            }
        }
    }
}