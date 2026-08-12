using EPizza.Domain.Interfaces.Repository;
using EPizza.Infrastructure.Entities;
using EPizza.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace EPizza.Infrastructure
{
    public static class ServiceRegistration
    {

        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {



            services.AddDbContext<EPizzaDbContext>(options => options.UseSqlServer(
                configuration.GetConnectionString("DatabaseConnection")));



            services.AddScoped<IItemRepository, ItemRepository>();


            return services;
        }

    }
}
