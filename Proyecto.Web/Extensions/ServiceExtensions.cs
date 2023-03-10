using AspNetCoreHero.ToastNotification;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Proyecto.Web.Data;
using Proyecto.Web.Data.Entities;

namespace Proyecto.Web.Extensions
{
    public static class ServiceExtensions
    {
        public static void ConfigureMysqlContext(this IServiceCollection services,
            IConfiguration configuration) => services.AddDbContextPool<BaseContext>(options => options
                                    .UseMySql(configuration.GetConnectionString("DefaultConnection"))
                                    .EnableSensitiveDataLogging());

        public static void ConfigureIdentity(this IServiceCollection services)
        {
            services.AddIdentity<Usuario, IdentityRole>(opts => {
                opts.Password.RequireDigit = false;
                opts.Password.RequireLowercase = false;
                opts.Password.RequireUppercase = false;
                opts.Password.RequireNonAlphanumeric = false;
                opts.Password.RequiredLength = 6;
                opts.User.RequireUniqueEmail = true;
            }).AddEntityFrameworkStores<BaseContext>().AddDefaultTokenProviders();
        }

        public static void ConfigureNotifications(this IServiceCollection services)
        {
            services.AddNotyf(config => { config.DurationInSeconds = 10; config.IsDismissable = true; config.Position = NotyfPosition.TopRight; });
        }


    }
}
