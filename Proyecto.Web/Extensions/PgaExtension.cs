using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;

namespace Proyecto.Web.Extensions
{
    public static class PgaExtension
    {
        public static void ConfigurePga(this IServiceCollection services)
        {

            services.AddAuthentication(options =>
            {
                options.DefaultScheme = "Cookies";
                options.DefaultChallengeScheme = "oidc";
            })
            .AddCookie("Cookies")
            .AddOpenIdConnect("oidc", options =>
            {

                //options.Authority = "https://pga.appcesac.com/";
                options.Authority = "https://pga.cesac.mil.do/";

                options.ClientId = "sistema_carnetcesac";
                options.ClientSecret = "secreto-sistema-cesac";

                options.ResponseType = OpenIdConnectResponseType.Code;

                options.Scope.Clear();
                options.Scope.Add("openid");
                options.Scope.Add("profile");

                options.Scope.Add("Nombre");
                options.ClaimActions.MapJsonKey("Nombre", "Nombre");

                // Agregar scope de una api
                options.Scope.Add("api_permisos");
                options.Scope.Add("offline_access");

                options.SaveTokens = true;

                options.GetClaimsFromUserInfoEndpoint = true;
            });
        }

        public static void ConfigurePermisos(this IServiceCollection services)
        {
            services.AddAuthorization(options =>
            {
                //Modulo de Carnets
                options.AddPolicy("Ver_Carnet", police => police
                    .RequireAuthenticatedUser()
                    .RequireClaim("permiso", "SCU_Carnets_Ver"));

                options.AddPolicy("Crear_Carnet", police => police
                    .RequireAuthenticatedUser()
                    .RequireClaim("permiso", "SCU_Carnets_Crear"));

                options.AddPolicy("Editar_Carnet", police => police
                    .RequireAuthenticatedUser()
                    .RequireClaim("permiso", "SCU_Carnets_Editar"));

                options.AddPolicy("Eliminar_Carnet", police => police
                    .RequireAuthenticatedUser()
                    .RequireClaim("permiso", "SCU_Carnets_Eliminar"));


                //Modulo de Empleados
                options.AddPolicy("Ver_Empleado", police => police
                    .RequireAuthenticatedUser()
                    .RequireClaim("permiso", "SCU_Empleados_Ver"));

                options.AddPolicy("Crear_Empleado", police => police
                    .RequireAuthenticatedUser()
                    .RequireClaim("permiso", "SCU_Empleados_Crear"));

                options.AddPolicy("Editar_Empleado", police => police
                    .RequireAuthenticatedUser()
                    .RequireClaim("permiso", "SCU_Empleados_Editar"));

                options.AddPolicy("Eliminar_Empleado", police => police
                    .RequireAuthenticatedUser()
                    .RequireClaim("permiso", "SCU_Empleados_Eliminar"));

                //Modulo de Institucion
                options.AddPolicy("Ver_Institucion", police => police
                    .RequireAuthenticatedUser()
                    .RequireClaim("permiso", "SCU_Instituciones_Ver"));

                options.AddPolicy("Crear_Institucion", police => police
                    .RequireAuthenticatedUser()
                    .RequireClaim("permiso", "SCU_Instituciones_Crear"));

                options.AddPolicy("Editar_Institucion", police => police
                    .RequireAuthenticatedUser()
                    .RequireClaim("permiso", "SCU_Instituciones_Editar"));

                options.AddPolicy("Eliminar_Institucion", police => police
                    .RequireAuthenticatedUser()
                    .RequireClaim("permiso", "SCU_Instituciones_Eliminar"));

                //Modulo de Cargos
                options.AddPolicy("Ver_Cargo", police => police
                    .RequireAuthenticatedUser()
                    .RequireClaim("permiso", "SCU_Cargos_Ver"));

                options.AddPolicy("Crear_Cargo", police => police
                    .RequireAuthenticatedUser()
                    .RequireClaim("permiso", "SCU_Cargos_Crear"));

                options.AddPolicy("Editar_Cargo", police => police
                    .RequireAuthenticatedUser()
                    .RequireClaim("permiso", "SCU_Cargos_Editar"));

                options.AddPolicy("Eliminar_Cargo", police => police
                    .RequireAuthenticatedUser()
                    .RequireClaim("permiso", "SCU_Cargos_Eliminar"));
            });
        }
    }
}
