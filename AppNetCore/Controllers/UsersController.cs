using AppNetCore.Models;
using AppNetCore.Queries;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace AppNetCore.Controllers
{
    public class UsersController : Controller
    {
        private readonly DataAccess _db;

        public UsersController()
        {
            _db = new DataAccess();
        }

        public IActionResult Index()
        {
            var users = _db.Users.GetAll();
            return View(users);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(User user)
        {
            if (!ModelState.IsValid)
            {
                return View(user);
            }

            var result = _db.Users.Create(user);

            if (!result.Success)
            {
                ModelState.AddModelError(string.Empty, result.Message);
                return View(user);
            }

            return RedirectToAction(nameof(Index));
        }
    }
}