using ALMS.Core.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ALMS.Web.DTO
{
    public class AccountViewModel
    {


    }
    public class ExternalLoginConfirmationViewModel
        {
            [Required]
            [Display(Name = "Email")]
            public string? Email { get; set; }
        }

        public class ExternalLoginListViewModel
        {
            public string? ReturnUrl { get; set; }
        }

        public class SendCodeViewModel
        {
            public string? SelectedProvider { get; set; }
          //  public ICollection<System.Web.Mvc.SelectListItem> Providers { get; set; }
            public string? ReturnUrl { get; set; }
            public bool RememberMe { get; set; }
        }

        public class VerifyCodeViewModel
        {
            [Required]
            public string? Provider { get; set; }

            [Required]
            [Display(Name = "Code")]
            public string? Code { get; set; }
            public string? ReturnUrl { get; set; }

            [Display(Name = "Remember this browser?")]
            public bool RememberBrowser { get; set; }

            public bool RememberMe { get; set; }
        }

        public class ForgotViewModel
        {
            [Required]
            [Display(Name = "Email")]
            public string? Email { get; set; }
        }

        public class LoginViewModel
        {
            //  [Required]
            //  [Display(Name = "Email")]
            [EmailAddress]
            public string? Email { get; set; }

            [Required]
            [DataType(DataType.Password)]
            [Display(Name = "Password")]
            public string? Password { get; set; }

            [Display(Name = "Remember me?")]
            public bool RememberMe { get; set; }
            public string? ReturnUrl { get; set; }
            [Required]
            [Display(Name = "Username")]
            public string? UserName { get; set; }
            public string? SecurityAnswer { get; set; }


        }

        public class RegisterViewModel:BaseDTO
        {
            [Required]
            [EmailAddress]
            [Display(Name = "Email")]
            public string? Email { get; set; }

            [Required]
         //   [string?Length(100, ErrorMessage = "The {0} must be at least {2} characters long.", MinimumLength = 6)]
            [DataType(DataType.Password)]
            [Display(Name = "Password")]
            public string? Passcode { get; set; }

            [DataType(DataType.Password)]
            [Display(Name = "Confirm password")]
            [Compare("Passcode", ErrorMessage = "The password and confirmation password do not match.")]
            public string? ConfirmPassword { get; set; }

            [Display(Name = "Company")]
            public string? CompanyName { get; set; }
            [Display(Name = "FirstName")]
            public string? FirstName { get; set; }
            [Display(Name = "LastName")]
            public string? LastName { get; set; }
            [Display(Name = "Website URL")]
            public string? WebSite { get; set; }
            [Display(Name = "Address")]
            public string? Address { get; set; }
            [Display(Name = "City")]
            public string? City { get; set; }
            [Display(Name = "Country")]
            public string? Country { get; set; }
            [Display(Name = "Phone")]
            public string? Phone { get; set; }


        

        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string? Password { get; set; }

        [Display(Name = "Remember me?")]
        public bool RememberMe { get; set; }
        public string? ReturnUrl { get; set; }
        [Required]
        [Display(Name = "Username")]
        public string? UserName { get; set; }
        public string? SecurityAnswer { get; set; }



    }

        public class RegisterExternalLoginModel
        {
            [Required]
            [Display(Name = "User name")]
            public string? UserName { get; set; }

            public string? ExternalLoginData { get; set; }

            [Display(Name = "Full name")]
            public string? FullName { get; set; }

            [Display(Name = "Personal page link")]
            public string? Link { get; set; }
        }

        public class ProfileViewModel
    {
            public string? Id { get; set; }

            [Required]
            [EmailAddress]
            [Display(Name = "Email")]
            public string? Email { get; set; }

            [Display(Name = "UserName")]
            public string? UserName { get; set; }

           
            [Display(Name = "Password")]
            public string? Password { get; set; }

            [Display(Name = "Company")]
            public string? Company { get; set; }
          
            [Display(Name = "LastName")]
            public string? Lastname { get; set; }
            [Display(Name = "Other Names")]
            public string? Othernames { get; set; }

            public string? Phone { get; set; }


            [DisplayName("Company Name")]
            public string? CompanyName { get; set; }

            [DisplayName("Contact Name")]
            public string? ContactName { get; set; }

            [DisplayName("Contact Title")]
            public string? ContactTitle { get; set; }
            [Display(Name = "Address")]
            public string? Address { get; set; }

            [DisplayName("Fax")]
            public string? Fax { get; set; }

      
            [DisplayName("WebSite")]
            public string? WebSite { get; set; }

     

            [DisplayName("City")]
            public string? City { get; set; }

            [DisplayName("Country")]
            public string? Country { get; set; }


            [DisplayName("Postal Code")]
            public string? PostalCode { get; set; }

            public bool? IsSuperUser { get; set; }
            public bool? IsEmployee { get; set; }
            [Display(Name = "Role")]
            public string? RoleName { get; set; }
            public ApplicationUser? user { get; set; }
            public Customer? customer { get; set; }
            public ResetPasswordViewModel resetPasswordViewModel { get; set; }
   

        public string? FullName
        {
            get
            {
                return Lastname + ", " + Othernames;
            }
        }
    }

    public class EmpViewModel
    {
        [Required]
        [EmailAddress]
        [Display(Name = "Email")]
        public string? Email { get; set; }
        public string? UserName { get; set; }
        public string? Company { get; set; }
        public string? Password { get; set; }
        public string? LastName { get; set; }
        public string? FirstName { get; set; }
        public string? Role { get; set; }
        public bool? IsSuperUser { get; set; }

    }

    public class ResetPasswordViewModel
        {
            [Required]
            [EmailAddress]
            [Display(Name = "Email")]
            public string? Email { get; set; }
            public string? Username { get; set; }
            [Required]
           // [string?Length(100, ErrorMessage = "The {0} must be at least {2} characters long.", MinimumLength = 6)]
            [DataType(DataType.Password)]
            [Display(Name = "Password")]
            public string? Password { get; set; }

            [DataType(DataType.Password)]
            [Display(Name = "Confirm password")]
            [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
            public string? ConfirmPassword { get; set; }

            public string? Code { get; set; }
        }

        public class ForgotPasswordViewModel
        {
            [Required]
            [EmailAddress]
            [Display(Name = "Email")]
            public string? Email { get; set; }
        }



        public class EmailViewModel
        {

            public string? Othernames { get; set; }
            public string? Lastname { get; set; }
            public string? Password { get; set; }

        }

    }
