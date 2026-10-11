using Microsoft.AspNetCore.Mvc;
using RecipeCreator.Models;
using System.Diagnostics;

namespace RecipeCreator.Controllers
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
        public IActionResult RecipeCreation()
        {
            return View();
        }
        public IActionResult RecipeManagement()
        {
            return View();
        }
        public IActionResult AddRecipe()
        {
            return View();
        }
    }
}
