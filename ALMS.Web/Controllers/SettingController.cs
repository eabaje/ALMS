
using ALMS.Core;
using ALMS.Core.Interfaces;
using ALMS.Core.Interfaces.IUnitOfWork;
using ALMS.Core.Models;
using ALMS.Infrastructure.Helper;
using ALMS.Web.DTO;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using System.Data;
using System.Reflection;
using System.Security.Claims;


namespace ALMS.Web.Controllers
{
    [Authorize]
    public class SettingController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEmailSender _emailManager;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IEmailTemplateService _emailTemplateService;
        private readonly IWebHostEnvironment _env; 
        private readonly IConfiguration _config;
        private readonly ILogger<SettingController> _logger;

        public SettingController(
            IUnitOfWork unitOfWork,
            IEmailSender emailManager,
            IEmailTemplateService emailTemplateService,
            RoleManager<ApplicationRole> roleManager,
            UserManager<ApplicationUser> userManager, 
            IWebHostEnvironment env,
            IConfiguration config,
            ILogger<SettingController> logger)
        {
            _unitOfWork = unitOfWork;
            _emailManager = emailManager;
            _emailTemplateService = emailTemplateService;
            _roleManager = roleManager;
            _userManager = userManager;
            _env = env;
            _config = config;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            return View();
        }


        #region Parameter
        [HttpGet]
        public async Task<IActionResult> SetParameter()
        {
            var data = await _unitOfWork.CoCParameters
                .GetAllAsync(orderBy: q => q.OrderByDescending(p => p.CoCParamId));

            ViewBag.Param = data;
            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> SetParameter(string ParamName, string ParamConstant, string ddlParamName)
        {
            try
            {
                int id = int.Parse(ddlParamName);
                var existing = await _unitOfWork.CoCParameterConstants
                    .FindAsync(p => p.CoCParamId == id);

                if (!existing.Any())
                {
                    var cocP = new CoCParameterConstant
                    {
                        ParamConstant = ParamConstant,
                        ParamName = ParamName,
                        CreatedBy = User.Identity?.Name,
                        CreatedOn = DateTime.UtcNow
                    };

                    await _unitOfWork.CoCParameterConstants.AddAsync(cocP);
                   // await _unitOfWork.SaveChangesAsync();

                    return Json($"Created Parameter: {ParamName}");
                }
                else
                {
                    var entity = existing.First();
                    entity.ParamConstant = ParamConstant;
                    entity.ParamName = ParamName;
                    entity.UpdatedBy = User.Identity?.Name;
                    entity.UpdatedOn = DateTime.UtcNow;

                   await _unitOfWork.CoCParameterConstants.UpdateAsync(entity);
                    await _unitOfWork.SaveChangesAsync();

                    return Json($"Updated Parameter: {ParamName}");
                }
            }
            catch (Exception e)
            {
                return Json($"An Error occurred: {e.Message}");
            }
        }
        #endregion


        #region ROLE
        public async Task<IActionResult> GetRole()
        {
            try
            {
                var roles = await _unitOfWork.Roles
                    .GetAllAsync(orderBy: q => q.OrderBy(r => r.Name));

                var roleList = roles.Select(r => new SelectListItem
                {
                    Value = r.Name,
                    Text = r.Name
                }).ToList();

                return View(roleList);
            }
            catch (Exception e)
            {
                ViewBag.Message = $"Error: {e.Message}";
                return View();
            }
        }
        public async Task<IActionResult> getRoleAll()
        {
            try
            {
               
            var rolelist = (await _unitOfWork.Roles.GetAllAsync()).OrderBy(r => r.Name).ToList();
                //return Json(rolelist);
                return View(rolelist);
            }
              catch (Exception e)
            {
                ViewBag.Message = "A problem occured.Kindly check with your administrator !";
                return View();
            }
        }

        [HttpPost]
        //  public JsonResult SetRole(string RoleName)
        public async Task<IActionResult> SetRole(string roleName)
        {
            try
            {
                if (!await _roleManager.RoleExistsAsync(roleName))
                {
                    var role = new ApplicationRole { Name = roleName };
                    await _roleManager.CreateAsync(role);
                }

                ViewBag.Message = "Role created successfully!";
                return RedirectToAction("SetUser", "Setting");
            }
            catch (Exception e)
            {
                ViewBag.Message = $"Error: {e.Message}";
                return RedirectToAction("SetUser", "Setting");
            }
        }

        [HttpGet]
        public async Task<IActionResult> EditRoles(string roleName)
        {
            try
            {
                var role = await _roleManager.FindByNameAsync(roleName);
                return View(role);
            }
            catch (Exception e)
            {
                ViewBag.Message = $"Error: {e.Message}";
                return View();
            }
        }

        [HttpPost]
        public async Task<IActionResult> EditRoles(string roleName, string oldRoleName)
        {
            try
            {
                var role = await _roleManager.FindByNameAsync(oldRoleName);
                if (role == null) return Json("Role not found!");

                role.Name = roleName;
                var result = await _roleManager.UpdateAsync(role);

                return result.Succeeded
                    ? Json("Role Edited Successfully")
                    : Json("Operation Failed!");
            }
            catch (Exception e)
            {
                return Json($"Error: {e.Message}");
            }
        }
        public async Task<IActionResult> DeleteRoles(string roleName)
        {
            try
            {
                var role = await _roleManager.FindByNameAsync(roleName);
                if (role == null) return Json("Role not found!");

                var result = await _roleManager.DeleteAsync(role);

                return result.Succeeded
                    ? Json("Role deleted successfully")
                    : Json("Deletion failed");
            }
            catch (Exception e)
            {
                return Json($"Error: {e.Message}");
            }
        }
        //  Adding Roles to a user


        //  Adding Roles to a user
        [HttpPost]
        //  [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> RoleAddToUser(string UserName, string RoleName)
        {
            try
            {
                var user = await _unitOfWork.Users
                   .FindOneAsync(x => x.UserName == UserName)
                   ;

              //  var user = await _userManager.FindByNameAsync(UserName);
                if (user == null) return Json("User not found!");

                if (!await _roleManager.RoleExistsAsync(RoleName))
                    await _roleManager.CreateAsync(new ApplicationRole { Name = RoleName });

                if (await _userManager.IsInRoleAsync(user, RoleName))

                return Json($"User {UserName} has the role:{await GetRoleDescription(RoleName)} ");


                await _userManager.AddToRoleAsync(user, RoleName);

                return Json($"Added {UserName} to role {await GetRoleDescription(RoleName)} successfully");
            }
            catch (Exception e)
            {
                return Json($"Error: {e.Message}");
            }
        }







        #endregion




        #region USER ROLE


        public async Task<IActionResult> ViewUsers()
        {
            try
            {
               

                // Step 1: Get all users
                var users = await _unitOfWork.Users.GetAllAsync();

                // Step 2: Get all user-role mappings and roles in a single query
                var userRoles = await _unitOfWork.UserRoles.GetAllAsync();
                var roles = await _unitOfWork.Roles.GetAllAsync();

                // Step 3: Build a lookup for faster access
                var roleLookup = roles.ToDictionary(r => r.Id, r => r.Name);
                var userRoleLookup = userRoles.GroupBy(ur => ur.UserId)
                    .ToDictionary(g => g.Key, g => g.Select(ur => roleLookup.ContainsKey(ur.RoleId) ? roleLookup[ur.RoleId] : "Unknown").ToList());

                // Step 4: Build DTOs
                var data = users.Select(u => new UserDTO
                {
                    UserId = u.Id,
                    Username = u.UserName,
                    FullName = $"{u.Lastname} {u.Othernames}",
                    Email = u.Email,
                    IsEmployee = u.IsEmployee,
                    Status = u.Status,
                    RegistrationDate = u.RegistrationDate,
                    Role = userRoleLookup.ContainsKey(u.Id)
                        ? string.Join(", ", userRoleLookup[u.Id])
                        : "No Role"
                }).ToList();




                ViewBag.GetRoleDescription = new Func<string, Task<string>>(GetRoleDescription);

                //ViewBag.GetRoleDescription = new Func<string, string>(roleId =>
                //{
                //    return GetRoleDescription(roleId).GetAwaiter().GetResult(); // Forces sync wait
                //});

                ViewBag.Role = roles
                    .OrderBy(r => r.Name)
                    .Select(rr => new SelectListItem { Value = rr.Id, Text = rr.Name })
                    .ToList();

                ViewBag.Users = users
                    //.OrderBy(u => u.UserName)
                    //.Select(uu => new SelectListItem { Value = uu.UserName, Text = uu.UserName })
                    .ToList();

                return View(data);
            }
            catch (Exception e)
            {
                ViewBag.Message = "A problem occurred. Kindly check with your administrator!";
                return View();
            }
        }

        [HttpGet]
        public async Task<IActionResult> EditUser(string id)
        {
            try
            {
                if (string.IsNullOrEmpty(id))
                {
                    ViewBag.Message = "Invalid user ID.";
                    return View();
                }

                // Get user from Identity via UnitOfWork context
                var user = await _unitOfWork.Users
                   // .Include(u => u.Roles)
                    .FindOneAsync(u => u.Id == id);

                if (user == null)
                {
                    ViewBag.Message = "User not found.";
                    return View();
                }

                // Get the user’s roles
                var userRolesWithDetails = await (
                 from ur in _unitOfWork.Context.Set<ApplicationUserRole>()
                 join r in _unitOfWork.Context.Set<ApplicationRole>()
                     on ur.RoleId equals r.Id
                 where ur.UserId == id
                 select new
                 {
                    // RoleId = ur.RoleId,
                   //  UserId = ur.UserId,
                     RoleName = r.Name,
                   //  RoleDescription = r.Description
                 }
             ).ToListAsync();
                //var UserRoles = await _unitOfWork.UserRoles.FindAsync(e => e.RoleId == id);

                //var allRole = await _unitOfWork.Roles.FindAsync(e => e.Id == id);

                // Get all roles for dropdown
                var allRoles = await _unitOfWork.Roles.GetAllAsync();
                ViewBag.Roles = allRoles
                    .OrderBy(r => r.Name)
                    .Select(r => new SelectListItem
                    {
                        Value = r.Name,
                        Text = r.Description ?? r.Name
                    }).ToList();

                // Retrieve linked employee and customer
               // var employee = (await _unitOfWork.Users.FindAsync(e => e.Email == user.Email)).FirstOrDefault();
               // var customer = (await _unitOfWork.Customers.FindAsync(c => c.Email == user.Email)).FirstOrDefault();

                // Construct the view model
                var profile = new ProfileViewModel
                {
                    Id = user.Id,
                    UserName = user.UserName,
                    Lastname = user.Lastname,
                    Othernames = user.Othernames,
                    Email = user.Email,
                    IsEmployee = user.IsEmployee ,
                    RoleName = string.Join(",", userRolesWithDetails),
                   // user = employee,
                  //  customer = customer
                };

                return View(profile);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading user for edit (ID: {UserId})", id);
                ViewBag.Message = "A problem occurred. Please contact your administrator!";
                return View();
            }
        }

        [HttpPost]
        public async Task<IActionResult> UpdateUser(ProfileViewModel model)
        {
            try
            {
                if (string.IsNullOrEmpty(model.UserName))
                    return Json("Username should not be empty");

                var user = await _unitOfWork.Users.FindOneAsync(c => c.Id == model.Id);
                if (user == null)
                    return Json("User does not exist in records");

                //if (user.IsEmployee && !user.IsEmployee)
                //{
                //    var customer = (await _unitOfWork.Users.FindAsync(c => c.Email == model.Email))
                //                   .FirstOrDefault();
                //    if (customer != null)
                //    {
                //        customer.CustomerId = model.customer.CustomerId;
                //        customer.ContactName = model.FullName;
                //        customer.CompanyName = model.customer.CompanyName;
                //        customer.Address = model.customer.Address;
                //        customer.Email = model.Email;

                //        _unitOfWork.Users.Update(customer);
                //    }
                //}

                user.Othernames = model.Othernames;
                user.UserName = model.UserName;
                user.Lastname = model.Lastname;
                user.Email = model.Email;

               await _unitOfWork.Users.UpdateAsync(user);
               // await _unitOfWork.SaveAsync();

                return Json($"Updated User: {model.FullName}");
            }
            catch (Exception e)
            {
                ViewBag.Message = "A problem occurred. Kindly check with your administrator!";
                return Json("An Error occurred: " + e.Message);
            }
        }

        private async Task<string> GetRoleDescription(string RoleName)
        {

            if (string.IsNullOrEmpty(RoleName))
                return ("Role name should not be empty");

          
            var RoleStr = string.Empty;
            
                if (RoleName.Contains(","))
                {
                    string[] role = RoleName.Split(',');
                    for (var j = 0; j < role.Length - 1; j++)
                    {

                    // check  if eroe exists
                    if (await _roleManager.RoleExistsAsync(role[j])){  
                        RoleStr = (await _unitOfWork.Roles.FindOneAsync(p => p.Name == role[j])).Description ?? role[j];
                            }
                    }


                }
                 else {

                    if (await _roleManager.RoleExistsAsync(RoleName))
                    {

                    RoleStr = (await _unitOfWork.Roles.FindOneAsync(p => p.Name == RoleName)).Description ?? RoleName;
                    }
                }
            return RoleStr;
        }








        // ✅ Change Password
        [HttpPost]
        public async Task<IActionResult> ChangePassword(string userName, string password)
        {
            try
            {
                var user = await _unitOfWork.Users
                    .FindOneAsync(x => x.UserName == userName)
                    ;

                if (user == null)
                    return Json("User does not exist in records");

                string resetToken = await _userManager.GeneratePasswordResetTokenAsync(user);
                var result = await _userManager.ResetPasswordAsync(user, resetToken, password);

                if (result.Succeeded)
                {
                    user.LastDatePasswordWasChanged = DateTime.UtcNow;
                    user.LastLoginTime = DateTime.UtcNow;
                    user.ForceChangeOfPassword = false;

                    await _unitOfWork.Users.UpdateAsync(user);
                  

                    return Json("Password changed successfully");
                }

                return Json("Password change failed! Contact Administrator");
            }
            catch (Exception e)
            {
                return Json("An error occurred: " + e.Message);
            }
        }

        // ✅ Set User View
        public async Task<IActionResult> SetUser()
        {
            try
            {
                var users = await _unitOfWork.Users.GetAllAsync();
                var roles = await _unitOfWork.Roles.GetAllAsync();
                ViewBag.Roles = roles
                   .OrderBy(r => r.Name)
                   .Select(rr => new SelectListItem { Value = rr.Id, Text = rr.Name })
                   .ToList();

                ViewBag.Users = users
                    .OrderBy(u => u.UserName)
                    .Select(uu => new SelectListItem { Value = uu.UserName, Text = uu.UserName })
                    .ToList();
               

                return View();
            }
            catch (Exception e)
            {
                ViewBag.Message = "A problem occurred. Kindly check with your administrator!";
                return View();
            }
        }

        // ✅ Add User
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> AddUser(EmpViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                    return Json("Invalid data. Please check your inputs.");

                var existingUser = await _userManager.FindByEmailAsync(model.Email);
                if (existingUser != null)
                    return Json("User already exists.");

                var user = new ApplicationUser
                {
                    UserName = model.Email,
                    Email = model.Email,
                    Lastname = model.LastName,
                    Othernames = model.FirstName,
                    IsEmployee = true,
                    RegistrationDate = DateTime.UtcNow
                };

                var result = await _userManager.CreateAsync(user, model.Password);
                if (!result.Succeeded)
                    return Json("User creation failed: " + string.Join(", ", result.Errors.Select(e => e.Description)));

                if (!await _roleManager.RoleExistsAsync(model.Role))
                    await _roleManager.CreateAsync(new ApplicationRole { Name = model.Role } );

                await _userManager.AddToRoleAsync(user, model.Role);

                var identity = await _userManager.CreateAsync(user);
                var claimsIdentity = new ClaimsIdentity(new[]
                {
                new Claim(ClaimTypes.Role, model.Role)
            }, "ApplicationCookie");

                await HttpContext.SignInAsync("ApplicationCookie", new ClaimsPrincipal(claimsIdentity));

                return Json("User created successfully");
            }
            catch (Exception e)
            {
                return Json("An error occurred: " + e.Message);
            }
        }

        // ✅ Toggle Active Status
        [HttpPost]
        public async Task<JsonResult> SetActive(string id)
        {
            try
            {
                var user = await _unitOfWork.Users.FindOneAsync(p => p.Id == id);
                var roles = await _unitOfWork.Roles.GetAllAsync();

                if (user == null)
                    return Json("User not found");

                if (Enum.TryParse<Status>(user.Status, out var currentStatus))
                {
                    // Toggle between Active and Inactive
                    user.Status = (currentStatus == Status.Active ? Status.Inactive : Status.Active).ToString();
                }
                else
                {
                    // Default fallback (optional)
                    user.Status = Status.Inactive.ToString();
                }

                //   user.Status = user.Status==Status.Active  ? Status.Inactive : Status.Active;
                await _unitOfWork.Users.UpdateAsync(user);
                //   await _unitOfWork.CompleteAsync();

                return Json(user.Status);
            }
            catch (Exception e)
            {
                return Json("An error occurred: " + e.Message);
            }

        }

            [HttpPost]
            public async Task<IActionResult> DeleteRoleForUser(string userName, string roleName)
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(roleName))
                        return Json("Invalid input data.");

                    var user = await _unitOfWork.Users
                        .FindOneAsync(u => u.UserName==userName);

                    if (user == null)
                        return Json("User does not exist in records.");

                // var userRoles = await _unitOfWork.UserRoles.GetAllAsync(u => u.UserId == user.Id);

                var roles = await _userManager.GetRolesAsync(user);

               // var isInRole = await _userManager.IsInRoleAsync(user, roleName);
                    string message;

                if (roles != null && await _userManager.IsInRoleAsync(user, roleName))
                {
                    
                        var result = await _userManager.RemoveFromRoleAsync(user, roleName);
                        if (result.Succeeded)
                        {
                            await _unitOfWork.SaveChangesAsync();
                            message = "Role removed from this user successfully!";
                        }
                        else
                        {
                            message = $"Failed to remove role: {string.Join(", ", result.Errors.Select(e => e.Description))}";
                        }
                    }
                    else
                    {
                        message = "This user doesn't belong to the selected role.";
                    }

                    return Json(message);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error removing role from user {UserName}", userName);
                    return Json($"An error occurred: {ex.Message}");
                }
            }


            #endregion

        #region Upload Files/Repository
            [HttpGet]
            public async Task<IActionResult> Import()
            {
                try
                {
                    var uploads = await _unitOfWork.Uploads.GetAllAsync();

                    var uploadList = uploads
                        .OrderByDescending(p => p.UploadId)
                        .Select(p => new UploadDTO
                        {
                            UploadId = p.UploadId,
                            Category = p.Category,
                            RefId = p.RefId,
                            Directory = p.Directory,
                            FileName = p.FileName,
                            Comment = p.Comment,
                            CreatedBy = p.CreatedBy,
                            CreatedOn = p.CreatedOn,
                            UpdatedBy = p.UpdatedBy,
                            UpdatedOn = p.UpdatedOn
                        })
                        .ToList();

                    ViewBag.GetProjectTitle = new Func<string, Task<string>>(PageHelper.GetProjectTitleAsync);

                    return View(uploadList);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error fetching uploaded files.");
                    return View("Error", new { message = "Failed to load uploads." });
                }
            }

            [HttpPost]
            public async Task<IActionResult> UploadJobResult(
                IFormFile? fileUpload,
                IFormFile? fileToUpload,
                [FromForm] FormCollection form)
            {
                try
                {
                    if (form["hdAction"] == "Add")
                    {
                        if (form["ddlUploadType"] == "result")
                        {
                            var job = await _unitOfWork.Jobs.FindOneAsync(p => p.ProjectId == form["hdProjectId"]);

                            if (job == null)
                                return Json("Project not found.");

                            var fileName = await UploadFileAsync(fileToUpload, form["ProjectName"], form["hdProjectId"]);

                            job.FileName = fileName;
                            job.UpdatedOn = DateTime.UtcNow;
                            job.UpdatedBy = User.Identity?.Name;

                            _unitOfWork.Jobs.Update(job);

                            var upload = new Upload
                            {
                                RefId = form["hdProjectId"],
                                Category = form["ddlUploadType"],
                                FileName = fileName,
                                CreatedOn = DateTime.UtcNow,
                                CreatedBy = User.Identity?.Name
                            };

                            await _unitOfWork.Uploads.AddAsync(upload);
                            await _unitOfWork.SaveChangesAsync();

                            return Json("Job result uploaded successfully.");
                        }
                        else
                        {
                            var upload = new Upload
                            {
                                RefId = form["hdProjectId"],
                                Category = form["ddlUploadType"],
                                FileName = await UploadFileAsync(fileToUpload, form["ProjectName"], form["hdProjectId"]),
                                Comment = form["Comment"],
                                CreatedOn = DateTime.UtcNow,
                                CreatedBy = User.Identity?.Name
                            };

                            await _unitOfWork.Uploads.AddAsync(upload);
                            await _unitOfWork.SaveChangesAsync();

                            return Json("Job certificate uploaded successfully.");
                        }
                    }
                    else
                    {
                        var upload = await _unitOfWork.Uploads.FindOneAsync(p => p.UploadId == form["UploadId"]);
                        if (upload == null)
                            return Json("Upload record not found.");

                        var fileName = fileUpload != null && fileUpload.Length > 0
                            ? await UploadFileAsync(fileToUpload, form["ProjectName"], form["hdProjectId"])
                            : upload.FileName;

                        upload.FileName = fileName;
                        upload.UpdatedOn = DateTime.UtcNow;
                        upload.UpdatedBy = User.Identity?.Name;

                        _unitOfWork.Uploads.Update(upload);
                        await _unitOfWork.SaveChangesAsync();

                        return Json("Upload record updated successfully.");
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error uploading job result.");
                    return Json($"An error occurred: {ex.Message}");
                }
            }

            [HttpPost]
            public async Task<IActionResult> AutoCompleteProject(string prefix)
            {
                try
                {
                    var projects = await _unitOfWork.CoCs.FindAsync(p => p.RefID.StartsWith(prefix));

                    var result = projects.Select(item => new
                    {
                        label = item.ProjectTitle,
                        val = item.RefID
                    });

                    return Json(result);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error fetching project list for autocomplete.");
                    return Json(Array.Empty<object>());
                }
            }



        private async Task<string> UploadFileAsync(IFormFile file, string folderPath, string projectId)
        {
            if (file == null || file.Length == 0)
                return string.Empty;

            string safeFolder = PageHelper.RemoveWhitespace(folderPath);
            string uploadRoot = Path.Combine(_env.WebRootPath, "Uploads", safeFolder);

            if (!Directory.Exists(uploadRoot))
                Directory.CreateDirectory(uploadRoot);

            string extension = Path.GetExtension(file.FileName);
            string fileName = $"{projectId}_{DateTime.UtcNow:yyyyMMddHHmmss}{extension}";
            string filePath = Path.Combine(uploadRoot, fileName);

            await using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return fileName;
        }




        #endregion


        #region GENERIC FUNCTIONS


      

        [HttpPost]
        public async Task<IActionResult> UploadStateData(IFormFile fileToUpload)
        {
            if (fileToUpload == null || fileToUpload.Length == 0)
                return Json("No file uploaded.");

            try
            {
                string uploadsFolder = Path.Combine(_env.WebRootPath, "Uploads", "data");
                Directory.CreateDirectory(uploadsFolder);

                string filePath = Path.Combine(uploadsFolder, fileToUpload.FileName);
                if (System.IO.File.Exists(filePath))
                    System.IO.File.Delete(filePath);

                // Save uploaded Excel file
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await fileToUpload.CopyToAsync(stream);
                }

                // Read Excel data using ClosedXML
                var statesList = new List<States>();
                using (var workbook = new ClosedXML.Excel.XLWorkbook(filePath))
                {
                    var worksheet = workbook.Worksheet("LGAs"); // sheet name must match your Excel
                    var rows = worksheet.RangeUsed().RowsUsed().Skip(1); // skip header row

                    foreach (var row in rows)
                    {
                        var state = new States
                        {
                            State = row.Cell(1).GetString(),
                            LGA = row.Cell(2).GetString()
                        };
                        statesList.Add(state);
                    }
                }

                // Save to PostgreSQL using EF Core + Unit of Work (if available)
                await _unitOfWork.States.AddRangeAsync(statesList);
              //  await _unitOfWork.CompleteAsync();

                return Json("Uploaded and imported data successfully.");
            }
            catch (Exception ex)
            {
                return Json($"An error occurred: {ex.Message}");
            }
        }

      
        [HttpPost]
        public async Task<IActionResult> ImportExcelData([FromForm] ImportExcel imp, IFormFile fileToUpload)
        {
            if (fileToUpload == null || fileToUpload.Length == 0)
                return Json("No file uploaded.");

            try
            {
                // 🗂️ Save Excel file
                string uploadsFolder = Path.Combine(_env.WebRootPath, "Uploads", "data");
                Directory.CreateDirectory(uploadsFolder);
                string filePath = Path.Combine(uploadsFolder, fileToUpload.FileName);

                if (System.IO.File.Exists(filePath))
                    System.IO.File.Delete(filePath);

                await using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await fileToUpload.CopyToAsync(stream);
                }

                // 📖 Read Excel using ClosedXML
                var dt = new DataTable();
                using (var workbook = new XLWorkbook(filePath))
                {
                    var worksheet = workbook.Worksheet(imp.SheetName ?? workbook.Worksheets.First().Name);
                    bool firstRow = true;

                    foreach (var row in worksheet.RowsUsed())
                    {
                        if (firstRow)
                        {
                            foreach (var cell in row.Cells())
                                dt.Columns.Add(cell.Value.ToString()?.Trim());
                            firstRow = false;
                        }
                        else
                        {
                            dt.Rows.Add(row.Cells().Select(c => c.Value.ToString()?.Trim()).ToArray());
                        }
                    }
                }

                // 🧱 Dynamically map to entity
                var assembly = Assembly.GetExecutingAssembly();
                var entityType = assembly.GetTypes().FirstOrDefault(t => t.Name.Equals(imp.ddlTable, StringComparison.OrdinalIgnoreCase));

                if (entityType == null)
                    return Json($"Error: Entity {imp.ddlTable} not found in assembly.");

                var entities = new List<object>();

                foreach (DataRow row in dt.Rows)
                {
                    var entity = Activator.CreateInstance(entityType)!;
                    foreach (DataColumn col in dt.Columns)
                    {
                        var prop = entityType.GetProperty(col.ColumnName, BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);
                        if (prop != null && row[col] != DBNull.Value)
                        {
                            try
                            {
                                object? value = Convert.ChangeType(row[col], Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType);
                                prop.SetValue(entity, value);
                            }
                            catch
                            {
                                // Skip invalid conversions
                            }
                        }
                    }
                    entities.Add(entity);
                }

                // 🧩 Use Unit of Work’s generic AddRangeAsync
                await _unitOfWork.AddRangeAsync(entities);
                await _unitOfWork.SaveChangesAsync();

                return Json($"✅ Imported {entities.Count} records into {imp.ddlTable} successfully.");
            }
            catch (Exception ex)
            {
                return Json($"❌ Error: {ex.Message}");
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeleteRecords(string table, string field, string fieldVal)
        {
            if (string.IsNullOrWhiteSpace(table) || string.IsNullOrWhiteSpace(field) || string.IsNullOrWhiteSpace(fieldVal))
                return Json("Invalid parameters.");

            try
            {
                var ids = fieldVal.Split(',').Select(id => Convert.ToInt32(id)).ToList();

                // Find the entity type dynamically
                var assembly = Assembly.GetExecutingAssembly();
                var entityType = assembly.GetTypes()
                    .FirstOrDefault(t => t.Name.Equals(table, StringComparison.OrdinalIgnoreCase));

                if (entityType == null)
                    return Json($"❌ Error: Entity {table} not found.");

                // ✅ Use reflection to call DbContext.Set<TEntity>() dynamically
                var method = typeof(DbContext).GetMethod(nameof(DbContext.Set), Type.EmptyTypes)!;
                var genericMethod = method.MakeGenericMethod(entityType);
                var dbSet = genericMethod.Invoke(_unitOfWork.Context, null);

                // Convert dbSet to IQueryable so we can query it
                var queryable = dbSet as IQueryable<object>;
                if (queryable == null)
                    return Json($"❌ Error: Could not create DbSet for {table}.");

                // Build "FindAsync" method dynamically
                var findAsync = dbSet.GetType().GetMethod("FindAsync", new[] { typeof(object[]) });
                var removeMethod = dbSet.GetType().GetMethod("Remove");

                foreach (var id in ids)
                {
                    // Call dbSet.FindAsync(id)
                    var task = (Task)findAsync.Invoke(dbSet, new object[] { new object[] { id } })!;
                    await task.ConfigureAwait(false);
                    var entity = task.GetType().GetProperty("Result")?.GetValue(task);

                    if (entity != null)
                    {
                        // Call dbSet.Remove(entity)
                        removeMethod.Invoke(dbSet, new[] { entity });
                    }
                }

                await _unitOfWork.SaveChangesAsync();
                return Json($"✅ Deleted {ids.Count} record(s) from {table} successfully.");
            }
            catch (Exception ex)
            {
                return Json($"❌ Error: {ex.Message}");
            }
        }


        string GetUrlFileName(string url)
        {
            var parts = url.Split(new char[] { '/' }, StringSplitOptions.RemoveEmptyEntries);
            var last = parts[parts.Length - 1];
            return Path.GetFileNameWithoutExtension(last);
        }


        public async Task<IActionResult> DownloadFile(string folder,string FName)
        {
            string path = AppDomain.CurrentDomain.BaseDirectory + folder + "/";
            byte[] fileBytes = System.IO.File.ReadAllBytes(path + FName);
            //string fileName = "filename.extension";
            return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, FName);
        }


        //public bool DownloadContentFromFolder(string path)
        //{
        //    try
        //    {
        //        Response.Clear();
        //        var filename = Path.GetFileName(path);
        //        HttpContext.Response.Buffer = true;
        //        HttpContext.Response.Charset = "";
        //        HttpContext.Response.Cache.SetCacheability(HttpCacheability.NoCache);
        //        Response.ContentType = GetMimeType(filename);
        //        HttpContext.Response.AddHeader("Content-Disposition", "attachment;filename=\"" + filename + "\"");
        //        Response.WriteFile(Server.MapPath(path));
        //        Response.End();
        //        return true;
        //    }
        //    catch (Exception ex)
        //    {
        //      //  QHSEv1.Helper.ErrorLogger.LogEror(ex.StackTrace, ex.Source, ex.Message);
        //        return false;
        //    }
        //}
        private static string GetMimeType(string fileName)
        {
            string mimeType = "application/unknown";
            var extension = Path.GetExtension(fileName);
            if (extension != null)
            {
                var ext = extension.ToLower();
                var regKey = Microsoft.Win32.Registry.ClassesRoot.OpenSubKey(ext);
                if (regKey != null && regKey.GetValue("Content Type") != null)
                    mimeType = regKey.GetValue("Content Type").ToString();
            }
            return mimeType;
        }

        [HttpGet("GetSQLVal")]
        public async Task<IActionResult> GetSQLVal(string tbl, string fldName, string criteria)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(tbl))
                    return Json("❌ Invalid table name.");

                string sql;

                // 🧠 Build query dynamically
                if (string.IsNullOrEmpty(fldName) && !string.IsNullOrEmpty(criteria))
                    sql = criteria;
                else if (!string.IsNullOrEmpty(fldName) && !string.IsNullOrEmpty(criteria))
                    sql = $"SELECT {fldName} FROM {tbl} WHERE {criteria}";
                else if (!string.IsNullOrEmpty(fldName))
                    sql = $"SELECT {fldName} FROM {tbl}";
                else
                    return Json("❌ Invalid SQL parameters.");

                var connection = _unitOfWork.Context.Database.GetDbConnection();

                if (connection.State != ConnectionState.Open)
                    await connection.OpenAsync();

                var dataTable = new DataTable();

                // 🧱 Use NpgsqlDataAdapter to fill DataTable (for PostgreSQL)
                await using (var command = connection.CreateCommand())
                {
                    command.CommandText = sql;
                    var adapter = new NpgsqlDataAdapter(command as NpgsqlCommand);
                    adapter.Fill(dataTable);
                }

                // 🧩 Convert DataTable to a list of dictionaries
                var result = new List<Dictionary<string, object>>();
                foreach (DataRow row in dataTable.Rows)
                {
                    var dict = new Dictionary<string, object>();
                    foreach (DataColumn col in dataTable.Columns)
                        dict[col.ColumnName] = row[col];
                    result.Add(dict);
                }

                return Json(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error executing SQL in GetSQLVal");
                return Json($"Error: {ex.Message}");
            }
        }

        [HttpPost("AddGlobal")]
        public async Task<IActionResult> AddGlobal([FromBody] Global tblglobal)
        {
            try
            {
                await _unitOfWork.Globals.AddAsync(tblglobal);
               // await _unitOfWork.CompleteAsync();

                return Json("Added New Parameter Successfully");
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Error adding Global record");
                return Json("An Error occurred: " + e.Message);
            }
        }

        [HttpGet("GetGlobal")]
        public async Task<IActionResult> GetGlobal()
        {
            var globals = await _unitOfWork.Globals.GetAllAsync();
            return Json(globals.OrderBy(c => c.GlobalName));
        }

        [HttpGet("GetGlobalById/{id}")]
        public async Task<IActionResult> GetGlobalById(int id)
        {
            var global = await _unitOfWork.Globals.GetByIdAsync(id);
            return Json(global);
        }

        [HttpGet("GetGlobalVariables")]
        public async Task<IActionResult> GetGlobalVariables()
        {
            var data = await _unitOfWork.ChdGlobals.GetAllAsync();

            var result = from p in data
                         join c in await _unitOfWork.Globals.GetAllAsync() on p.GlobalId equals c.Id
                         select new GlobalDTO
                         {
                             GlobalName = c.GlobalName,
                             GlobalId = p.Id,
                             Label = p.Label,
                             Value = p.Value
                         };

            return Json(result.ToList());
        }

        [HttpGet("GetGlobalVariablesById/{criteria}")]
        public async Task<IActionResult> GetGlobalVariablesById(int criteria)
        {
            var data = await _unitOfWork.ChdGlobals.GetByIdAsync(criteria);
            return Json(data);
        }

        [HttpGet("GetParameter/{criteria}")]
        public async Task<IActionResult> GetParameter(string criteria)
        {
            var data = await _unitOfWork.ChdGlobals.FindAsync(p => p.Id == Int32.Parse(criteria));
            return Json(data);
        }

        [HttpPost("EditGlobal")]
        public async Task<IActionResult> EditGlobal([FromBody] Global tblglobal)
        {
            try
            {
                var existing = await _unitOfWork.Globals.GetByIdAsync(tblglobal.Id);
                if (existing == null)
                    return Json("Record not found.");

                existing.GlobalName = tblglobal.GlobalName;
                _unitOfWork.Globals.Update(existing);
              //  await _unitOfWork.CompleteAsync();

                return Json("Edited Global Parameter Successfully");
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Error editing Global");
                return Json("Error Occurred");
            }
        }

        [HttpPost("EditGlobalVariable")]
        public async Task<IActionResult> EditGlobalVariable([FromBody] ChdGlobal tblchdGlobal)
        {
            try
            {
                var existing = await _unitOfWork.ChdGlobals.GetByIdAsync(tblchdGlobal.Id);
                if (existing == null)
                    return Json("Record not found.");

                existing.Label = tblchdGlobal.Label;
                existing.Value = tblchdGlobal.Value;
                _unitOfWork.ChdGlobals.Update(existing);
              //  await _unitOfWork.CompleteAsync();

                return Json("Edited Global Variable Successfully");
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Error editing Global Variable");
                return Json("Error Occurred");
            }
        }

        [HttpPost("AddGlobalVariable")]
        public async Task<IActionResult> AddGlobalVariables([FromBody] ChdGlobal tblchdGlobal)
        {
            try
            {
                await _unitOfWork.ChdGlobals.AddAsync(tblchdGlobal);
              //  await _unitOfWork.CompleteAsync();

                return Json("Added New Parameter Successfully");
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Error adding Global Variable");
                return Json("An Error occurred: " + e.Message);
            }
        }

        #endregion

    }
}