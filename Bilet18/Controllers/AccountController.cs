using Bilet18.Models;
using Bilet18.Utilities.Enums;
using Bilet18.ViewModels.Account;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Bilet18.Controllers
{

    public class AccountController : Controller
    {
        public readonly UserManager<AppUser> _userManager;
        public readonly SignInManager<AppUser> _signInManager;
        public readonly RoleManager<IdentityRole> _roleManager;
        public AccountController(UserManager<AppUser> userManager, SignInManager<AppUser> _signInManager, RoleManager<IdentityRole> _roleManager)
        {
            _userManager = userManager;
            _signInManager = _signInManager;
            _roleManager = _roleManager;
        }

        public IActionResult Register()
        {
            return View();
        }



        [HttpPost]

        public async Task<IActionResult> Register(RegisterVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }
            AppUser user = new AppUser
            {
                Name = vm.Name,
                Surname = vm.Surname,
                UserName = vm.Username,
                Email = vm.Email
            };
            IdentityResult result = await _userManager.CreateAsync(user, vm.Password);
            if (!result.Succeeded)
            {
                foreach (IdentityError error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                    return View(vm);
                }


            }

            await _signInManager.SignInAsync(user, false);
            return RedirectToAction("Index", "Home");

        }

        public async Task<IActionResult> LogOut()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction(nameof(HomeController.Index), "Home");
        }


        public IActionResult Login()
        {
            return View();
        }



        [HttpPost]
        public async Task<IActionResult> Login(LoginVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }
            var user = await _userManager.Users.FirstOrDefaultAsync(u => u.UserName == vm.UserNameOrEmail || u.Email == vm.UserNameOrEmail);
            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Username or password is wrong");
                return View(vm);
            }
            var result = await _signInManager.PasswordSignInAsync(user, vm.Password, false, false);


            if (!result.Succeeded)
            {
                ModelState.AddModelError(string.Empty, "Username or password is wrong");
                return View(vm);
            }
            return RedirectToAction("Index", "Home");
        }


        public async Task<IActionResult> CreateRole()
        {
            foreach (UserRoles role in Enum.GetValues(typeof(UserRoles)))
             {
                if (!await _roleManager.RoleExistsAsync(role.ToString()))
                {
                    await _roleManager.CreateAsync(new IdentityRole { Name = role.ToString() });
                }
            }

            return RedirectToAction(nameof(HomeController.Index), "Home");



        }

    }
}
