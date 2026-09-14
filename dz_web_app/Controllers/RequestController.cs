using Microsoft.AspNetCore.Mvc;
using RequestApp.Models;

namespace RequestApp.Controllers
{
    public class RequestController : Controller
    {
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(RequestModel model)
        {
            if (ModelState.IsValid)
            {
                return View("Success", model);
            }

            return View(model);
        }
    }
}