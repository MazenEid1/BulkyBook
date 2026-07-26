using System;
using System.Collections.Generic;
using System.Text;

namespace BulkyBook.Models.ViewModels
{
    public class UsersWithRoleVM
    {
        public ApplicationUser ApplicationUser { get; set; }
        public string Role { get; set; }
        public bool IsLocked =>
            ApplicationUser.LockoutEnd > DateTimeOffset.UtcNow;
    }
}
