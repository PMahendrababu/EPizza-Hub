using EPizza.Application.Services;
using EPizza.Domain.Interfaces.Application;
using Microsoft.Extensions.DependencyInjection;

namespace EPizza.Application
{
    public static class ServiceRegistration
    {

        public static IServiceCollection AddApplication(
            this IServiceCollection services)
        {
            services.AddScoped<IItemService, ItemService>();

            return services;
        }
    }
}
