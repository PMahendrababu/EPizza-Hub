using EPizza.Application.Interfaces;
using EPizza.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace EPizza.Application
{
    public static class ServiceRegistration
    {

        public static IServiceCollection AddApplication(
            this IServiceCollection services)
        {
            services.AddScoped<IItemService, ItemService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<ITokenService, TokenService>();
            services.AddScoped<ICartService, CartService>();
            services.AddScoped<IPaymentService, PaymentService>();




            return services;
        }
    }
}
