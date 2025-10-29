using AspNetCoreHero.ToastNotification.Extensions;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Proyecto.Web.Extensions;

namespace Proyecto.Web
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            // Agrega Cache
            //services.AddResponseCaching();

            services.ConfigureNotifications();

            services.AddAutoMapper(typeof(Startup));

            services.ConfigureMysqlContext(Configuration);

            //services.ConfigureIdentity();

            services.ConfigurePga();

            //services.ConfigureApplicationCookie(opts =>
            //{
            //    opts.LoginPath = "/Autentificacion/Login";
            //});

            services.AddScoped<IClaimsTransformation, ClaimPersonalizados>();

            services.ConfigurePermisos();

            services.AddControllersWithViews().AddJsonOptions(options => options.JsonSerializerOptions.PropertyNamingPolicy = null);
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }
            app.UseNotyf();
            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            // Usar Cache
            //app.UseResponseCaching();

            app.UseAuthentication();
            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}").RequireAuthorization();
                //pattern: "{controller=Autentificacion}/{action=Login}/{id?}");
                //pattern: "{controller=Carnetizaciones}/{action=Index}/{id?}");
            });
        }
    }
}
