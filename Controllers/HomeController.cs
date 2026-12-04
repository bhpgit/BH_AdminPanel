using System.Diagnostics;
using BH_Admin.Filters;
using BH_Admin.Models;
using Microsoft.AspNetCore.Mvc;

namespace BH_Admin.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            var user = HttpContext.Session.GetUser();
            if (user == null)
                return RedirectToAction("Login", "Account");
            if (!user.DisclaimerAccepted)
                return RedirectToAction("Disclaimer", "Account");
            return RedirectToAction("Index", "Admin");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
