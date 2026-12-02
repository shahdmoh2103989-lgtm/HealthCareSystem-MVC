using HealthCare.PL.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace HealthCare.PL.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult ServerError()
        {
            return View("InternalServerError");
        }

        public IActionResult StatusCode(int code)
        {
            if (code == 404)
                return View("NotFound");

            if (code == 500)
                return View("InternalServerError");

            return View("NotFound");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}