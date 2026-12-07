using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Labloub.Controllers
{
    [Authorize]
    public class LearnController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Bins()
        {
            return View();
        }

        public IActionResult Tips()
        {
            return View();
        }

        public IActionResult Quiz()
        {
            return View();
        }
    }
}

