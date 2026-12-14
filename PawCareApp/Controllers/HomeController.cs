
namespace PawCare.Controllers
{

    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Authorization;

    using System.Diagnostics;

    using PawCare.ViewModels;


    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [HttpGet]
        public IActionResult About()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Contact()
        {
            return View();
        }

        [AllowAnonymous]
        [HttpGet]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error(int? statusCode)
        {
            ViewData["RequestId"] = Activity.Current?.Id ?? HttpContext.TraceIdentifier;

            ViewData["ShowNavbar"] = false;

            Response.StatusCode = statusCode ?? StatusCodes.Status500InternalServerError;

            switch (statusCode)
            {
                case StatusCodes.Status400BadRequest:
                    return View("BadRequest");

                case StatusCodes.Status401Unauthorized:
                    return View("Unauthorized");

                case StatusCodes.Status403Forbidden:
                    return View("Forbidden");

                case StatusCodes.Status404NotFound:
                    return View("NotFound");

                case null:
                case StatusCodes.Status500InternalServerError:
                    return View("ServerError");
            }


            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
