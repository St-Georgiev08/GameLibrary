using Game_Library.ViewModels.User;
using GameLibrary_Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Game_Library.Controllers
{
    public class AccountController : Controller
    {

        private readonly SignInManager<User> signInManager;
        private readonly UserManager<User> userManager;

        public AccountController(SignInManager<User> sign, UserManager<User> user)
        {
            this.signInManager = sign;
            this.userManager = user;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult LogIn()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LogIn(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await signInManager.PasswordSignInAsync(
                model.Username, model.Password, model.RememberMe, false
                ); 
            if (result.Succeeded)
            {
                return RedirectToAction("Index", "Game");

            }

            ModelState.AddModelError("", "Invalid username or password");

            return View(model);
        }
    }
}
