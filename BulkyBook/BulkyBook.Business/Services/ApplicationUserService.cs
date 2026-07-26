using BulkyBook.Business.Services.IServices;
using BulkyBook.Models;
using BulkyBook.Models.ViewModels;
using BulkyBookWeb.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace BulkyBook.Business.Services
{
    public class ApplicationUserService : IApplicationUserService
    {
        private readonly ApplicationDbContext _context;
        public ApplicationUserService(ApplicationDbContext contex)
        {
            _context = contex;
        }

        public async Task<IEnumerable<ApplicationUser>> GetAllUsersAsync()
        {
            
            return await _context.ApplicationUsers.ToListAsync();
        }

        public async Task<IEnumerable<UsersWithRoleVM>> GetAllUsersWithRoleAsync()
        {
           
           
            var result =
                from UserRoles in _context.UserRoles
                join Roles in _context.Roles
                on UserRoles.RoleId equals Roles.Id
                join Users in _context.ApplicationUsers
                on UserRoles.UserId equals Users.Id
                select new UsersWithRoleVM
                {
                   ApplicationUser = Users,
                    Role = Roles.Name
                };
            return await result.ToListAsync();
        }

        public async Task<ApplicationUser?> GetUserByIdAsync(string userId)
        {
            return await _context.ApplicationUsers.FirstOrDefaultAsync(x => x.Id == userId);
        }
    }
}
