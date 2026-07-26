using BulkyBook.Models;
using BulkyBook.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace BulkyBook.Business.Services.IServices
{
    public interface IApplicationUserService
    {
        Task<ApplicationUser?> GetUserByIdAsync(string userId);
        Task <IEnumerable<ApplicationUser>>GetAllUsersAsync();

        Task<IEnumerable<UsersWithRoleVM>> GetAllUsersWithRoleAsync();
    }
}
