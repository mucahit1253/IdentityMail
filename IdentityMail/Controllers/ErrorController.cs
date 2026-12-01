using Microsoft.AspNetCore.Mvc;

namespace IdentityMail.Controllers
{
    public class ErrorController : Controller
    {
        [Route("Error/401")]
        public IActionResult Error401() => View();

        [Route("Error/403")]
        public IActionResult Error403() => View();

        [Route("Error/404")]
        public IActionResult Error404() => View();

        [Route("Error/500")]
        public IActionResult Error500() => View();

        // 401/403/404/500 dışında gelen her kod buraya düşer
        [Route("Error/{statusCode:int}")]
        public IActionResult Index(int statusCode)
        {
            ViewBag.StatusCode = statusCode;
            return View("GenericError");
        }
    }
}