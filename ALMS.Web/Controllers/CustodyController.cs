
using ALMS.Core;
using ALMS.Core.Interfaces;
using ALMS.Core.Interfaces.IUnitOfWork;
using ALMS.Core.Models;
using ALMS.Infrastructure.Repository;
using ALMS.Web.DTO;
using ALMS.Infrastructure.Helper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web;


namespace ALMS.Web.Controllers
{
    [Authorize]
    public class CustodyController : Controller
    {
        private readonly IEmailSender _emailManager;
        private readonly ILogger<CustodyController> _logger;
        private readonly IUnitOfWork _unitOfWork;
        private readonly RoleManager<ApplicationRole> _roleManager;
      

       
        public CustodyController(

            IEmailSender emailManager,
            IUnitOfWork unitOfWork,
             RoleManager<ApplicationRole> roleManager,
             ILogger<CustodyController> logger)
        {

            _emailManager = emailManager;
            _unitOfWork = unitOfWork;
            _roleManager = roleManager;
           
            _logger = logger;
        }




        // You can safely access the username only inside actions
        private string? _username => UserHelper.GetUserId(); //User?.FindFirstValue(ClaimTypes.Name);



        [HttpPost]
        public async Task<IActionResult> AutoCompleteCustomer(string prefix)
        {
            var customers = await _unitOfWork.Users.FindAsync(c => c.FullName.StartsWith(prefix) && c.IsEmployee==false);
            var customersList = customers.Select(item => new
            {
                label = item.FullName,
                val = item.Id

            }).ToList();





            return Json(customersList);
        }

        [HttpPost]
        public async Task<IActionResult> AutoCompleteCustomerCompany(string prefix)
        {
            
            var customers = _unitOfWork.Users.FindAsync(c => c.CompanyName.StartsWith(prefix) && c.IsEmployee == false).Result;
            var customersList = customers.Select(item => new
            {
                label = item.CompanyName,
                val = item.CompanyName

            }).ToList();





            return Json(customersList);
        }

        
        public async Task<IActionResult> AutoCompleteStaff(string prefix)
        {
            if (string.IsNullOrWhiteSpace(prefix))
               // return Json("{employees:Ebi Abaje}");
            return Json(Enumerable.Empty<object>());

            try
            {
                var employees = await _unitOfWork.Users
                    .Query()  // ✅ Now available
                    .Where(u => u.IsEmployee && 
                                EF.Functions.ILike(u.Othernames, $"{prefix}%") ||
                                EF.Functions.ILike(u.Lastname, $"{prefix}%"))
                                // ✅ PostgreSQL-safe
                    .OrderBy(u => u.Lastname)
                    .Take(10)
                    .Select(u => new
                    {
                        label = u.Lastname +" "+ u.Othernames,
                        val = u.Id
                    })
                    .ToListAsync();

                return Json(employees);
               // return Json("{employees:Ebi Abaje}");
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error in AutoCompleteStaff for prefix {Prefix}", prefix);
                return Json(new { error = "An error occurred while searching staff." });
            }
        }

        // public string getRole(string Userid){

        //    var context = new AppContextDb();

        //    }

        //   var user = _unitOfWork.Users.FindOneAsync(c => c.Id.Equals(Userid, StringComparison.CurrentCultureIgnoreCase)).Result;




        //    var userStore = new UserStore<Infrastructure.Data.ApplicationUser>(context);
        //    var userManager = new UserManager<Infrastructure.Data.ApplicationUser>(userStore);
        //    var roleManager = new RoleManager<IdentityRole>(new RoleStore<IdentityRole>(context));
        //    userManager.UserValidator = new UserValidator<ApplicationUser>(userManager)
        //    {
        //        AllowOnlyAlphanumericUserNames = false
        //    };



        //    var rolesForUser = userManager.GetRoles(user.Id);

        //    return GetRoleDescription(rolesForUser);
        //}


        private string GetRoleDescription(IList<string> RoleName)
        {
            var RoleStr = string.Empty;

            if (RoleName != null)
            {
                foreach (var item in RoleName)
                {
                    if (RoleName.Count > 1)
                    {

                        RoleStr = _unitOfWork.Roles.FindOneAsync(p => p.Name == item).Result.ToDescriptionString() +" ";
                          




                    }

                    else
                    {

                        RoleStr = _unitOfWork.Roles.FindOneAsync(p => p.Name == item).Result.ToDescriptionString();

                    }


                }
               
            }
            return RoleStr.Replace(" ",",");
        }


        [HttpPost]
        public async Task<IActionResult> AutoCompleteVendor(string prefix)
        {

            var Emp = _unitOfWork.Suppliers.FindAsync(c => c.SupplierName.StartsWith(prefix)).Result.ToList();


            //foreach (ApplicationUser user in userManager.Users)
            //{
            //    var list = await userManager.IsInRoleAsync(user.UserName, EmpRole.Name) ? Emp : Emp;
            //    list.Add(user);
            //}

            var customersList = Emp.Select(item => new
            {
                label = item.SupplierName,
                val = item.SupplierId


            }).ToList();

            //EmployeeRoleRepository.findBy(e=>e.Name == "Guest" )
            //.Where(c => c.FullName.StartsWith(prefix))

            return Json(customersList);
        }



        public async Task<IActionResult> GetSParameterList()
        {
            var Param = _unitOfWork.CoCParameters.GetAllAsync();
            var ParamList = Param.Result.Select(item => new
            {
                label = item.FieldName,
                val = item.FieldValue

            }).ToList();




           
            return Json(ParamList);
        }

        public async Task<IActionResult> GetSParameterByIdList()
        {
            

            var Param = _unitOfWork.CoCParameterConstants.GetAllAsync().Result;

            var ParamList = Param.Select(item => new
            {
                label = item.ParamName,
                val = item.CoCParamId

            }).ToList();





            return Json(ParamList);
        }

        public async Task<IActionResult> GetSampleTypeList()
        {
           

                    
            var result = PageHelper.EnumToList(typeof(SampleType)); 
          

            return Json(result.ToList());
        }


        public async Task<IActionResult> GetPreservationMethodList()
        {

            var result = PageHelper.EnumToList(typeof(PreservationMethod)); 


            return Json(result.ToList());


        }
       
        public async Task<IActionResult> ViewCustody()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            List<CoC> coCList = new();

            // Step 1: Fetch data based on role
            if (User.IsInRole("LabWorker"))
            {
                var jobs = await _unitOfWork.Jobs.GetAllAsync(
                    filter: n => n.AssignedTo == userId,
                    orderBy: q => q.OrderByDescending(j => j.JobId));

                foreach (var job in jobs)
                {
                    var coc = await _unitOfWork.CoCs.GetAsync(n => n.ProjectId == job.ProjectId);
                    if (coc != null)
                        coCList.Add(coc);
                }
            }
            else
            {
                coCList = (await _unitOfWork.CoCs.GetAllAsync(
                    orderBy: q => q.OrderByDescending(j => j.CoCId)))
                    .ToList();
            }

            if (coCList == null || !coCList.Any())
                return View(new List<CustodyDTO>());

            var model = new List<CustodyDTO>();

            // Step 2: Sequential async loop (safe for EF)
            foreach (var item in coCList)
            {
                var createdByName = await PageHelper.GetEmployeeNameAsync(item.CreatedBy);
                var updatedByName = await PageHelper.GetEmployeeNameAsync(item.UpdatedBy);

                // Fetch related data one at a time — safe
                var projectManager = string.IsNullOrEmpty(item.ProjectManager)
                    ? string.Empty
                    : await GetUserFullNameAsync(item.ProjectManager);

                var clientName = string.IsNullOrEmpty(item.ClientId)
                    ? string.Empty
                    : await GetUserFullNameAsync(item.ClientId);

                var sampleReceivedBy = string.IsNullOrEmpty(item.SampleRecievedBy)
                    ? string.Empty
                    : await GetUserFullNameAsync(item.SampleRecievedBy);

                var samples = await _unitOfWork.CoCSamples.GetAllAsync(p => p.RefID == item.RefID);
                var parameters = await _unitOfWork.CoCParameters.GetAllAsync(p => p.RefID == item.RefID);

                model.Add(new CustodyDTO
                {
                    CoCId = item.CoCId,
                    ProjectDate = item.ProjectDate,
                    ProjectTitle = item.ProjectTitle ?? "No Project Title",
                    RefID = item.RefID ?? string.Empty,
                    ProjectId = item.ProjectId ?? string.Empty,
                    ProjectManager = projectManager,
                    ClientName = clientName,
                    SampleRecievedBy = sampleReceivedBy,
                    Comment = item.Comment ?? string.Empty,
                    UpdatedBy = updatedByName ?? string.Empty,
                    UpdatedOn = item.UpdatedOn,
                    CreatedBy = createdByName ?? string.Empty,
                    CreatedOn = item.CreatedOn,
                    cocSample = samples.ToList(),
                    cocParameter = parameters.ToList()
                });
            }

            // Step 3: Sort or format if needed before returning
            var sortedModel = model.OrderByDescending(x => x.ProjectDate).ToList();

            return View(sortedModel);
        }


        private async Task<string> GetUserFullNameAsync(string userId)
        {
            var user = await _unitOfWork.Users.GetAsync(c => c.Id == userId);
            return user?.FullName ?? string.Empty;
        }

        public async Task<IActionResult> AddCustody()
        {

            var projectid = PageHelper.GetAutoNumber("COC", " CoCs ");
            var labNo = PageHelper.GetAutoNumber("LBN", " CoCs ");
            string[] labId = projectid.Split('-');
            string[] LabNo = labNo.Split('-');

            ViewBag.ProjectId = projectid;
            ViewBag.labId = labId[1] + "-" + labId[2];
            ViewBag.labNo = LabNo[0] + "-" + labId[1] + "-" + labId[2];
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddCustody(FormCollection form)
        {
            try
            {
                string? paramStr;

                var refId = form["RefID"];
                var projectId = form["ProjectId"];

                // Check if custody already exists
                var existingCustody = await _unitOfWork.CoCs.FindOneAsync(c => c.ProjectId == refId);
                if (existingCustody != null)
                {
                    return Json("Custody record already exists for this Job ID.");
                }

                // Create new custody record
                var newCoC = new CoC
                {
                    ProjectDate = DateTime.Parse(form["ProjectDate"], CultureInfo.InvariantCulture),
                    ProjectTitle = form["ProjectTitle"],
                    RefID = refId,
                    ProjectId = projectId,
                    ProjectManager = form["ProjectManager"],
                    ClientId = form["ClientName"],
                    Sampler = form["Sampler"],
                    SampleRecievedBy = form["SampleRecievedBy"],
                    Comment = form["Comment"],
                    CreatedOn = DateTime.UtcNow,
                    CreatedBy = _username
                };

                await _unitOfWork.CoCs.AddAsync(newCoC);

                //get Inserted  CocId

                var insertedCoCId = newCoC.CoCId;

                //create a job record

                // 3️⃣ Create related Job record
                var job = new Job
                {
                    ProjectId = projectId,
                    CoCId = insertedCoCId,
                    JobStatus = JobStatus.NotStarted,
                    ApprovalStatus = ApproveStatus.Pending,
                    CreatedOn = DateTime.UtcNow,
                    CreatedBy = UserHelper.GetUserId()
                };

                await _unitOfWork.Jobs.AddAsync(job);
                await _unitOfWork.SaveChangesAsync();

                var insertedJobId = job.JobId;

                // Save to the samples table
                if (!int.TryParse(form["hdCount"], out int sampleCount) || sampleCount <= 0)
                {
                    return Json("Invalid sample count provided.");
                }

                for (int i = 1; i <= sampleCount; i++)
                {
                    var sample = new CoCSample
                    {
                        RefID = refId,
                        ClientSampleID = form[$"ClientSample{i}"],
                        LabSampleID = form[$"LabSample{i}"],
                        SampleDate = DateTime.Parse(form[$"SampleDate{i}"], CultureInfo.InvariantCulture),
                        SampleType = form[$"SampleType{i}"],
                        SampleDepth = form[$"SampleDepth{i}"],
                        SampleCondition = form[$"SampleCondition{i}"],
                        PreservationMethod = form[$"PreservationMethod{i}"],
                        Comment = form[$"CommentX{i}"],
                        CreatedOn = DateTime.UtcNow,
                        CreatedBy = _username
                    };

                    await _unitOfWork.CoCSamples.AddAsync(sample);

                    // Handle parameters for each sample
                    paramStr = form[$"Param{i}"];
                    if (!string.IsNullOrWhiteSpace(paramStr))
                    {
                        var parameters = paramStr.Split(',', StringSplitOptions.RemoveEmptyEntries);

                        foreach (var param in parameters)
                        {
                            var parameter = new CoCParameter
                            {
                                RefID = sample.LabSampleID,
                                FieldName = param.Trim(),
                                JobId = insertedJobId,
                                ReceiptDate = sample.SampleDate,
                                CreatedOn = DateTime.UtcNow,
                                CreatedBy = _username
                            };

                            await _unitOfWork.CoCParameters.AddAsync(parameter);
                        }
                    }
                }

               

                return Json(new { success = true, message = "Custody entry added successfully." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while adding custody entry.");
                return Json(new { success = false, message = $"An error occurred: {ex.Message}" });
            }


        }
        //Edit Function

        public async Task<IActionResult> CustodySamples(string id)
        {


            try
            {
                if (string.IsNullOrWhiteSpace(id))
                    return BadRequest("Invalid reference ID.");

                // Step 1: Fetch parameter constants first
                var paramList = await _unitOfWork.CoCParameterConstants.GetAllAsync();
                ViewBag.ParamList = paramList ?? new List<CoCParameterConstant>();

                // Step 2: Load enums into ViewBag
                ViewBag.SampleTypeList = PageHelper.EnumToList(typeof(SampleType));
                ViewBag.PreservationMethodList = PageHelper.EnumToList(typeof(PreservationMethod));

                // Step 3: Get CoC model (one DB call)
                var coCModel = await _unitOfWork.CoCs.FindOneAsync(p => p.RefID == id);
                if (coCModel == null)
                    return NotFound($"No custody record found for RefID: {id}");

                ViewBag.JobId = coCModel.RefID;

                // Step 4: Parse LabId
                var refParts = coCModel.RefID?.Split('-', StringSplitOptions.RemoveEmptyEntries);
                ViewBag.LabId = (refParts != null && refParts.Length >= 3)
                    ? $"{refParts[1]}-{refParts[2]}"
                    : "N/A";

                // Step 5: Fetch user names sequentially (avoid parallel EF calls)
                var projectManager = string.IsNullOrEmpty(coCModel.ProjectManager)
                    ? string.Empty
                    : await GetUserFullNameAsync(coCModel.ProjectManager);

                var clientName = string.IsNullOrEmpty(coCModel.ClientId)
                    ? string.Empty
                    : await GetUserFullNameAsync(coCModel.ClientId);

                var sampleReceiver = string.IsNullOrEmpty(coCModel.SampleRecievedBy)
                    ? string.Empty
                    : await GetUserFullNameAsync(coCModel.SampleRecievedBy);

                // Step 6: Fetch related samples and parameters (sequentially)
                var coCSamples = await _unitOfWork.CoCSamples.FindAsync(p => p.RefID == coCModel.RefID);

                // Make sure JobId can be parsed before querying
                List<CoCParameter> coCParameters = new();
                //if ((coCModel.ProjectId, out var jobId))
                //{
                    coCParameters = (await _unitOfWork.CoCParameters.FindAsync(p => p.Job.ProjectId == coCModel.ProjectId)).ToList();
               // }

                // Step 7: Build and return model
                var model = new CustodyDTO
                {
                    ProjectDate = coCModel.ProjectDate,
                    ProjectTitle = coCModel.ProjectTitle ?? "No Project Title",
                    RefID = coCModel.RefID ?? string.Empty,
                    ProjectId = coCModel.ProjectId ?? string.Empty,
                    ProjectManager = projectManager,
                    ClientName = clientName,
                    SampleRecievedBy = sampleReceiver,
                    Sampler = coCModel.Sampler,
                    Comment = coCModel.Comment ?? string.Empty,
                    cocSample = coCSamples?.ToList() ?? new List<CoCSample>(),
                    cocParameter = coCParameters
                };

                return View(model);
            }
            catch (Exception e)
            {
                // Log the full exception in real usage (e.g. with ILogger)
                return View("Error", $"An error occurred: {e.Message}");
            }

        }

        public async Task<IActionResult> CustodySample(string id)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(id))
                    return BadRequest("Invalid reference ID.");

                // Step 1: Fetch parameter constants first
                var paramList = await _unitOfWork.CoCParameterConstants.GetAllAsync();
                ViewBag.ParamList = paramList ?? new List<CoCParameterConstant>();

                // Step 2: Load enums into ViewBag
                ViewBag.SampleTypeList = PageHelper.EnumToList(typeof(SampleType));
                ViewBag.PreservationMethodList = PageHelper.EnumToList(typeof(PreservationMethod));

                // Step 3: Get CoC model (one DB call)
                var coCModel = await _unitOfWork.CoCs.FindOneAsync(p => p.RefID == id);
                if (coCModel == null)
                    return NotFound($"No custody record found for RefID: {id}");

                ViewBag.JobId = coCModel.RefID;

                // Step 4: Parse LabId
                var refParts = coCModel.RefID?.Split('-', StringSplitOptions.RemoveEmptyEntries);
                ViewBag.LabId = (refParts != null && refParts.Length >= 3)
                    ? $"{refParts[1]}-{refParts[2]}"
                    : "N/A";

                // Step 5: Fetch user names sequentially (avoid parallel EF calls)
                var projectManager = string.IsNullOrEmpty(coCModel.ProjectManager)
                    ? string.Empty
                    : await GetUserFullNameAsync(coCModel.ProjectManager);

                var clientName = string.IsNullOrEmpty(coCModel.ClientId)
                    ? string.Empty
                    : await GetUserFullNameAsync(coCModel.ClientId);

                var sampleReceiver = string.IsNullOrEmpty(coCModel.SampleRecievedBy)
                    ? string.Empty
                    : await GetUserFullNameAsync(coCModel.SampleRecievedBy);

                // Step 6: Fetch related samples and parameters (sequentially)
                var coCSamples = await _unitOfWork.CoCSamples.FindAsync(p => p.RefID == coCModel.RefID);

                // Make sure JobId can be parsed before querying
                List<CoCParameter> coCParameters = new();
               // if (int.TryParse(coCModel.ProjectId, out var jobId))
               // {
                    coCParameters = (await _unitOfWork.CoCParameters.FindAsync(p => p.Job.ProjectId == coCModel.ProjectId)).ToList();
               // }

                // Step 7: Build and return model
                var model = new CustodyDTO
                {
                    ProjectDate = coCModel.ProjectDate,
                    ProjectTitle = coCModel.ProjectTitle ?? "No Project Title",
                    RefID = coCModel.RefID ?? string.Empty,
                    ProjectId = coCModel.ProjectId ?? string.Empty,
                    ProjectManager = projectManager,
                    ClientName = clientName,
                    SampleRecievedBy = sampleReceiver,
                    Sampler = coCModel.Sampler,
                    Comment = coCModel.Comment ?? string.Empty,
                    cocSample = coCSamples?.ToList() ?? new List<CoCSample>(),
                    cocParameter = coCParameters
                };

                return View(model);
            }
            catch (Exception e)
            {
                // Log the full exception in real usage (e.g. with ILogger)
                return View("Error", $"An error occurred: {e.Message}");
            }
        }



        public async Task<IActionResult> EditCustody(string id)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(id))
                    return BadRequest("Invalid reference ID.");

                // Step 1: Fetch parameter constants first (single context operation)
                var paramList = await _unitOfWork.CoCParameterConstants.GetAllAsync();
                ViewBag.ParamList = paramList ?? new List<CoCParameterConstant>();

                // Step 2: Load enums into ViewBag
                ViewBag.SampleTypeList = PageHelper.EnumToList(typeof(SampleType));
                ViewBag.PreservationMethodList = PageHelper.EnumToList(typeof(PreservationMethod));

                // Step 3: Get CoC record (single context operation)
                if (!int.TryParse(id, out var cocId))
                    return BadRequest("Invalid CoC ID format.");

                var coCModel = await _unitOfWork.CoCs.FindOneAsync(p => p.CoCId == cocId);
                if (coCModel == null)
                    return NotFound($"No custody record found for CoC ID: {id}");

                ViewBag.ProjectId = coCModel.RefID;

                // Step 4: Parse LabId safely
                var refParts = coCModel.RefID?.Split('-', StringSplitOptions.RemoveEmptyEntries);
                ViewBag.LabId = (refParts != null && refParts.Length >= 3)
                    ? $"{refParts[1]}-{refParts[2]}"
                    : "N/A";

                // Step 5: Retrieve related users sequentially (using scoped DbContext helper)
                var projectManager = string.IsNullOrEmpty(coCModel.ProjectManager)
                    ? string.Empty
                    : await GetUserFullNameAsync(coCModel.ProjectManager);

                var clientName = string.IsNullOrEmpty(coCModel.ClientId)
                    ? string.Empty
                    : await GetUserFullNameAsync(coCModel.ClientId);

                var sampleReceiver = string.IsNullOrEmpty(coCModel.SampleRecievedBy)
                    ? string.Empty
                    : await GetUserFullNameAsync(coCModel.SampleRecievedBy);

                // Step 6: Fetch CoC samples and parameters sequentially
                var coCSamples = await _unitOfWork.CoCSamples.FindAsync(p => p.RefID == coCModel.RefID);

                List<CoCParameter> coCParameters = new();
               /// if (int.TryParse(coCModel.ProjectId, out var jobId))
               // {
                    coCParameters = (await _unitOfWork.CoCParameters.FindAsync(p => p.RefID == coCModel.ProjectId)).ToList();
               // }

                // Step 7: Build the model safely
                var model = new CustodyDTO
                {
                    ProjectDate = coCModel.ProjectDate,
                    ProjectTitle = coCModel.ProjectTitle ?? "No Project Title",
                    RefID = coCModel.RefID ?? string.Empty,
                    ProjectId = coCModel.ProjectId ?? string.Empty,
                    ProjectManager = projectManager,
                    ClientName = clientName,
                    SampleRecievedBy = sampleReceiver,
                    Sampler = coCModel.Sampler,
                    Comment = coCModel.Comment ?? string.Empty,
                    cocSample = coCSamples?.ToList() ?? new List<CoCSample>(),
                    cocParameter = coCParameters
                };

                return View(model);
            }
            catch (Exception e)
            {
                // In production, log this using ILogger
                return View("Error", $"An error occurred: {e.Message}");
            }
        }




        [HttpPost]
        public async Task<IActionResult> EditCustody(FormCollection form)
        {
            try
            {



                // Validate and fetch existing CoC record
                if (!int.TryParse(form["CoCId"], out int coCId))
                    return BadRequest("Invalid CoC ID");

                var coc = await _unitOfWork.CoCs.FindOneAsync(p => p.CoCId == coCId);
                if (coc == null)
                    return NotFound($"CoC record not found for ID {coCId}");

                // Update base CoC details
                coc.ProjectDate = DateTime.Parse(form["ProjectDate"], CultureInfo.InvariantCulture);
                coc.ProjectTitle = form["ProjectTitle"];
                coc.RefID = form["RefID"];
                coc.ProjectId = form["ProjectId"];
                coc.ProjectManager = form["ProjectManager"];
                coc.ClientId = form["ClientName"];
                coc.Sampler = form["Sampler"];
                coc.SampleRecievedBy = form["SampleRecievedBy"];
                coc.Comment = form["Comment"];
                coc.UpdatedOn = DateTime.UtcNow;
                coc.UpdatedBy = _username;

                 _unitOfWork.CoCs.Update(coc);
                //get Job id
                var job = await _unitOfWork.Jobs.FindOneAsync(p => p.CoCId == coCId);

                // Process CoC samples
                if (!int.TryParse(form["hdCount"], out int hdCount))
                    hdCount = 0;

                for (int i = 1; i <= hdCount; i++)
                {
                    // Check if sample exists
                    CoCSample? cocSample = null;
                    if (int.TryParse(form[$"CoCSampleId{i}"], out int sampleId))
                    {
                        cocSample = await _unitOfWork.CoCSamples.FindOneAsync(p => p.CoCSampleId == sampleId);
                    }

                    cocSample ??= new CoCSample
                    {
                        CreatedBy = _username,
                        CreatedOn = DateTime.UtcNow
                    };

                    cocSample.RefID = form["RefID"];
                    cocSample.ClientSampleID = form[$"ClientSample{i}"];
                    cocSample.LabSampleID = form[$"LabSample{i}"];
                    cocSample.SampleDate = DateTime.Parse(form[$"SampleDate{i}"], CultureInfo.InvariantCulture);
                    cocSample.SampleType = form[$"SampleType{i}"];
                    cocSample.SampleDepth = form[$"SampleDepth{i}"];
                    cocSample.SampleCondition = form[$"SampleCondition{i}"];
                    cocSample.PreservationMethod = form[$"PreservationMethod{i}"];
                    cocSample.Comment = form[$"CommentX{i}"];
                    cocSample.UpdatedBy = _username;
                    cocSample.UpdatedOn = DateTime.UtcNow;

                    if (sampleId > 0)
                        await _unitOfWork.CoCSamples.UpdateAsync(cocSample);
                    else
                        await _unitOfWork.CoCSamples.AddAsync(cocSample);

                    // Process CoC parameters
                    string paramString = form[$"Param{i}"];
                    if (!string.IsNullOrWhiteSpace(paramString))
                    {
                        string[] paramArray = paramString.Split(',', StringSplitOptions.RemoveEmptyEntries);
                        var existingParams = await _unitOfWork.CoCParameters.FindAsync(p => p.RefID == cocSample.LabSampleID);

                        if (existingParams.Any())
                        {
                            // Update existing parameters
                            int j = 0;
                            foreach (var cocParam in existingParams)
                            {
                                if (j >= paramArray.Length) break;

                                cocParam.FieldName = paramArray[j];
                                cocParam.JobId = job.JobId;
                                cocParam.ReceiptDate = DateTime.Parse(form[$"SampleDate{i}"], CultureInfo.InvariantCulture);
                                cocParam.UpdatedBy = _username;
                                cocParam.UpdatedOn = DateTime.UtcNow;

                                await _unitOfWork.CoCParameters.UpdateAsync(cocParam);
                                j++;
                            }
                        }
                        else
                        {
                            // Add new parameters
                            foreach (var param in paramArray)
                            {
                                var newParam = new CoCParameter
                                {
                                    RefID = cocSample.LabSampleID,
                                    FieldName = param,
                                    JobId = job.JobId,
                                    ReceiptDate = DateTime.Parse(form[$"SampleDate{i}"], CultureInfo.InvariantCulture),
                                    CreatedBy = _username,
                                    CreatedOn = DateTime.UtcNow
                                };
                                await _unitOfWork.CoCParameters.AddAsync(newParam);
                            }
                        }
                    }
                }

               // await _unitOfWork.SaveAsync();
                return Json(new { success = true, message = "Record updated successfully." });


            }
            catch (Exception e)
            {

                return Json("An Error occurred: "+ e.Message);
            }

        }
        

        //Geta all records function
        public async Task<IActionResult> GetCustody()
        {

            IEnumerable<CoC> data;

            if (UserHelper.IsAdminUser())
            {
                data = await _unitOfWork.CoCs.GetAllAsync(
                    orderBy: q => q.OrderByDescending(j => j.Id)
                );
            }
            else
            {
                data = await _unitOfWork.CoCs.GetAllAsync(
                     p => p.SampleRecievedBy == _username,
                    orderBy: q => q.OrderByDescending(j => j.Id)
                );
            }

            if (data == null || !data.Any())
            {
                return Json("0");
            }

            return Json(data);
        }


        //Get records for reporting purposes 
        public async Task<IActionResult> GetCustodyByQueryReport(string fromDate, string toDate)
        {

            try
            {
                var data = await _unitOfWork.Assets.GetAllAsync();

                if (data == null || !data.Any())
                {
                    return Json(Enumerable.Empty<object>());
                }

                // Try to parse the date range safely
                bool hasFromDate = DateTime.TryParse(fromDate, out DateTime fromDateValue);
                bool hasToDate = DateTime.TryParse(toDate, out DateTime toDateValue);

                // Filter based on input
                if (hasFromDate && hasToDate)
                {
                    data = data
                        .Where(p => p.CreatedOn >= fromDateValue && p.CreatedOn <= toDateValue)
                        .OrderByDescending(p => p.CreatedOn);
                }
                else if (UserHelper.IsAdminUser())
                {
                    data = data
                        .Where(p => p.CreatedBy == _username)
                        .OrderByDescending(p => p.CreatedOn);
                }
                else
                {
                    data = data
                        .Where(p => p.CreatedOn <= DateTime.Now)
                        .OrderByDescending(p => p.CreatedOn);
                }

                return Json(data);

            }
            catch (Exception e)
            {

                return Json("An Error occurred: "+ e.Message);
            }

        }

    }
}