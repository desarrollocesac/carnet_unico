using Microsoft.AspNetCore.Mvc.Rendering;
using Proyecto.Web.Data.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Proyecto.Web.Utilities
{
    public static class MenuHelpers
    {
        public static string MenuActiveClass(this IHtmlHelper htmlHelper, string menu = null, string cssClass = "side-menu--active side-menu--open")
        {
            var currentController = htmlHelper?.ViewContext.RouteData.Values["controller"] as string;

            var claseResultado = "";

            var resultado = ListaMenuControlador()
                .Where(x => x.Menu == menu && x.Controlador == currentController)
                .SingleOrDefault();

            if (resultado != null)
            {
                claseResultado = cssClass;
            }


            return claseResultado;
        }

        public static string OpenMenuClass(this IHtmlHelper htmlHelper, string menu = null, string cssClass = "side-menu__sub-open")
        {
            var currentController = htmlHelper?.ViewContext.RouteData.Values["controller"] as string;

            var claseResultado = "";

            var resultado = ListaMenuControlador()
                .Where(x => x.Menu == menu && x.Controlador == currentController)
                .SingleOrDefault();

            if (resultado != null)
            {
                claseResultado = cssClass;
            }


            return claseResultado;
        }

        public static string ActiveClass(this IHtmlHelper htmlHelper, string controllers = null, string actions = null, string cssClass = "side-menu--active")
        {
            var currentController = htmlHelper?.ViewContext.RouteData.Values["controller"] as string;
            var currentAction = htmlHelper?.ViewContext.RouteData.Values["action"] as string;

            var acceptedControllers = (controllers ?? currentController ?? "").Split(',');
            var acceptedActions = (actions ?? currentAction ?? "").Split(',');

            var resultado = acceptedControllers.Contains(currentController) && acceptedActions.Contains(currentAction)
                ? cssClass
                : "";

            return resultado;
        }



        private static List<MenuControladorDto> ListaMenuControlador()
        {
            var lista = new List<MenuControladorDto>()
            { 
                //Modulo de Configuracion
                new MenuControladorDto(){ Menu = "Configuracion", Controlador = "Instituciones"},
                new MenuControladorDto(){ Menu = "Configuracion", Controlador = "Usuarios"},

                //Modulo de Dashboard
                new MenuControladorDto(){Menu = "Dashboard", Controlador ="TableroGestion"},
                new MenuControladorDto(){Menu = "Dashboard", Controlador ="Home"},

                //Modulo de Servicios
                new MenuControladorDto(){Menu = "Servicios", Controlador ="Categorias"},
                new MenuControladorDto(){Menu = "Servicios", Controlador ="Personal"},
                new MenuControladorDto(){Menu = "Servicios", Controlador ="PuestosServicios"},
            };

            return lista;
        }
    }
}
