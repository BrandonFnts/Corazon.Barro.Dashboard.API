using Corazon.Barro.Application.Interfaces;
using Corazon.Barro.Application.Services;
using Corazon.Barro.Domain.Interfaces;
using Corazon.Barro.Infraestructure.DataContext;
using Corazon.Barro.Infraestructure.Repositories;
using Microsoft.EntityFrameworkCore;


namespace Corazon.Barro.Dashboard.API.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddCustomServices(this IServiceCollection services, IConfiguration configuration)
        {
            // DbContext
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

            // Repositorios
            services.AddScoped<IDashboardRepository, DashboardRepository>();

            // Servicios de aplicación
            services.AddScoped<IDashboardService, DashboardService>();

            services.AddCors(options =>
            {
                options.AddPolicy("AllowSpecificOrigins", builder =>
                {
                    builder.WithOrigins("https://example.com", "http://localhost:4321")
                           .AllowAnyHeader()
                           .AllowCredentials();
                });

                options.AddPolicy("AllowAll", builder =>
                {
                    builder.AllowAnyOrigin()
                           .AllowAnyHeader()
                           .AllowAnyMethod();
                });
            });

            return services;
        }
    }
}
