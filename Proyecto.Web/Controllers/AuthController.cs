using Microsoft.AspNetCore.Mvc;

namespace Proyecto.Web.Controllers
{
    public class AuthController : Controller
    {
        public IActionResult Logout()
        {
            return SignOut("Cookies", "oidc");
        }
    }
}
