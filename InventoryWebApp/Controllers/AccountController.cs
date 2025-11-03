using InventoryRepository;
using InventoryRepository.Models;
using InventoryRepository.Models.AccountModels;
using InventoryServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace InventoryWebApp.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IRoles _roles;
        private readonly ApplicationDBConext _context;

        public AccountController(UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager, RoleManager<IdentityRole> roleManager, IRoles roles,
           ApplicationDBConext context)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _signInManager = signInManager;
            _roles = roles;
            _context = context;
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Lockout()
        {
            return View();
        }

        [HttpGet]
        [AllowAnonymous]
        //public IActionResult Register()
        //{
        //    return View();
        //}
        public IActionResult Register(string returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Register(RegisterModel model, string returnUrl = null) 
        {
            ViewData["ReturnUrl"] = returnUrl;
            if (ModelState.IsValid)
            {
                var user = new ApplicationUser { UserName = model.Login, Email = model.Email };
                var result = await _userManager.CreateAsync(user, model.Password);
                if (result.Succeeded)
                {
                    //var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                    //UserProfile profile = new UserProfile();
                    //profile.FirstName = user.UserName;
                    //profile.LastName = user.UserName;
                    //profile.Email = user.Email;
                    //profile.ApplicationUserId = user.Id;
                    //profile.Password = user.PasswordHash;
                    //profile.ConfirmPassword = user.PasswordHash;
                    //await _context.UserProfile.AddAsync(profile);
                    //await _context.SaveChangesAsync();
                    ///
                    ///Перевірити ->
                    UserProfile profile = new UserProfile();
                    profile.FirstName = user.UserName;
                    profile.LastName = user.UserName;
                    profile.Email = user.Email;
                    profile.ApplicationUserId = user.Id;
                    profile.Password = user.PasswordHash;
                    profile.ConfirmPassword = user.PasswordHash;
                    await _context.UserProfile.AddAsync(profile);
                    await _context.SaveChangesAsync();


                    //await _roles.CreateNewRoleAsync();
                    //await _roles.AddRoleAsync(user.Id);
                    ///
                    await _signInManager.SignInAsync(user, isPersistent: false);

                    return RedirectToAction("Index", "Home");
                }
                AddErrors(result);
            }

            // If we got this far, something failed, redisplay form
            return View(model);
        }
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> SignIn(string returnUrl = null)
        {
            // Clear the existing external cookie to ensure a clean login process
            //await HttpContext.SignOutAsync(IdentityConstants.ExternalScheme);
            ViewData["ReturnUrl"] = returnUrl;
            return View();
            //SignInAsync или PasswordSignInAsync.
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SignIn(LoginModel model, string returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            if (ModelState.IsValid)
            {
                var result = await _signInManager.PasswordSignInAsync(model.Login, model.Password, true, false);
                var userOrNull = _context.ApplicationUser.FirstOrDefault(x => x.UserName == model.Login);
                if (userOrNull is ApplicationUser user)
                {
                    if (result.Succeeded)
                    {
                        await _signInManager.SignInAsync(user, isPersistent: false);
                        return RedirectToLocal(returnUrl);
                        //return RedirectToAction("Index", "Home");
                    }
                    if (result.IsLockedOut)
                    {
                        return RedirectToAction(nameof(Lockout));
                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                        return View(model);
                    }
                }
            }
            return View();
        }
        public async Task<IActionResult> SignOut()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction(nameof(HomeController.Index), "Home");
        }

        private void AddErrors(IdentityResult result)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
        }
        private IActionResult RedirectToLocal(string returnUrl)
        {
            if (Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            else
            {
                return RedirectToAction(nameof(HomeController.Index), "Home");
            }
        }
    }
}
