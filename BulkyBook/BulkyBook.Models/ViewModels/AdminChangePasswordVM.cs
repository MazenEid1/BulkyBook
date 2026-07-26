using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BulkyBook.Models.ViewModels
{
    public class AdminChangePasswordVM
    {
        public string UserId { get; set; }

        [Display(Name = "User Name")]
        public string ?UserName { get; set; }

        [Display(Name ="User Email")]
        public string ?UserEmail { get; set; }


        [DataType(DataType.Password)]
        [Display(Name = "New Password")]
        [Required]
        public string NewPassword { get; set; }


        [DataType(DataType.Password)]
        [Display(Name = "Confirm Password")]
        [Compare("NewPassword" , ErrorMessage ="Password and confirmed Password do not match")]
        public string ConfirmPassword { get; set; }


    }
}
