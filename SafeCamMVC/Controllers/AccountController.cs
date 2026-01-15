using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages;
using SafeCamMVC.Models;
using SafeCamMVC.ViewModels;
using System.Threading.Tasks;

namespace SafeCamMVC.Controllers
{
    public class AccountController(UserManager<AppUser> _userManager, SignInManager<AppUser> _signInManager, RoleManager<IdentityRole> _roleManager) : Controller
    {
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginVM vm)
        {
            if (!ModelState.IsValid) return View(vm);


            var user =await _userManager.FindByEmailAsync(vm.Email);

            if (user is null) {
                ModelState.AddModelError("","Email or password is wrong");
                return View (vm);
            }

            var signInResult = await _signInManager.CheckPasswordSignInAsync(user,vm.Password,false);

            if (!signInResult.Succeeded)
            {
                ModelState.AddModelError("","Email OR Paawor is wrong");
                return View(vm);
            }

            return RedirectToAction("Home","Index");

            return View();
        }


        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterVM vm)
        {
            if (!ModelState.IsValid) return View(vm);

            AppUser user = new AppUser() { 
            Email=vm.Email,
            FullName=vm.FullName,
            UserName=vm.UserName
            
            };


            var result = await _userManager.CreateAsync(user,vm.Password);


            if (!result.Succeeded) {
                foreach (var error in result.Errors) {
                    ModelState.AddModelError("","It is wrong");
                    
                }
                return View(vm);
            };

         await   _userManager.AddToRoleAsync(user,"Admin");
            _signInManager.SignInAsync(user,false);
            return RedirectToAction("Login","Account");
        }


        public async Task<IActionResult> CreateRoles()
        {

         await   _roleManager.CreateAsync(new IdentityRole() { Name="Admin"});
         await   _roleManager.CreateAsync(new IdentityRole() { Name = " Moderator" });
         await   _roleManager.CreateAsync(new IdentityRole() { Name = "Member" });
            return Ok ("Roles created");
        }
    }
}
