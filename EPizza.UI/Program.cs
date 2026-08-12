using EPizza.UI.RazorPay;
using EPizza.UI.Utils;
using EPizza.UI.Utils.TokenHelpers;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace EPizza.UI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    options.LoginPath = "/User/Login";
                    options.LogoutPath = "/User/Logout";
                });

            builder.Services.AddHttpContextAccessor();

            builder.Services.AddAuthorization();

            builder.Services.AddTransient<ITokenService, TokenService>();
            builder.Services.AddTransient<IRazorPayService, RazorPayService>();


            builder.Services.AddTransient<TokenHandler>();

            builder.Services.AddHttpClient(ApplicationConstant.EPizzaClientName, option =>
            {
                option.BaseAddress =
                    new Uri(builder.Configuration["EPizzaAPI:BaseUrl"]!);
                option.DefaultRequestHeaders.Add("Accept", "application/json");

            })
            .AddHttpMessageHandler<TokenHandler>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=User}/{action=Login}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
