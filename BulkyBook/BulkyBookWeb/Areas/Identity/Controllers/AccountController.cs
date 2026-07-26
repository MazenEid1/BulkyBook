using BulkyBook.Business.Services.IServices;
using BulkyBook.Models;
using BulkyBook.Models.ViewModels;
using BulkyBook.Utility;
using Mailjet.Client.Resources;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;

namespace BulkyBookWeb.Areas.Identity.Controllers
{
    [Area("Identity")]
    public class AccountController : Controller
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IShoppingCartService _shoppingCartService;

        public AccountController(SignInManager<ApplicationUser> signInManager , UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager , IShoppingCartService shoppingCartService)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _roleManager = roleManager;
            _shoppingCartService = shoppingCartService;
        }


        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginVM loginVM , string? returnUrl = null)
        {
            if (!ModelState.IsValid)
            {
                return View(loginVM);
            }
            var result = await _signInManager.PasswordSignInAsync(loginVM.Email, loginVM.Password , loginVM.RememberMe , false);
            if (result.Succeeded)
            {
                if(! string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                {
                    return Redirect(returnUrl);
                }

                if(User.IsInRole(SD.RoleAdmin) || User.IsInRole(SD.RoleEmployee))
                {
                    return RedirectToAction("Index", "DashBoard", new { area = "Admin" });
                }
                         
                return RedirectToAction("Index", "Home", new { area = "Customer" });
            }
            else if (result.IsLockedOut == true)
            {
                ModelState.AddModelError(string.Empty, "This Account Has Been Locked");
                return View(loginVM);
            }


            ModelState.AddModelError(string.Empty, "Invalid login attempt");
             return View(loginVM);
        }

        [HttpGet]
        public IActionResult Register(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;


            var model = new RegisterVM();
            
            if (User.IsInRole(SD.RoleAdmin))
            {
                model.RoleList = [
                     new SelectListItem{Text = SD.RoleAdmin , Value = SD.RoleAdmin },
                      new SelectListItem{Text = SD.RoleCustomer , Value = SD.RoleCustomer },
                    new SelectListItem{Text = SD.RoleEmployee , Value = SD.RoleEmployee }
                    ];
            }
            else
            {
                model.RoleList = new List<SelectListItem>();
            }

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterVM registerVM , string? returnUrl = null)
        {
            if( !await _roleManager.RoleExistsAsync(SD.RoleCustomer))
               {
                await _roleManager.CreateAsync(new IdentityRole(SD.RoleEmployee));
                await _roleManager.CreateAsync(new IdentityRole(SD.RoleCustomer));
                await _roleManager.CreateAsync(new IdentityRole(SD.RoleAdmin));

            }

            if(!ModelState.IsValid)
            {
                var Roles = new List<SelectListItem>
                {
                    new SelectListItem{Text = SD.RoleAdmin , Value = SD.RoleAdmin },
                    new SelectListItem{Text = SD.RoleCustomer , Value = SD.RoleCustomer },
                    new SelectListItem{Text = SD.RoleEmployee , Value = SD.RoleEmployee }
                };
                registerVM.RoleList = Roles;
                return View(registerVM);
            }
            ApplicationUser applicationUser = new()
            {
            UserName = registerVM.Email ,
            Email = registerVM.Email ,
            Name = registerVM.Name ,
            PhoneNumber = registerVM.PhoneNumber,
            StreetAddress = registerVM.StreetAddress ,
            City = registerVM.City ,
            State = registerVM.State ,
            PostalCode = registerVM.PostalCode ,
            };

           var result = await _userManager.CreateAsync(applicationUser , registerVM.Password);
            if (result.Succeeded)
            {
                if(!string.IsNullOrEmpty(registerVM.Role) && User.IsInRole(SD.RoleAdmin))
                {
                    await _userManager.AddToRoleAsync(applicationUser, registerVM.Role);
                    TempData["success"] = $"User '{applicationUser.Name}' created successfully with role '{registerVM.Role}'.";
                    return RedirectToAction("Index", "Users", new { area = "Admin" });
                }
                else
                {
                    await _userManager.AddToRoleAsync(applicationUser, SD.RoleCustomer);
                    await _signInManager.SignInAsync(applicationUser, isPersistent: false);
                    if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    {
                        return Redirect(returnUrl);
                    }
                    return RedirectToAction("Index", "Home", new { area = "Customer" });
                }
            
                }
                else
                {
                    foreach(var error in result.Errors)
                    {
                        ModelState.AddModelError(string.Empty, error.Description);
                    }
                }


            return View(registerVM);

        }

        public IActionResult AccessDenied()
        {
            return View();
        }

        public async Task<IActionResult> LogOut()
        {
            await _signInManager.SignOutAsync();
            HttpContext.Session.SetInt32(SD.SessionCart, 0);
            return RedirectToAction("Index", "Home", new { area = "Customer" });
        }

        //private async Task UpdateCartSessionAsync()
        //{
        //    var claimsIdentity = (ClaimsIdentity)User.Identity;
        //    var userId = claimsIdentity?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        //    var count = await _shoppingCartService.GetCartCountAsync(userId);

        //    if (!string.IsNullOrEmpty(userId))
        //    {
        //        HttpContext.Session.SetInt32(SD.SessionCart, count);
        //    }
        //}

    }
}
