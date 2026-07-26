using BulkyBook.Business.Services.IServices;
using BulkyBook.Models;
using BulkyBook.Models.ViewModels;
using BulkyBook.Utility;
using BulkyBookWeb.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections;
using static Microsoft.CodeAnalysis.CSharp.SyntaxTokenParser;

namespace BulkyBookWeb.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.RoleAdmin)]
    public class UserController : Controller
    {
      
        private readonly IApplicationUserService _applicationUserService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        public UserController(IApplicationUserService applicationUserService , UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
           _applicationUserService = applicationUserService;
            _userManager = userManager;
            _roleManager = roleManager;
        }

     
        public async Task<IActionResult> Index()
        {
           
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            //var users = await _applicationUserService.GetAllUsersAsync();
            //List<UsersWithRoleVM> usersWithRoleList = new();

            //foreach (var User in users)
            //{
            //    string role = (await _userManager.GetRolesAsync(User)).FirstOrDefault();
            //    UsersWithRoleVM vm = new()
            //    {
            //        ApplicationUser = User,
            //        Role = role
            //    };
            //    usersWithRoleList.Add(vm);
            //}

            IEnumerable<UsersWithRoleVM> usersWithRoleList = await _applicationUserService.GetAllUsersWithRoleAsync();
            // return Json(usersWithRoleList);
            return Json(new { data = usersWithRoleList });
        }

        public async Task<IActionResult>LockAndUnLockUser(string id)
        {
            var user = await _applicationUserService.GetUserByIdAsync(id);
            if (user.LockoutEnd > DateTimeOffset.UtcNow)
            {
                user.LockoutEnd = null;
                TempData["success"] = "User is Unlocked";
            }
            else
            {
                user.LockoutEnd = DateTimeOffset.UtcNow.AddYears(100);
                TempData["success"] = "User is locked";
            }

            await _userManager.UpdateAsync(user);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> RoleManagement(string id)
        {
            ApplicationUser user =  await _applicationUserService.GetUserByIdAsync(id);

            string CurrentRole = (await _userManager.GetRolesAsync(user)).FirstOrDefault();
            RoleManagementVM vm = new()
            {
                ApplicationUser = user,
                //RoleList = new List<SelectListItem>
                //{
                //    new SelectListItem{Text = SD.RoleAdmin , Value = SD.RoleAdmin },
                //    new SelectListItem{Text = SD.RoleEmployee , Value = SD.RoleEmployee },
                //    new SelectListItem{Text = SD.RoleCustomer , Value = SD.RoleCustomer}
                //} ,
                RoleList = _roleManager.Roles.Select(x => new SelectListItem
                {
                    Text = x.Name,
                    Value = x.Name
                }),

                Role = CurrentRole
            };

            return View(vm);
        }



        [HttpPost]
        public async Task<IActionResult> RoleManagement(RoleManagementVM roleManagementVM)
        {
            if (!ModelState.IsValid)
            {
                return RedirectToAction("RoleManagement", roleManagementVM.ApplicationUser.Id);
            }


            ApplicationUser user = await _applicationUserService.GetUserByIdAsync(roleManagementVM.ApplicationUser.Id);
            if (user == null)
            {
                return NotFound();
            }


            string CurrentRole = (await _userManager.GetRolesAsync(user)).FirstOrDefault();
            if (CurrentRole == roleManagementVM.Role)
            {
                return RedirectToAction(nameof(Index));
            }


            if (CurrentRole != null)
            {
                await _userManager.RemoveFromRoleAsync(user, CurrentRole);
            }

            await _userManager.AddToRoleAsync(user, roleManagementVM.Role);
            TempData["success"] = $"Role is updated to {roleManagementVM.Role}";


            return RedirectToAction(nameof(Index));
        }

            [HttpGet]
        public async Task<IActionResult> ChangePassword(string id)
        {
            ApplicationUser user = await _applicationUserService.GetUserByIdAsync(id);
            AdminChangePasswordVM vm = new()
            { 
                UserId = user.Id , 
                UserName = user.Name ,
                UserEmail = user.Email
            };

            return View(vm);

        }

        [HttpPost]
        public async Task<IActionResult> ChangePassword(AdminChangePasswordVM vm)
        {
            if(!ModelState.IsValid)
            {
                return View(vm);
            }

            ApplicationUser user = await _applicationUserService.GetUserByIdAsync(vm.UserId);
            if (user == null)
            {
                return NotFound();
            }

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var result = await _userManager.ResetPasswordAsync(user, token, vm.NewPassword);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }

                return View(vm);
            }

            return RedirectToAction("Index");
        }



    }
}
