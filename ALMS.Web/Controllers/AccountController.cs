using ALMS.Core;
using ALMS.Core.Interfaces;
using ALMS.Core.Interfaces.IUnitOfWork;
using ALMS.Core.Models;
using ALMS.Infrastructure.DbContexts;
using ALMS.Infrastructure.Helper;
using ALMS.Infrastructure.Repository;
using ALMS.Web.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Security.Claims;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using System.Web;





namespace ALMS.Web.Controllers
{
    [Authorize]



    public class AccountController : Controller

    {


        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly IEmailSender _emailManager;
        private readonly ILogger<AccountController> _logger;
        private readonly IUnitOfWork _unitOfWork;

        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            RoleManager<ApplicationRole> roleManager,
            IEmailSender emailManager,
            IUnitOfWork unitOfWork,
            ILogger<AccountController> logger)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
            _emailManager = emailManager;
            _unitOfWork = unitOfWork;
            _logger = logger;
        }



        public async Task<IActionResult> Index()
        {
            return View();
        }



        [AllowAnonymous]
        public async Task<IActionResult> Error()
        {

            return View();
        }



        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Login(string? returnUrl = null)
        {
            var model = new RegisterViewModel { ReturnUrl = returnUrl };
            return View(model);
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Login(RegisterViewModel model)
        {
            //if (!ModelState.IsValid)
            //{
            //    var errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage));
            //    return Json(new { success = false, message = string.Join("<br>", errors) });
            //}


            var user = await _userManager.FindByNameAsync(model.UserName);
            if (user == null)
                return Json(new { success = false, message = "Invalid username or password." });

            var result = await _signInManager.PasswordSignInAsync(user, model.Password, false, true);
           
            if (result.IsLockedOut)
            {
                return Json(new { success = false, message = "Your account is locked. Please contact admin." });
            }


            if (!result.Succeeded)

               
            return Json(new { success = false, message = "Login failed. Check your credentials." });

            if (user.Status == "Inactive") return Json(new { success = false, message = "Your account is inactive. Please contact admin." });

            return Json(new { success = true, message = "Login successful!", redirectUrl = "/Home/Index" });
        }
        

        private string GetRedirectUrl(string returnUrl)
        {
            if (string.IsNullOrEmpty(returnUrl) || !Url.IsLocalUrl(returnUrl))
            {
                return Url.Action("Index", "Home");
            }

            return returnUrl;
        }


        [HttpPost]
        public async Task<IActionResult> LogOut()
        {
            await _signInManager.SignOutAsync();
            _logger.LogInformation("User logged out.");
            return RedirectToAction(nameof(Login));
        }

        public async Task<IActionResult> profile()
        {




            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return NotFound();

            //var model = new ProfileViewModel
            //{
            //    Username = user.UserName ?? "",
            //    FullName = user.FullName,
            //    Email = user.Email ?? ""
            //};

            ViewBag.UserName = user.UserName ?? "";
            var username = user.UserName;

            //  return View(model);


            var data = _unitOfWork.Employees.FindAsync(x => x.User.UserName == username).Result.Select(x => new ProfileViewModel()
            {
                // Othernames = x.Othernames,
                UserName = username,
                Lastname = x.User.Lastname,
                Email = x.User.Email,
                customer = _unitOfWork.Customers.FindAsync(c => c.Email == user.Email).Result.FirstOrDefault(),
            }).FirstOrDefault();
            return View(data);

        }

        public async Task<IActionResult> ViewCustomer()
        {



            var data = _unitOfWork.Customers.GetAllAsync().Result.Select(x => new CustomerDTO()
            {

                Email = x.Email,
                UserId = x.Id.ToString() ?? "",
                CompanyName = x.CompanyName,
                ContactName = x.ContactName,
                ContactTitle = x.ContactTitle,
                Fax = x.Fax,
                Phone = x.Phone,
                WebSite = x.WebSite,
                Address = x.Address,
                City = x.City,
                Country = x.Country,
                PostalCode = x.PostalCode,
                Region = x.Region,
                CreatedBy = x.CreatedBy,
                CreatedOn = x.CreatedOn,
                UpdatedBy = x.UpdatedBy,
                UpdatedOn = x.UpdatedOn,
            }).ToList();


            return View(data);

        }





        [HttpGet]
        [AllowAnonymous]
        public IActionResult ForgotPassword() => View();

        [HttpPost]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                // Don't reveal that the user does not exist
                return RedirectToAction(nameof(ForgotPasswordConfirmation));
            }

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var callbackUrl = Url.Action(nameof(ResetPasswordViewModel), "Account", new { token, email = user.Email }, Request.Scheme);

            await _emailManager.SendEmailAsync(user.Email, $"{user.FullName} Password Reset", $"Reset your password by clicking <a href='{callbackUrl}'>here</a>.");
                

            return RedirectToAction(nameof(ForgotPasswordConfirmation));
        }

        [HttpGet]
        public IActionResult ForgotPasswordConfirmation() => View();

        private IActionResult RedirectToLocal(string? returnUrl)
        {
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index", "Home");
        }


       

       
       
       [HttpGet]
        public IActionResult ChangePassword()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ChangePassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var result = await _userManager.ChangePasswordAsync(user, model.Password, model.ConfirmPassword);

            if (result.Succeeded)
            {
                // Refresh sign-in cookie
                await _signInManager.RefreshSignInAsync(user);

                _logger.LogInformation($"User {user.Email} changed password successfully.");

                TempData["SuccessMessage"] = "Your password has been changed successfully.";
                return RedirectToAction("Profile", "Account");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }


        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Register()
        {
            RegisterViewModel model = new RegisterViewModel();
            return View(model);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var userExists = await _userManager.FindByEmailAsync(model.Email);
            if (userExists != null)
            {
                ModelState.AddModelError("", "User already exists with this email.");
                return View(model);
            }

            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                Lastname = model.LastName,
                Othernames = model.FirstName,
                IsEmployee = false,
                RegistrationDate = DateTime.UtcNow
            };

            var result = await _userManager.CreateAsync(user, model.Passcode);

            if (result.Succeeded)
            {
                // Assign role
                await _userManager.AddToRoleAsync(user, "Guest");

                // Save customer details
                var customer = new Customer
                {
                    CompanyName = model.CompanyName,
                    ContactName = $"{model.FirstName} {model.LastName}",
                   // CustomerId = user.Id,
                    Email = model.Email,
                    Phone = model.Phone,
                    Address = model.Address,
                    City = model.City,
                    Country = model.Country,
                    WebSite = model.WebSite,
                    CreatedOn = DateTime.UtcNow,
                    CreatedBy = model.Email
                };
                _unitOfWork.Customers.AddAsync(customer);

                await _unitOfWork.SaveChangesAsync();

                // Generate confirmation token
                var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));

                var confirmationLink = Url.Action(
                    "ConfirmEmail",
                    "Account",
                    new { userId = user.Id, token = encodedToken },
                    protocol: Request.Scheme);

                // Send email
                var subject = "Confirm your email";
                var message = $@"
                    <p>Dear {model.FirstName},</p>
                    <p>Thank you for registering. Please confirm your email by clicking the link below:</p>
                    <p><a href='{confirmationLink}'>Confirm Email</a></p>
                    <p>Regards,<br/>YourApp Team</p>";

                await _emailManager.SendEmailAsync(model.Email, subject, message);

                // Optionally auto sign in
                await _signInManager.SignInAsync(user, isPersistent: false);

                return RedirectToAction("EmailConfirmationSent");
            }

            foreach (var error in result.Errors)
                ModelState.AddModelError("", error.Description);

            return View(model);
        }


       



        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> AddUser(EmpViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var existingUser = await _userManager.FindByEmailAsync(model.Email);
            if (existingUser != null)
            {
                ModelState.AddModelError("", "User already exists.");
                return View(model);
            }

            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                Lastname = model.LastName,
                Othernames = model.FirstName,
                IsEmployee = true
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                // Ensure role exists
                if (!await _roleManager.RoleExistsAsync(model.Role))
                {
                    await _roleManager.CreateAsync(new ApplicationRole { Name = model.Role });
                }

                // Assign role
                await _userManager.AddToRoleAsync(user, model.Role);

                // Add custom claim
                await _userManager.AddClaimAsync(user, new Claim("Role", model.Role));

                // Sign in user
                await _signInManager.SignInAsync(user, isPersistent: false);

                _logger.LogInformation($"User '{user.Email}' created and assigned role '{model.Role}'.");

                return RedirectToAction("SetUser", "Setting");
            }

            // Log and return errors
            var errorMessages = string.Join("; ", result.Errors.Select(e => e.Description));
            _logger.LogError("User creation failed: {Errors}", errorMessages);

            ViewBag.ErrorMessage = $"User creation failed: {errorMessages}";
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateProfile(ProfileViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _unitOfWork.Users.FindOneAsync(u => u.UserName == model.UserName);
            if (user == null)
                return NotFound("User not found.");

            // Update user fields
            user.Email = model.Email;
            user.Lastname = model.Lastname;
            user.Othernames = model.Othernames;
            // user.PhoneNumber = model.;

            if (!user.IsEmployee) { 
                // add other user info like company name etc

            } else {
             
            
            }


                _unitOfWork.Users.Update(user);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation($"Profile updated for user: {user.Email}");

            return RedirectToAction("Profile", "Account");
        }
    
       
       



    }


}
