using InventoryRepository.Models;
using InventoryRepository;
using InventoryServices;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using InventoryRepository.Models.AccountModels;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using System.Security.Claims;
using static InventoryServices.Additional.MenuCategories;

namespace InventoryWebApp.Controllers
{
    public class RoleController : Controller
    {
        private readonly ApplicationDBConext _context; 
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IRoles _roles;

        public RoleController(ApplicationDBConext context, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager,
            SignInManager<ApplicationUser> signInManager, IRoles roles)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
            _signInManager = signInManager;
            _roles = roles;
        }

        public async Task<IActionResult> Index()
        {
            await _roles.GenerateRolesFromPagesAsync();

            var user = await _userManager.GetUserAsync(User);            
            var roles = _roleManager.Roles.ToList();
            List<UserRoleModel> Items = new List<UserRoleModel>();
            if (user != null)
            {
                var userId = user.Id;
                int count = 1;
                foreach (var item in roles)
                {
                    bool isInRole = (await _userManager.IsInRoleAsync(user, item.Name)) ? true : false;
                    Items.Add(new UserRoleModel { CounterId = count, ApplicationUserId = userId, RoleName = item.Name, IsHaveAccess = isInRole });
                    count++;
                }
            }

            return View(Items);
        }
        [HttpGet]
        public async Task<IActionResult> GetRole()
        {
            await _roles.GenerateRolesFromPagesAsync();

            List<IdentityRole> Items = new List<IdentityRole>();
            Items = _roleManager.Roles.ToList();
            //int Count = Items.Count();
            return View(Items);
        }
        [HttpGet("[action]/{id}")]
        public async Task<IActionResult> GetRoleByApplicationUser([FromRoute] string id)
        {
            await _roles.GenerateRolesFromPagesAsync();
            //var user = await _userManager.FindByIdAsync(id);
            var user = await _userManager.GetUserAsync(User);
            var userId = user.Id;
            var roles = _roleManager.Roles.ToList();
            List<UserRoleModel> Items = new List<UserRoleModel>();
            UserRoleModel oneItem = new UserRoleModel();
            int count = 1;
            foreach (var item in roles)
            {
                bool isInRole = (await _userManager.IsInRoleAsync(user, item.Name)) ? true : false;
                
                if (count.ToString() == id)
                {
                    //Items.Add(new UserRoleModel { CounterId = count, ApplicationUserId = userId, RoleName = item.Name, IsHaveAccess = isInRole });
                    
                    oneItem = (new UserRoleModel { CounterId = count, ApplicationUserId = userId, RoleName = item.Name, IsHaveAccess = isInRole });
                }
                count++;
            }

            //int Count = Items.Count();
            return View("UserRoles",oneItem);
        }
        [HttpPost("[action]")]
        public async Task<IActionResult> UpdateUserRole(UserRoleModel payload)
        {
            UserRoleModel userRole = payload;
            if (userRole != null)
            {
                //var user = await _userManager.FindByIdAsync(userRole.ApplicationUserId);
                var user = await _userManager.GetUserAsync(User);
                if (user != null)
                {
                    if (userRole.IsHaveAccess)
                    {
                        await _userManager.AddToRoleAsync(user, userRole.RoleName);
                    }
                    else
                    {
                        await _userManager.RemoveFromRoleAsync(user, userRole.RoleName);
                    }
                    // перезайти користувачем, щоб застосувати зміни ролей
                    await _signInManager.SignInAsync(user, isPersistent: false);
                }
            }

            return RedirectToAction("Index", "Role");
        }
    }
}
