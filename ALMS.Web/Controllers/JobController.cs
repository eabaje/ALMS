using ALMS.Core;
using ALMS.Core.Interfaces;
using ALMS.Core.Interfaces.IUnitOfWork;
using ALMS.Core.Models;
using ALMS.Infrastructure.Helper;
using ALMS.Infrastructure.Repository;
using ALMS.Web.DTO;
using DinkToPdf;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Npgsql.Internal;
using Stripe;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Globalization;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web;
using System.Xml.Linq;


namespace ALMS.Web.Controllers
{
    [Authorize]
    public class JobController : Controller
    {



        private readonly IEmailSender _emailManager;
        private readonly IEmailTemplateService _emailTemplateService;
        private readonly IConverter _pdfConverter;
        private readonly ILogger<JobController> _logger;
        private readonly IUnitOfWork _unitOfWork;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly IWebHostEnvironment _env;

        public JobController(IEmailSender emailManager,
            IEmailTemplateService emailTemplateService,
              IConverter pdfConverter,
            IUnitOfWork unitOfWork,
             RoleManager<ApplicationRole> roleManager,
              IWebHostEnvironment env,
             ILogger<JobController> logger)
        {

            _emailManager = emailManager;
            _emailTemplateService = emailTemplateService;
            _pdfConverter = pdfConverter;
            _unitOfWork = unitOfWork;
            _roleManager = roleManager;
              _env = env;
            _logger = logger;
        }
        private string? _username => User?.FindFirstValue(ClaimTypes.Name);
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            try
            {
                // 🧩 Step 1: Fetch employee list safely
                var employees = await _unitOfWork.Users.FindAsync(p => p.IsEmployee == true);
                var employeeList = employees.Select(e => new SelectListItem
                {
                    Text = e.FullName,
                    Value = e.Id
                }).ToList();

                ViewBag.EmpList = employeeList;

                // 🧩 Step 2: Assign helper functions (these should NOT hit DbContext directly)
                // If PageHelper uses DbContext, refactor those methods to use IUnitOfWork or separate scoped context
                ViewBag.getEmpName = new Func<string, Task<string>>(PageHelper.GetEmployeeNameAsync);
                ViewBag.getProjectTitle = new Func<string, Task<string>>(PageHelper.GetProjectTitleAsync);
                ViewBag.getFileURL = new Func<string, string, Task<string?>>(PageHelper.GetFileUrlAsync);

                // 🧩 Step 3: Admin logic — fetch jobs

                var model = new List<Job>();
                if (UserHelper.IsAdminUser())
                {
                    var jobList = await _unitOfWork.Jobs.GetAllAsync(orderBy: q => q.OrderByDescending(j => j.JobId));

                    foreach (var j in jobList)
                    {

                        var createdByName = await PageHelper.GetEmployeeNameAsync(j.CreatedBy);
                        var updatedByName = await PageHelper.GetEmployeeNameAsync(j.UpdatedBy);

                        // No async operations inside Select()
                        model.Add(new Job
                        {
                            JobId = j.JobId,
                            ProjectId = j.ProjectId,
                            JobStatus = j.JobStatus,
                            ApprovalDate = j.ApprovalDate,
                            AssignedTo = j.AssignedTo,
                            Analysis = j.Analysis,
                            AnalysisMethod = j.AnalysisMethod,
                            PercentageComplete = j.PercentageComplete,
                            DaysLeft = j.DaysLeft,
                            FileName = j.FileName,
                            ApprovedBy = j.ApprovedBy,
                            Comment = j.Comment,
                            ApprovalStatus = j.ApprovalStatus,
                            CreatedOn = j.CreatedOn,
                            CreatedBy = createdByName,
                            UpdatedOn = j.UpdatedOn,
                            UpdatedBy = updatedByName
                        });
                    }
                    return View(model);
                }

                // 🧩 Step 4: Non-admin branch (sequential flow)
                var currentUserEmail = User.Identity?.Name;
                if (string.IsNullOrEmpty(currentUserEmail))
                {
                    ViewBag.Message = "User is not authenticated.";
                    return View();
                }

                var client = await _unitOfWork.Customers.FindOneAsync(c => c.Email == currentUserEmail);
                if (client == null)
                {
                    ViewBag.Message = "No records found for this client.";
                    return View();
                }

                // Get related project
                var project = await _unitOfWork.CoCs.FindOneAsync(c => c.ClientId == client.CustomerId.ToString());
                if (project == null)
                {
                    ViewBag.Message = "No related project found.";
                    return View();
                }

                // Get related jobs
                var jobs = await _unitOfWork.Jobs.GetAllAsync(
                    j => j.ProjectId == project.RefID,
                    orderBy: q => q.OrderByDescending(x => x.JobId));

                if (!jobs.Any())
                {
                    ViewBag.Message = "No records found.";
                    return View();
                }

                return View(jobs);
            }
            catch (Exception e)
            {
                ViewBag.Message = "An error occurred: " + e.Message;
                return View();
            }
        }



        public async Task<IActionResult> ListJob()
        {
            // Get current user ID and email
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userEmail = User.Identity?.Name;

            // Early exit for unauthenticated users
            if (string.IsNullOrEmpty(userEmail))
                return Unauthorized();

            // Handle Guest user role
            if (User.IsInRole("Customer"))
            {
                var client = await _unitOfWork.Users.FindOneAsync(n => n.Email == userEmail);
                if (client == null)
                {
                    ViewBag.ClientName = "No Listing for user";
                    return View();
                }

                var clientId = client.Id.ToString();
                var cocData = await _unitOfWork.CoCs.GetAllAsync(n => n.ClientId == clientId,
                    orderBy: q => q.OrderByDescending(p => p.CoCId));

                if (!cocData.Any())
                {
                    ViewBag.ClientName = "No records found for this user.";
                    return View();
                }

                // Build model list
                var model = new List<CustodyDTO>();
                foreach (var item in cocData)
                {
                    var projectManager = await _unitOfWork.Users.FindOneAsync(c => c.Id == item.ProjectManager);
                    var clientName = await _unitOfWork.Users.FindOneAsync(c => c.Id == item.ClientId);
                    var sampleReceiver = await _unitOfWork.Users.FindOneAsync(c => c.Id == item.SampleRecievedBy);
                    var job = await _unitOfWork.Jobs.FindOneAsync(p => p.ProjectId == item.RefID);
                    var samples = await _unitOfWork.CoCSamples.FindAsync(p => p.RefID == item.RefID);
                    var parameters = await _unitOfWork.CoCParameters.FindAsync(p => p.RefID == item.RefID);

                    var createdByName = await PageHelper.GetEmployeeNameAsync(item.CreatedBy);
                    var updatedByName = await PageHelper.GetEmployeeNameAsync(item.UpdatedBy);


                    model.Add(new CustodyDTO
                    {
                        CoCId = item.CoCId,
                        ProjectDate = item.ProjectDate,
                        ProjectTitle = item.ProjectTitle ?? "No Project Title",
                        RefID = item.RefID ?? "",
                        ProjectId = item.ProjectId ?? "",
                        ProjectManager = projectManager?.FullName ?? "",
                        ClientName = clientName?.ContactName ?? "",
                        Sampler = item.Sampler,
                        SampleRecievedBy = sampleReceiver?.FullName ?? "",
                        Comment = item.Comment ?? "",
                        UpdatedBy = updatedByName ?? "",
                        UpdatedOn = item.UpdatedOn,
                        CreatedBy = createdByName ?? "",
                        CreatedOn = item.CreatedOn,
                        Job = job,
                        cocSample = samples.ToList(),
                        cocParameter = parameters.ToList()
                    });
                }

                ViewBag.ClientName = client.ContactName;
                return View(model);
            }

            // Handle LabWorker role
            else if (User.IsInRole("LabTech"))
            {
                var jobs = await _unitOfWork.Jobs.GetAllAsync(n => n.AssignedTo == userId,
                    orderBy: q => q.OrderByDescending(p => p.JobId));

                if (!jobs.Any())
                {
                    ViewBag.ClientName = "No jobs assigned to this user.";
                    return View();
                }

                var model = new List<CustodyDTO>();
                foreach (var job in jobs)
                {
                    var project = await _unitOfWork.CoCs.FindOneAsync(c => c.RefID == job.ProjectId);
                    model.Add(new CustodyDTO
                    {
                        ProjectTitle = project?.ProjectTitle ?? "",
                        RefID = job.ProjectId ?? "",
                        ProjectId = job.ProjectId ?? "",
                        Job = job
                    });
                }

                var employee = await _unitOfWork.Users.FindOneAsync(c => c.Id == userId);
                ViewBag.ClientName = employee?.FullName ?? "Unknown Employee";

                return View(model);
            }

            // Default (unauthorized or unknown role)
            return View();
        }



        #region Job Approval



        public async Task<IActionResult> ViewJobStatus(string prj)
        {
            
            try
            {
               

                IEnumerable<Approval> approvals;

                approvals = await _unitOfWork.Approvals.GetAllAsync(
                       q => q.ProjectId == prj);
                     
                   

               // ViewBag.getProjectTitle = await PageHelper.GetProjectTitleAsync(prj);
                ViewBag.getEmpJobAssigned = await PageHelper.GetJobAssigneeAsync(prj, true);

                ViewBag.getEmpName = new Func<string, Task<string>>(PageHelper.GetEmployeeNameAsync);
                ViewBag.getProjectTitle = new Func<string, Task<string>>(PageHelper.GetProjectTitleAsync);
                //ViewBag.getFileURL = new Func<string, string, Task<string?>>(PageHelper.GetFileUrlAsync);

                if (UserHelper.IsAdminUser())
                {
                approvals = approvals.OrderByDescending(p => p.ApprovalId);
                    

                
                }
                else
                {
                   

                    var client = (await _unitOfWork.Users.FindAsync(n => n.UserName == _username)).SingleOrDefault();
                    if (client == null)
                        return View(); // No matching client found

                    var clientId = client.Id.ToString();
                    approvals = approvals.Where(m => m.CoC.ClientId == clientId).OrderByDescending(p => p.ApprovalId);
                   
                }

                return View(approvals);

            }


            catch (Exception e)
            {
                ViewBag.Message = "An Error occurred: " + e.Message;


                return View();

            }



        }



        public async Task<IActionResult> AddJobApproval(string prj)
        {
            try
            {
                ViewBag.getProjectTitle = await PageHelper.GetProjectTitleAsync( prj);
                ViewBag.JobID = prj;

                var users = await _unitOfWork.Users.GetAllAsync();
                ViewBag.UserList = PageHelper.ToSelectList(users, "Id", "FullName");

                // Case: No project ID provided
                if (string.IsNullOrEmpty(prj))
                {
                   // ViewBag.JobID = "No Job Reference. Add manually.";
                    return View();
                }

                // Try to find project approval record asynchronously
                var project = (await _unitOfWork.Approvals.FindAsync(n => n.ProjectId == prj))
                                .FirstOrDefault();

                // Case: No approval record found
                if (project == null)
                {
                   // ViewBag.JobID = "No Job Reference. Add manually.";
                    return View();
                }

                // Case: Found approval — redirect to Job Approval List
               // return Redirect($"/Job/ListJobApproval/?prj={prj}");
                return View(project);
                

            }


            catch (Exception e)
            {
                if (e.GetType() == typeof(NullReferenceException))
                {

                    ViewBag.JobID = prj;
                    return View();
                }
                else {
                    ViewBag.Message = "An Error occurred: " + e.Message;
                    return View();
                }
            }


        }
        public async Task<IActionResult> ListJobApproval(string prj)
        {
            try
            {

                if (string.IsNullOrEmpty(prj))
                    return BadRequest("Project ID is required.");

                // Fetch approvals and jobs concurrently for performance
                var approvalsTask = _unitOfWork.Approvals.FindAsync(n => n.ProjectId == prj);
                var jobsTask = _unitOfWork.Jobs.FindAsync(n => n.ProjectId == prj);

                await Task.WhenAll(approvalsTask, jobsTask);

                var approvals = approvalsTask.Result?.OrderByDescending(p => p.ApprovalId).ToList() ?? new List<Approval>();
                var jobs = jobsTask.Result?.OrderByDescending(p => p.JobId).ToList() ?? new List<Job>();

                // Prepare model
                var model = new ApprovalDTO
                {
                    approvals = approvals.FirstOrDefault(), // Most recent approval
                    Approvals = approvals,
                    Jobs = jobs
                };

                // Setup view helpers
                ViewBag.getProjectTitle = await PageHelper.GetProjectTitleAsync( prj);
                ViewBag.getEmpName = await PageHelper.GetJobAssigneeAsync( prj, true);

                return View(model);
            }
            catch (Exception e)
            {

                return View("An Error occurred: " + e.Message);
            }
        }

        public async Task<IActionResult> ViewJobApproval(string prj)
        {
            try
            {

                IEnumerable<Job> data = string.IsNullOrEmpty(prj)
                ? await _unitOfWork.Jobs.GetAllAsync(orderBy: q => q.OrderByDescending(p => p.JobId))
                    : await _unitOfWork.Jobs.GetAllAsync(q => q.ProjectId == prj, orderBy: q => q.OrderByDescending(p => p.JobId));

                // Set helper functions for the view
                ViewBag.getProjectTitle = await PageHelper.GetProjectTitleAsync( prj);
                ViewBag.getEmpName = await PageHelper.GetJobAssigneeAsync(prj, true);

                // Return the view with job data
                return View(data);
            }
            catch (Exception e)
            {

                return View("An Error occurred: " + e.Message);
            }
        }


        public async Task<IActionResult> EditJob(string id)
        {
            try
            {
                if (string.IsNullOrEmpty(id)) return Redirect("/Job/Index");
                var queryid = Convert.ToInt32(id);


                var data = await _unitOfWork.Jobs.FindOneAsync(p => p.JobId == queryid);

                ViewBag.getProjectTitle = await PageHelper.GetProjectTitleAsync(data.ProjectId);
                ViewBag.getEmpName = new Func<string, Task<string>>(PageHelper.GetEmployeeNameAsync);
                return View(data);

            }
            catch (Exception e)
            {

                return View("An Error occurred: " + e.Message);
            }


        }

        [HttpPost]
        public async Task<IActionResult> EditJob(Job JobObj)
        {
            try
            {

                JobObj.UpdatedOn = DateTime.Now;
                JobObj.UpdatedBy = _username;
                await _unitOfWork.Jobs.UpdateAsync(JobObj);

                return Json("Modified Record Successfully");


            }
            catch (Exception e)
            {

                return Json("An Error occurred: " + e.Message);
            }

        }

        [HttpPost]
        public async Task<IActionResult> AssignJob(string StaffType, string hdJobId, string hdPrj, string AssignedTo)
        {
            try
            {


                if (!int.TryParse(hdJobId, out int jobId))
                    return BadRequest("Invalid Job ID.");

                var job = await _unitOfWork.Jobs.GetByIdAsync(jobId);
                if (job == null)
                    return NotFound("Job not found.");

                // Update Job based on StaffType
                if (StaffType?.ToLower() == "assign")
                {
                    job.AssignedTo = AssignedTo;
                }
                else
                {
                    job.ApprovedBy = AssignedTo;
                }

                await _unitOfWork.Jobs.UpdateAsync(job);
                //  await _unitOfWork.SaveAsync();

                // Build callback URL
                var callbackUrl = Url.Action("ViewJobApproval", "Job", new { prj = hdPrj }, protocol: Request.Scheme);

                // Fetch related data
                var assignedEmployee = await _unitOfWork.Users
                    .FindOneAsync(c => c.Id == AssignedTo)
                   ;

                var approver = await _unitOfWork.Users
                    .FindOneAsync(c => c.Id == job.ApprovedBy)
                   ;

                var project = await _unitOfWork.CoCs
                    .FindOneAsync(c => c.RefID == hdPrj)
                    ;

                if (assignedEmployee == null || project == null || approver == null)
                    return Json("Assignment completed, but some notification data was missing.");

                // Prepare email content
                string subject = $"Approval Status - Ref: {hdPrj}";
                string assignedBody = $@"
                Dear {assignedEmployee},<br/><br/>
                Project <b>{project.ProjectTitle}</b> (Ref: {hdPrj}) was assigned to you.<br/><br/>
                Kindly click the link to view Project information: 
                <a href='{callbackUrl}' title='Project Review'>Job Start Up Approval</a><br/><br/>
                Regards,<br/>{approver.FullName}";

                string approverBody = $@"
                Dear {approver.FullName},<br/><br/>
                You assigned Project <b>{project.ProjectTitle}</b> (Ref: {hdPrj}) to {assignedEmployee.FullName}.<br/><br/>
                Click the link to view Project information:
                <a href='{callbackUrl}' title='Project Review'>Job Start Up Approval</a><br/><br/>
                Regards,<br/>System";

                // Send emails
                var resAssignTo = _emailManager.SendEmailAsync(
                    assignedEmployee.Email, subject, assignedBody);

                var resApprovedBy = _emailManager.SendEmailAsync(
                    approver.Email, subject, approverBody);

                // Return confirmation
                var message = $"Assigned {assignedEmployee.FullName} to Project - {project.ProjectTitle}";
                return Json(message);


            }
            catch (Exception e)
            {

                return Json("An Error occurred: " + e.Message);
            }


        }
        [HttpPost]
        public async Task<IActionResult> AddJobApproval(Job JobObj, FormCollection form)
        {
            try
            {
                // --- 1️⃣ Validate and extract project info ---
                var projectId = form["ProjectId"];
                if (string.IsNullOrWhiteSpace(projectId))
                    return Json("Project reference is missing.");

                var project = await _unitOfWork.CoCs
                    .FindOneAsync(p => p.RefID == projectId)
                    ;

                if (project == null)
                    return Json("Project reference not found. Operation aborted!");

                // --- 2️⃣ Prepare common variables and URLs ---
                var callbackJobApproval = Url.Action("ViewJobApproval", "Job", new { prj = projectId }, Request.Scheme);
                var callbackJobStatus = Url.Action("ViewJobStatus", "Job", new { prj = projectId }, Request.Scheme);
                var username = _username ?? "System";

                // --- 3️⃣ Check for existing jobs ---
                var existingJobs = await _unitOfWork.Jobs
                    .FindAsync(p => p.ProjectId == projectId)
                   ;

                string resultMessage;

                // --- 4️⃣ Create new job if none exists ---
                if (!existingJobs.Any())
                {
                    if (!DateTime.TryParse(form["ApprovalDate"], out var approvalDate))
                        return Json("Invalid Approval Date format.");

                    var job = new Job
                    {
                        ProjectId = projectId,
                        ApprovedBy = form["hdApprovedBy"],
                        AssignedTo = form["hdAssignedTo"],
                        ApprovalDate = approvalDate,
                        CreatedOn = DateTime.Now,
                        CreatedBy = username
                    };

                    await _unitOfWork.Jobs.AddAsync(job);
                    // await _unitOfWork.SaveAsync();

                    await SendJobAssignmentEmailsAsync(
                        form["hdApprovedBy"],
                        form["hdAssignedTo"],
                        project.ProjectTitle,
                        projectId,
                        callbackJobApproval
                    );

                    resultMessage = "New Job Created Successfully.";
                }
                else
                {
                    // --- 5️⃣ Update existing job approval ---
                    if (!Enum.TryParse(form["JobStatus"], out JobStatus jobStatus))
                        return Json("Invalid Job Status.");

                    if (!Enum.TryParse(form["ApprovalStatus"], out ApproveStatus approvalStatus))
                        return Json("Invalid Approval Status.");

                    if (!DateTime.TryParse(form["ApprovalDate"], out var approvalDate))
                        return Json("Invalid Approval Date format.");

                    var approval = new Approval
                    {
                        ProjectId = projectId,
                        JobStatus = jobStatus,
                        ApprovalDate = approvalDate,
                        AssignedTo = 
                        await PageHelper.CheckEmployeeAsync(form["hdAssignedTo"])
                    ? form["hdAssignedTo"]
                    : await PageHelper.GetJobAssigneeAsync(projectId, false),
                       
                        Analysis = form["Analysis"],
                        AnalysisMethod = form["AnalysisMethod"],
                        PercentageComplete = form["PercentageComplete"],
                        DaysLeft = form["DaysLeft"],
                        ApprovedBy = form["hdApprovedBy"],
                        Comment = form["Comment"],
                        ApprovalStatus = approvalStatus,
                        CreatedOn = DateTime.Now,
                        CreatedBy = _username
                    };

                    await _unitOfWork.Approvals.AddAsync(approval);

                    // Update existing job record
                    var job = existingJobs.First();
                    job.PercentageComplete = form["PercentageComplete"];
                    job.ApprovalStatus = approvalStatus;
                    job.JobStatus = jobStatus;
                    await _unitOfWork.Jobs.UpdateAsync(job);

                    //  await _unitOfWork.SaveAsync();

                    // await SendStatusUpdateEmailsAsync(form, project, callbackJobStatus);
                    await SendJobAssignmentEmailsAsync(
                      form["hdApprovedBy"],
                      form["hdAssignedTo"],
                      project.ProjectTitle,
                      projectId,
                      callbackJobStatus
                  );

                    resultMessage = "Job Status Updated Successfully.";
                }

                // --- 6️⃣ Return success message ---
                return Json(resultMessage);


            }
            catch (Exception e)
            {

                return Json("An Error occurred: " + e.Message);
            }

        }
        //Edit Function


        private async Task SendJobAssignmentEmailsAsync(string approvedById, string assignedToId, string projectTitle, string projectId, string callbackUrl)
        {
            var approvedBy = await _unitOfWork.Users
                  .FindOneAsync(e => e.Id == approvedById);
            var assignedTo = await _unitOfWork.Users
                  .FindOneAsync(e => e.Id == assignedToId);



            if (approvedBy == null || assignedTo == null) return;

            string subject = $"Approval Status - Ref: {projectId}";

            string bodyToAssignee = $@"
        Dear {assignedTo.FullName},<br/><br/>
        Project {projectTitle} (Ref: {projectId}) was assigned to you.<br/><br/>
        View details: <a href='{callbackUrl}'>Job Start Up Approval</a><br/><br/>
        Regards,<br/>{approvedBy.FullName}";

            string bodyToApprover = $@"
        Dear {approvedBy.FullName},<br/><br/>
        You assigned Project {projectTitle} (Ref: {projectId}) to {assignedTo.FullName}.<br/><br/>
        View details: <a href='{callbackUrl}'>Job Start Up Approval</a><br/><br/>
        Regards,<br/>";

            await Task.WhenAll(
                _emailManager.SendEmailAsync(assignedTo.Email, subject, bodyToAssignee),
                _emailManager.SendEmailAsync(approvedBy.Email, subject, bodyToApprover)
            );
        }


        public async Task<IActionResult> EditJobApproval(string id)
        {
            try
            {




                var approvalId = Convert.ToInt32(id);
                var data = await _unitOfWork.Approvals.GetByIdAsync(approvalId);

                if (data == null)
                {
                    return NotFound("Approval record not found.");
                }

                // Use object initializer with conditional logic
                var approval = new Approval
                {
                    ApprovalId = data.ApprovalId,
                    ProjectId = data.ProjectId,
                    JobStatus = data.JobStatus,
                    ApprovalDate = data.ApprovalDate,
                   
                    Analysis = data.Analysis,
                    AnalysisMethod = data.AnalysisMethod,
                    PercentageComplete = data.PercentageComplete,
                    DaysLeft = data.DaysLeft,
                    AssignedTo = await PageHelper.CheckEmployeeAsync(data.AssignedTo)
                    ? data.AssignedTo
                    : await PageHelper.GetJobAssigneeAsync(data.ProjectId, false),
                    ApprovedBy = await PageHelper.CheckEmployeeAsync(data.ApprovedBy)
                    ? data.ApprovedBy
                    : await PageHelper.GetJobApproverAsync(data.ProjectId, false),

                    Comment = data.Comment,
                    ApprovalStatus = data.ApprovalStatus,
                    CreatedOn = data.CreatedOn,
                    CreatedBy = data.CreatedBy
                };

                // Use concise modern C# syntax
                ViewBag.getProjectTitle = new Func<string,Task<string>>(PageHelper.GetProjectTitleAsync);
                ViewBag.getEmpName = new Func<string, bool, Task<string>>(PageHelper.GetJobAssigneeAsync);





                return View(approval);

            }
            catch (Exception e)
            {

                return View("An Error occurred: " + e.Message);
            }


        }







        [HttpPost]
        public async Task<IActionResult> EditJobApproval(Approval ApprovalObj)
        {
            try
            {

                if (ApprovalObj == null)
                    return Json("Invalid request data.");

                var project = await _unitOfWork.CoCs
                    .FindOneAsync(p => p.RefID == ApprovalObj.ProjectId)
                    ;

                if (project == null)
                    return Json("Project reference not found. Operation aborted!");

                // Update Approval
                ApprovalObj.UpdatedOn = DateTime.Now;
                ApprovalObj.UpdatedBy = _username;
                await _unitOfWork.Approvals.UpdateAsync(ApprovalObj);

                // Update related Job
                var job = await _unitOfWork.Jobs
                    .FindOneAsync(c => c.ProjectId == ApprovalObj.ProjectId)
                   ;

                if (job != null)
                {
                    job.PercentageComplete = ApprovalObj.PercentageComplete;
                    job.ApprovalStatus = ApprovalObj.ApprovalStatus;
                    job.JobStatus = ApprovalObj.JobStatus;
                    await _unitOfWork.Jobs.UpdateAsync(job);
                }

                // _unitOfWork.Save();

                // Prepare notification data
                var projectTitle = project.ProjectTitle;
                var clientId = project.ClientId;
                var client = await _unitOfWork.Users
                    .FindOneAsync(c => c.Id == clientId);


                var clientName = client?.ContactName ?? "Client";
                var assignedToId = await PageHelper.CheckEmployeeAsync(ApprovalObj.AssignedTo)
                    ? ApprovalObj.AssignedTo
                    : await PageHelper.GetJobAssigneeAsync(ApprovalObj.ProjectId,false);
                var approvedById = await PageHelper.CheckEmployeeAsync(ApprovalObj.ApprovedBy)
                    ? ApprovalObj.ApprovedBy
                    : await PageHelper.GetJobApproverAsync(ApprovalObj.ProjectId, false);

                var assignedTo = await _unitOfWork.Users
                    .FindOneAsync(c => c.Id == assignedToId);

                var approvedBy = await _unitOfWork.Users
                    .FindOneAsync(c => c.Id == approvedById);




                if (assignedTo == null || approvedBy == null)
                    return Json("Assigned or Approver not found. Operation aborted!");

                var callbackUrl = Url.Action("ViewJobApproval", "Job", new { prj = ApprovalObj.ProjectId }, Request.Scheme);
                var subject = $"Job Status - {projectTitle} - Ref: {ApprovalObj.ProjectId}";

                // Choose email recipients & templates
                switch (ApprovalObj.PercentageComplete)
                {
                    case "39":
                    case "59":
                    case "72":
                    case "82":
                        await _emailTemplateService.SendEmailFromTemplateAsync(
                       approvedBy.Email, approvedBy.FullName, subject, "JobStatusUpdate",
                       new EmailDTO
                       {
                           RecipientName = approvedBy.ContactName,
                           ProjectTitle = projectTitle,
                           ProjectRef = ApprovalObj.ProjectId,
                           CallbackUrl = callbackUrl,
                           SenderName = assignedTo.FullName
                       }
                       );
                        break;

                    case "100":
                        // Send to approver
                        await _emailTemplateService.SendEmailFromTemplateAsync(
                            approvedBy.Email, approvedBy.FullName, subject, "JobStatusUpdate",
                            new EmailDTO
                            {
                                RecipientName = approvedBy.FullName,
                                ProjectTitle = projectTitle,
                                ProjectRef = ApprovalObj.ProjectId,
                                CallbackUrl = callbackUrl,
                                SenderName = approvedBy.FullName
                            }
                           );

                        // Send to client
                        await _emailTemplateService.SendEmailFromTemplateAsync(
                             client?.Email, clientName, subject, "JobCompletion",
                            new EmailDTO
                            {
                                RecipientName = clientName,
                                ProjectTitle = projectTitle,
                                ProjectRef = ApprovalObj.ProjectId,
                                CallbackUrl = callbackUrl,
                                SenderName = approvedBy.FullName
                            }
                            );
                        break;
                }

                return Json("Modified Record Successfully");


            }
            catch (Exception e)
            {

                return Json("An Error occurred: " + e.Message);
            }

        }


        //Geta all records function
        public async Task<IActionResult> GetJobApproval()
        {
            IEnumerable<Approval> data;

            if (UserHelper.IsAdminUser())
            {
                data = await _unitOfWork.Approvals.GetAllAsync(
                    orderBy: q => q.OrderByDescending(j => j.Id)
                );
            }
            else
            {
                data = await _unitOfWork.Approvals.GetAllAsync(
                     p => p.AssignedTo == _username,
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
        public async Task<IActionResult> GetJobByQueryReport(string fromDate, string toDate)
        {

            try
            {
                var data = await _unitOfWork.Jobs.GetAllAsync();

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

                return Json("An Error occurred: " + e.Message);
            }

        }
        #endregion


        #region Job Review


        public async Task<IActionResult> AddJobReview(string prj)
        {

            var project = await _unitOfWork.CoCs
           .FindOneAsync(n => n.RefID == prj);
            if (project == null)
            {
                return RedirectToAction("Index", "Job");
            }

            // Determine if the current user is an admin
            bool isAdmin = UserHelper.IsAdminUser();

            // Fetch client or project manager name safely

            var data = await _unitOfWork.Users.GetAllAsync();
            string empName = isAdmin
                ? data.Where(e => e.Id == project.ProjectManager).FirstOrDefault()?
                    .FullName
                : data.Where(c => c.Id == project.UpdatedBy)
                    .FirstOrDefault()?.FullName;
            string clientName = data.Where(c => c.Id == project.ClientId)
                    .FirstOrDefault()?.ContactName;
            // Populate ViewBag properties
            ViewBag.RefId = project.RefID;
            ViewBag.ClientName = clientName ?? "Unknown";
            ViewBag.ReviewerBy = empName;

            return View();

        }

        public async Task<IActionResult> ViewReview()
        {
            var review = await _unitOfWork.JobReviews
            .GetAllAsync(orderBy: q => q.OrderByDescending(j => j.Id));
            if (review == null)
            {
                return RedirectToAction("Index", "Job");
            }



            return View(review);

        }




        [HttpPost]
        public async Task<JsonResult> AddJobReview(IFormCollection form)
        {
            //  @Html.Hidden("ReviewerBy")

            try
            {

                // Validate Job Reference
                string projectId = form["JobId"];
                if (string.IsNullOrEmpty(projectId))
                    return Json("Job reference is missing.");

                // Generate callback URL
                string callbackUrl = Url.Action(
                    "ViewJobReviewDetail",
                    "Job",
                    new { prj = projectId },
                    protocol: Request.Scheme
                );

                // Retrieve project and job info
                var project = await _unitOfWork.CoCs
                    .FindOneAsync(c => c.RefID == projectId);


                if (project == null)
                    return Json("Project not found. Operation aborted.");

                var job = await _unitOfWork.Jobs
                    .FindOneAsync(c => c.ProjectId == projectId);


                if (job == null)
                    return Json("Job not found. Operation aborted.");

                var assignedEmployee = await _unitOfWork.Users
                    .FindOneAsync(c => c.Id == job.AssignedTo);


                if (assignedEmployee == null)
                    return Json("Assigned employee not found.");

                // Prepare Email Data
                string subject = $"Job Review on Project - Ref: {projectId}";
                string reviewer = form["Reviewer"];
                string statusText = (form["Accepted"] == "false") ? "not accepted" : "accepted";

                // Use email template service
                string emailBody = await _emailTemplateService.SendEmailFromTemplateAsync(
                     assignedEmployee.Email,
                    assignedEmployee.FullName,
                    subject,
                    "JobReviewNotification",
                    new
                    {
                        RecipientName = assignedEmployee.FullName,
                        ProjectTitle = project.ProjectTitle,
                        ProjectId = projectId,
                        ReviewStatus = statusText,
                        CallbackUrl = callbackUrl,
                        ReviewerName = reviewer
                    }



                );

                //// Send email
                //string emailResult = await _emailTemplateService.SendEmailAsync(
                //    assignedEmployee.Email,
                //    assignedEmployee.FullName,
                //    subject,
                //    emailBody
                //);

                // Create Job Review
                var jobReview = new JobReview
                {
                    JobId = job.JobId,
                    ReviewDate = DateTime.Parse(form["ReviewDate"], CultureInfo.InvariantCulture),
                    Reviewer = form["ReviewerBy"],
                    Review = form["Review"],
                    ApprovalStatus = Enum.Parse<ApproveStatus>(form["ApprovalStatus"]),
                    Accepted = form["Accepted"] != "false",
                    // IsGuest = !PageHelper.IsAdminUser(),
                    Comment = form["Comment"],
                    CreatedOn = DateTime.Now,
                    CreatedBy = _username
                };

                await _unitOfWork.JobReviews.AddAsync(jobReview);

                // Update Job Approval Status if Accepted
                if (form["Accepted"] != "false")
                {
                    job.ApprovalStatus = ApproveStatus.Accepted;
                    await _unitOfWork.Jobs.UpdateAsync(job);
                }
                else
                {
                    job.ApprovalStatus = ApproveStatus.Rejected;
                    await _unitOfWork.Jobs.UpdateAsync(job);
                }

                // await _unitOfWork.CompleteAsync();

                return Json("Your review has been saved and email notification sent successfully.");







            }



            catch (Exception e)
            {

                return Json("An Error occurred: " + e.Message);
            }





        }
        public async Task<IActionResult> EditJobReview(string id)
        {
            try
            {
                if (string.IsNullOrEmpty(id))
                    return RedirectToAction("Index", "Job");

                int queryId = Convert.ToInt32(id);
                var jobReview = await _unitOfWork.JobReviews.GetByIdAsync(queryId);

                if (jobReview == null)
                    return RedirectToAction("Index", "Job");

                // Build the model
                var model = new JobReview
                {
                    JobId = jobReview.JobId,
                    JobReviewId = jobReview.JobReviewId,
                    Accepted = jobReview.Accepted,
                    ApprovalStatus = jobReview.ApprovalStatus,
                    Reviewer = jobReview.Reviewer,
                    Review = jobReview.Review ?? string.Empty,
                    ReviewDate = jobReview.ReviewDate,
                    Comment = jobReview.Comment ?? string.Empty,
                    UpdatedBy = jobReview.UpdatedBy ?? string.Empty,
                    UpdatedOn = jobReview.UpdatedOn,
                    CreatedBy = jobReview.CreatedBy ?? string.Empty,
                    CreatedOn = jobReview.CreatedOn
                };

                // Determine reviewer display name
                string clientName;
                if (!jobReview.User.IsEmployee)
                {
                    var customer = await _unitOfWork.Users
                        .FindOneAsync(c => c.Id == jobReview.Reviewer);


                    clientName = customer?.ContactName ?? "Unknown Customer";
                }
                else
                {
                    var employee = await _unitOfWork.Users
                        .FindOneAsync(c => c.Id == jobReview.Reviewer);

                    clientName = employee?.FullName ?? "Unknown Employee";
                }

                ViewBag.ClientName = clientName;

                return View(model);
                //  ViewData["LoginType"] = data;


            }
            catch (Exception e)
            {

                return View("An Error occurred: " + e.Message);
            }


        }

        [HttpPost]
        public async Task<IActionResult> EditJobReview(JobReview jobReview)
        {
            try
            {
                if (jobReview == null)
                    return Json("Invalid job review data.");

                // Handle Guest Reviewer
                if (User.IsInRole("Guest"))
                {
                    // jobReview.IsGuest = true;
                    var customer = await _unitOfWork.Users
                        .FindOneAsync(c => c.Email == _username);


                    if (customer != null)
                        jobReview.Reviewer = customer.Id.ToString();
                }

                // Update review metadata
                jobReview.UpdatedOn = DateTime.Now;
                jobReview.UpdatedBy = _username;

                await _unitOfWork.JobReviews.UpdateAsync(jobReview);

                // Handle Accepted/Rejected reviews
                if (jobReview.Accepted)
                {
                    var approvalStatus = jobReview.Accepted ? ApproveStatus.Accepted : ApproveStatus.Rejected;

                    // Update Job entity
                    var job = await _unitOfWork.Jobs
                        .FindOneAsync(j => j.Id == jobReview.JobId);


                    if (job != null)
                    {
                        job.JobStatus = JobStatus.ResultDocumented;
                        job.ApprovalStatus = approvalStatus;

                        await _unitOfWork.Jobs.UpdateAsync(job);
                    }

                    // Update latest Approval entity
                    var approval = await _unitOfWork.Approvals
                        .GetAllAsync(a => a.ProjectId == jobReview.Job.ProjectId, orderBy: q => q.OrderByDescending(j => j.ApprovalId));


                    var approvalList = approval.FirstOrDefault();


                    if (approval != null)
                    {
                        approvalList.ApprovalStatus = approvalStatus;
                        await _unitOfWork.Approvals.UpdateAsync(approvalList);
                    }
                }



                return Json("Modified Record Successfully");




            }
            catch (Exception e)
            {

                return Json("An Error occurred: " + e.Message);
            }


        }


        public async Task<IActionResult> ViewJobReviewDetail(string prj)
        {
            try
            {



                if (string.IsNullOrEmpty(prj))
                    return RedirectToAction("Index", "Job");

                var jobReview = await _unitOfWork.JobReviews
                    .FindAsync(m => m.Job.ProjectId == prj);
                // .OrderByDescending(p => p.JobReviewId)
                // .FirstOrDefault()
                var dtjobReview = jobReview.OrderByDescending(p => p.JobReviewId).FirstOrDefault();

                if (dtjobReview == null)
                    return RedirectToAction("Index", "Job");

                // Get reviewer name depending on guest or employee
                string reviewerName = string.Empty;

                if (!dtjobReview.User.IsEmployee)
                {
                    var customer = await _unitOfWork.Users
                        .FindOneAsync(c => c.Id == dtjobReview.Reviewer)
                        ;

                    reviewerName = customer?.ContactName ?? "Unknown Customer";
                }
                else
                {
                    var employee = await _unitOfWork.Users
                        .FindOneAsync(c => c.Id == dtjobReview.Reviewer)
                        ;

                    reviewerName = employee?.FullName ?? "Unknown Employee";
                }

                var createdByName = await PageHelper.GetEmployeeNameAsync(dtjobReview.CreatedBy);
                var updatedByName = await PageHelper.GetEmployeeNameAsync(dtjobReview.UpdatedBy);


                var model = new JobReview
                {
                    JobId = dtjobReview.JobId,
                    JobReviewId = dtjobReview.JobReviewId,
                    Accepted = dtjobReview.Accepted,
                    ApprovalStatus = dtjobReview.ApprovalStatus,
                    Reviewer = reviewerName,
                    Review = dtjobReview.Review ?? string.Empty,
                    ReviewDate = dtjobReview.ReviewDate,
                    Comment = dtjobReview.Comment ?? string.Empty,
                    UpdatedBy = updatedByName ?? string.Empty,
                    UpdatedOn = dtjobReview.UpdatedOn,
                    CreatedBy = createdByName ?? string.Empty,
                    CreatedOn = dtjobReview.CreatedOn
                };

                return View(model);



            }
            catch (Exception e)
            {

                return View("An Error occurred: " + e.Message);
            }


        }

        public async Task<IActionResult> ViewJobReviewSum()
        {
            List<JobReview> jobReviews;

            var userId = UserHelper.GetUserId();
            var isAdmin = UserHelper.IsAdminUser();
            var isLabWorker = User.IsInRole("LabTech");

            if (isAdmin)
            {
                // Admins see all unique job reviews
                var allReviews = await _unitOfWork.JobReviews.GetAllAsync();
                jobReviews = allReviews
                    .GroupBy(x => x.JobId)
                    .Select(x => x.First())
                    .ToList();
            }
            else if (isLabWorker)
            {
                // Lab workers see jobs assigned to them that are not accepted
                var assignedJobs = await _unitOfWork.Jobs.FindAsync(j =>
                    j.AssignedTo == userId && j.ApprovalStatus != ApproveStatus.Accepted);

                var jobIds = assignedJobs.Select(j => j.ProjectId).ToList();

                if (jobIds.Any())
                {
                    var labReviews = await _unitOfWork.JobReviews.FindAsync(r => jobIds.Contains(r.Job.ProjectId));
                    jobReviews = labReviews
                        .GroupBy(x => x.JobId)
                        .Select(x => x.First())
                        .ToList();
                }
                else
                {
                    jobReviews = new List<JobReview>();
                }
            }
            else
            {
                // Regular users: only their own reviews
                var userReviews = await _unitOfWork.JobReviews.FindAsync(p => p.CreatedBy == _username);
                jobReviews = userReviews
                    .GroupBy(x => x.JobId)
                    .Select(x => x.First())
                    .ToList();
            }

            // Get all reviewer IDs in batches
            var reviewerIds = jobReviews
                .Select(r => r.Reviewer)
                .Distinct()
                .ToList();

            if (!reviewerIds.Any())
                return View(new List<JobReview>()); // nothing to show

            // Load all users in one query (faster)
            var users = await _unitOfWork.Users.FindAsync(u => reviewerIds.Contains(u.Id));
            var usersDict = users.ToDictionary(u => u.Id, u => u);

            // Pre-fetch all employee and creator names asynchronously
            var employeeTasks = jobReviews.Select(async r => new
            {
                Review = r,
                CreatedByName = await PageHelper.GetEmployeeNameAsync(r.CreatedBy),
                UpdatedByName = await PageHelper.GetEmployeeNameAsync(r.UpdatedBy)
            });

            var reviewResults = await Task.WhenAll(employeeTasks);

            // Build final model
            var model = reviewResults.Select(result =>
            {
                var item = result.Review;
                var user = usersDict.GetValueOrDefault(item.Reviewer);

                return new JobReview
                {
                    JobId = item.JobId,
                    JobReviewId = item.JobReviewId,
                    Accepted = item.Accepted,
                    ApprovalStatus = item.ApprovalStatus,
                    Reviewer = user == null
                        ? "Unknown"
                        : user.IsEmployee
                            ? user.FullName
                            : user.ContactName,
                    Review = item.Review ?? string.Empty,
                    ReviewDate = item.ReviewDate,
                    Comment = item.Comment ?? string.Empty,
                    UpdatedBy = result.UpdatedByName ?? string.Empty,
                    UpdatedOn = item.UpdatedOn,
                    CreatedBy = result.CreatedByName ?? string.Empty,
                    CreatedOn = item.CreatedOn
                };
            }).ToList();

            return View(model);
        }





        public async Task<IActionResult> ViewJobReview(string prj)
        {
            if (string.IsNullOrWhiteSpace(prj))
                return RedirectToAction("ViewJobReviewSum", "Job");

            var userId = UserHelper.GetUserId();
            var isAdmin = UserHelper.IsAdminUser();
            var isLabWorker = User.IsInRole("LabWorker");

            List<JobReview> jobReviews = new();

            // Step 1: Role-based job review selection
            if (isAdmin)
            {
                jobReviews = (await _unitOfWork.JobReviews
                    .FindAsync(r => r.Job.ProjectId == prj))
                    .OrderByDescending(r => r.JobReviewId)
                    .ToList();
            }
            else if (isLabWorker)
            {
                var assignedJobs = await _unitOfWork.Jobs
                    .FindAsync(j => j.AssignedTo == userId);

                var projectIds = assignedJobs.Select(j => j.ProjectId).ToList();

                if (projectIds.Any() && projectIds.Contains(prj))
                {
                    jobReviews = (await _unitOfWork.JobReviews
                        .FindAsync(r => r.Job.ProjectId == prj))
                        .OrderByDescending(r => r.JobReviewId)
                        .ToList();
                }
            }
            else
            {
                jobReviews = (await _unitOfWork.JobReviews
                    .FindAsync(r => r.CreatedBy == userId && r.Job.ProjectId == prj))
                    .OrderByDescending(r => r.JobReviewId)
                    .ToList();
            }

            if (!jobReviews.Any())
                return View(new List<JobReview>());

            // Step 2: Collect reviewer IDs
            var reviewerIds = jobReviews
                .Select(r => r.Reviewer)
                .Distinct()
                .ToList();

            // Step 3: Batch fetch user info
            var users = await _unitOfWork.Users.FindAsync(u => reviewerIds.Contains(u.Id));
            var userLookup = users.ToDictionary(u => u.Id, u => u);

            // Step 4: Parallel fetch of creator/updater names
            var mapped = await Task.WhenAll(jobReviews.Select(async r =>
            {
                var createdByName = await PageHelper.GetEmployeeNameAsync(r.CreatedBy);
                var updatedByName = await PageHelper.GetEmployeeNameAsync(r.UpdatedBy);

                var reviewerUser = userLookup.GetValueOrDefault(r.Reviewer);
                var reviewerName = reviewerUser == null
                    ? "Unknown"
                    : reviewerUser.IsEmployee
                        ? reviewerUser.FullName
                        : reviewerUser.ContactName;

                return new JobReview
                {
                    JobId = r.JobId,
                    JobReviewId = r.JobReviewId,
                    Accepted = r.Accepted,
                    ApprovalStatus = r.ApprovalStatus,
                    Reviewer = reviewerName,
                    Review = r.Review ?? string.Empty,
                    ReviewDate = r.ReviewDate,
                    Comment = r.Comment ?? string.Empty,
                    CreatedBy = createdByName ?? string.Empty,
                    CreatedOn = r.CreatedOn,
                    UpdatedBy = updatedByName ?? string.Empty,
                    UpdatedOn = r.UpdatedOn
                };
            }));

            // Step 5: Return view with DTO model
            return View(mapped);
        }


















        #endregion





        #region Job Result


        public async Task<IActionResult> ViewJobResult(string prj)
        {
            try
            {
                List<JobResult> JobResults = new();
                JobResults = (await _unitOfWork.JobResults
                  .FindAsync(c => c.ProjectId == prj))
                  .OrderByDescending(p => p.JobResultId)
                  .ToList();

                return View(JobResults);
            }

            catch (Exception e)
            {

                return Json("An Error occurred: " + e.Message);
            }

        }


        public async Task<IActionResult> ViewJobSampleResult(string prj)
        {
            if (string.IsNullOrEmpty(prj))
                return RedirectToAction("ListJob", "Job");

            // Fetch CoC entry once
            var cocModel = (await _unitOfWork.CoCs
                .FindOneAsync(n => n.RefID == prj))
                ;

            if (cocModel == null)
            {
                ViewBag.JobID = "No Job Reference. Add manually";
                return View();
            }

            string refId = cocModel.RefID;

            // Setup basic view data
            ViewBag.JobID = refId;
            ViewBag.SampleTypeList = PageHelper.EnumToList(typeof(SampleType));
            ViewBag.getParameterName = new Func<string, Task<string>>(PageHelper.GetParameterNameAsync);
            ViewBag.getParameterResult = new Func<string,string, Task<string>>(PageHelper.GetParameterResultAsync);
            ViewBag.getSampleId = new Func<string, string, Task<string>> (PageHelper.GetSampleIdAsync);

            // Load all related entities concurrently for performance
            var jobTask = _unitOfWork.Jobs
                .FindAsync(p => p.ProjectId == refId);
            var approvalTask = _unitOfWork.Approvals
                .FindAsync(p => p.ProjectId == refId);
            var jobResultTask = _unitOfWork.JobResults
                .FindAsync(p => p.ProjectId == refId);
            var cocSampleTask = _unitOfWork.CoCSamples
                .FindAsync(p => p.RefID == refId);
            var cocParameterTask = _unitOfWork.CoCParameters
                .FindAsync(p => p.RefID == refId);

            await Task.WhenAll(jobTask, approvalTask, jobResultTask, cocSampleTask, cocParameterTask);

            var jobs = await jobTask;
            var approvals = await approvalTask;
            var jobResults = await jobResultTask;
            var samples = await cocSampleTask;
            var parameters = await cocParameterTask;

            // Prepare DTO
            var model = new CustodyDTO
            {
                ProjectDate = cocModel.ProjectDate,
                ProjectTitle = cocModel.ProjectTitle ?? "No Project Title",
                RefID = cocModel.RefID ?? string.Empty,
                ProjectId = cocModel.ProjectId,
                JobStatus = jobs.FirstOrDefault().JobStatus,
                Comment = jobs.OrderByDescending(m => m.JobId).FirstOrDefault()?.Comment ?? string.Empty,
                ProjectManager = await PageHelper.GetEmployeeNameAsync(cocModel.ProjectManager),
                ClientName = await PageHelper.GetClientNameAsync(cocModel.ClientId),
                Sampler = cocModel.Sampler ?? string.Empty,
                SampleRecievedBy = await PageHelper.GetEmployeeNameAsync(cocModel.SampleRecievedBy),
                Approval = approvals.OrderByDescending(c => c.ApprovalId).FirstOrDefault(),
                Job = jobs.FirstOrDefault(),
                JobResult = jobResults.ToList(),
                cocSample = samples.ToList(),
                cocParameter = parameters.ToList()
            };

            return View(model);
        }
        #endregion
       
        #region Helper Methods
        //private async Task<string> GetEmployeeNameAsync(string employeeId)
        //{
        //    if (string.IsNullOrEmpty(employeeId))
        //        return string.Empty;

        //    var employee = (await _unitOfWork.Users
        //        .FindByAsync(c => c.Id == employeeId))
        //        .FirstOrDefault();

        //    return employee?.FullName ?? string.Empty;
        //}

        //private async Task<string> GetClientNameAsync(string clientId)
        //{
        //    if (string.IsNullOrEmpty(clientId))
        //        return string.Empty;

        //    if (!int.TryParse(clientId, out int id))
        //        return string.Empty;

        //    var client = (await _unitOfWork.CustomerRepository
        //        .FindByAsync(c => c.CustomerId == id))
        //        .FirstOrDefault();

        //    return client?.ContactName ?? string.Empty;
        //}





        //public async Task<IActionResult> PrintJobSampleResult(string prj)
        //{

        //    if (string.IsNullOrWhiteSpace(prj))
        //        return RedirectToAction("ListJob", "Job");

        //    // Retrieve CoC record once
        //    var coc = (await _unitOfWork.CoCs
        //        .FindOneAsync(n => n.RefID == prj))
        //        ;

        //    if (coc == null)
        //        return NotFound("No Chain of Custody record found for this project.");

        //    string refId = coc.RefID;

        //    // Populate dropdown list
        //    ViewBag.JobID = refId;
        //    ViewBag.SampleTypeList = PageHelper.EnumToList(typeof(SampleType));

        //    // Fetch related entities in parallel for better performance
        //    var taskSamples = _unitOfWork.CoCSamples.FindAsync(n => n.RefID == refId);
        //    var taskApproval = _unitOfWork.Approvals.FindAsync(p => p.ProjectId == refId);
        //    var taskJobs = _unitOfWork.Jobs.FindAsync(p => p.ProjectId == refId);
        //    var taskResults = _unitOfWork.JobResults.FindAsync(p => p.ProjectId == refId);
        //    var taskParameters = _unitOfWork.CoCParameters.FindAsync(p => p.JobId == int.Parse(refId));

        //    await Task.WhenAll(taskSamples, taskApproval, taskJobs, taskResults, taskParameters);

        //    // Resolve names
        //    string projectManagerName = await PageHelper.GetEmployeeNameAsync( _unitOfWork,coc.ProjectManager);
        //    string clientName = await PageHelper.GetClientNameAsync(_unitOfWork,coc.ClientId );
        //    string sampleReceivedBy = await PageHelper.GetEmployeeNameAsync( _unitOfWork,coc.SampleRecievedBy);

        //    // Build DTO
        //    var model = new CustodyDTO
        //    {
        //        ProjectDate = coc.ProjectDate,
        //        ProjectTitle = coc.ProjectTitle ?? "No Project Title",
        //        RefID = coc.RefID,
        //        JobID = coc.JobID,
        //        ProjectManager = projectManagerName,
        //        ClientName = clientName,
        //        Sampler = coc.Sampler ?? "",
        //        SampleRecievedBy = sampleReceivedBy,
        //        Comment = coc.Comment ?? "",

        //        Approval = (await taskApproval).OrderByDescending(c => c.ApprovalId).FirstOrDefault(),
        //        Job = (await taskJobs).FirstOrDefault(),
        //        JobResult = (await taskResults).ToList(),
        //        cocSample = (await taskSamples).ToList(),
        //        cocParameter = (await taskParameters).ToList(),
        //    };

        //    // Bind helper delegates for Razor view
        //    ViewBag.getParameterName = new Func<string, string>(getParameterConstant);
        //    ViewBag.getParameterResult = new Func<string, string, string>(getParameterResult);
        //    ViewBag.getSampleId = new Func<string, string, int>(getSampleId);

        //    // Generate PDF
        //    var report = new PartialViewAsPdf("~/Views/Job/ViewJobSampleResultPDF.cshtml", model);
        //    return report;
        //}




        public async Task<IActionResult> GenerateJobReportPdfAsync(string prj)
        {
            if (string.IsNullOrEmpty(prj))
                return BadRequest("Invalid Project Reference.");

            var dTime = DateTime.Now;
            var stringstrPDFFileName = $"{prj}_{dTime:yyyyMMddHHmmss}.pdf";

            // 1️⃣ Retrieve main CoC model
            var cocModel = await _unitOfWork.CoCs
                .FindOneAsync(n => n.RefID == prj)
              ;

            if (cocModel == null)
                return NotFound("No CoC record found for this project.");

            var RefId = cocModel.RefID ?? string.Empty;

            // List<Job> jobTask = new();
            // 2️⃣ Fetch related data using Unit of Work


            var jobTask = _unitOfWork.Jobs
               .FindAsync(p => p.ProjectId == RefId);
            var approvalTask = _unitOfWork.Approvals
                .FindAsync(p => p.ProjectId == RefId);
            var jobResultTask = _unitOfWork.JobResults
                .FindAsync(p => p.ProjectId == RefId);
            var cocSampleTask = _unitOfWork.CoCSamples
                .FindAsync(p => p.RefID == RefId);
            var cocParameterTask = _unitOfWork.CoCParameters
                .FindAsync(p => p.RefID == RefId);

            await Task.WhenAll(jobTask, cocSampleTask, cocParameterTask, approvalTask, jobResultTask);

            var jobs = await jobTask;
            var approvals = await approvalTask;
            var jobResults = await jobResultTask;
            var samples = await cocSampleTask;
            var parameters = await cocParameterTask;


            // 3️⃣ Build DTO
            var model = new CustodyDTO
            {
                ProjectDate = cocModel.ProjectDate,
                ProjectTitle = cocModel.ProjectTitle ?? "No Project Title",
                RefID = cocModel.RefID ?? string.Empty,
                ProjectId = cocModel.ProjectId,
                JobStatus = jobs.FirstOrDefault().JobStatus,
                Comment = jobs.OrderByDescending(m => m.JobId).FirstOrDefault()?.Comment ?? string.Empty,
                ProjectManager = await PageHelper.GetEmployeeNameAsync(cocModel.ProjectManager),
                ClientName = await PageHelper.GetClientNameAsync( cocModel.ClientId),
                Sampler = cocModel.Sampler ?? string.Empty,
                SampleRecievedBy = await PageHelper.GetEmployeeNameAsync( cocModel.SampleRecievedBy),
                Approval = approvals.OrderByDescending(c => c.ApprovalId).FirstOrDefault(),
                Job = jobs.FirstOrDefault(),
                JobResult = jobResults.ToList(),
                cocSample = samples.ToList(),
                cocParameter = parameters.ToList()
            };

          

            // ✅ Render Razor HTML
            string htmlContent = await RazorViewRenderer.RenderPartialViewToStringAsync(
                this, "~/Views/Report/_JobReportPDF.cshtml", model);

            // ✅ Convert HTML to PDF
            var pdfDoc = new HtmlToPdfDocument()
            {
                GlobalSettings = new GlobalSettings
                {
                    ColorMode = ColorMode.Color,
                    Orientation = Orientation.Portrait,
                    PaperSize = PaperKind.A4,
                    DocumentTitle = $"Job Report - {model.ProjectId}",
                    Margins = new MarginSettings { Top = 10, Bottom = 10 }
                },
                Objects =
                {
                    new ObjectSettings
                    {
                        HtmlContent = htmlContent,
                        WebSettings = { DefaultEncoding = "utf-8", LoadImages = true },
                        FooterSettings = { FontSize = 9, Center = "Generated on [date] [time]" }
                    }
                }
            };

            var pdfBytes = _pdfConverter.Convert(pdfDoc);

            return File(pdfBytes, "application/pdf", $"JobReport_{model.ProjectId}_{DateTime.Now:yyyyMMddHHmmss}.pdf");

        }

     


       

        public async Task<IActionResult> AddJobResult(string prj)
        {
            // Validate project ID
            if (string.IsNullOrWhiteSpace(prj))
                return Redirect("/Job/ListJob");

            // Check if job result already exists
            var existingResults = await _unitOfWork.JobResults.FindAsync(n => n.ProjectId == prj);
            if (existingResults.Any())
                return Redirect($"/Job/EditJobResult/?prj={prj}");

            // Retrieve CoC entry
            var cocModel = (await _unitOfWork.CoCs.FindAsync(n => n.RefID == prj)).FirstOrDefault();
            if (cocModel == null)
            {
                ViewBag.ErrorMsg = "Error Opening Job Result Form — CoC record not found.";
                TempData["ErrorMsg"] = "Error Opening Job Result Form — CoC record not found.";
                return Redirect($"/home/Error/?prj={prj}");
            }

            string refId = cocModel.RefID ?? "No Project Reference, Add manually";
            ViewBag.JobID = refId;

            // Populate sample type list for dropdowns
            ViewBag.SampleTypeList = PageHelper.EnumToList(typeof(SampleType));

            // Retrieve related data
            var samples = (await _unitOfWork.CoCSamples.FindAsync(n => n.RefID == prj)).ToList();
            if (!samples.Any())
            {
                ViewBag.ErrorMsg = "Error Opening Job Result Form — No sample records found.";
                TempData["ErrorMsg"]="Error Opening Job Result Form — No sample records found.";
                return Redirect($"/home/Error/?prj={prj}");
            }

            var approvals = await _unitOfWork.Approvals.FindAsync(p => p.ProjectId == refId);
            var jobs = await _unitOfWork.Jobs.FindAsync(p => p.ProjectId == refId);
            var cocParameters = await _unitOfWork.CoCParameters.FindAsync(p => p.RefID == refId);

            // Build DTO model
            var model = new CustodyDTO
            {
                ProjectDate = cocModel.ProjectDate,
                ProjectTitle = cocModel.ProjectTitle ?? "No Project Title",
                RefID = cocModel.RefID ?? string.Empty,
                ProjectId = cocModel.ProjectId,
                ProjectManager = cocModel.ProjectManager,
                ClientName = await PageHelper.GetClientNameAsync(cocModel.ClientId),
                Sampler = cocModel.Sampler,
                SampleRecievedBy = cocModel.SampleRecievedBy,
                Comment = cocModel.Comment,
                Approval = approvals.OrderByDescending(c => c.ApprovalId).FirstOrDefault(),
                Job = jobs.FirstOrDefault(),
                cocSample = samples,
                cocParameter = cocParameters.ToList()
            };

            // Provide helper method to View
            ViewBag.GetParameterName = new Func<string, Task<string>>(PageHelper.GetParameterConstantAsync);

            // Render view with model
            return View(model);






        }




        [HttpPost]
        public async Task<IActionResult> AddJobResult(IFormCollection form)
        {

            var jobId = form["JobId"].ToString();
            if (string.IsNullOrWhiteSpace(jobId))
                return Json("Invalid Job ID provided.");

            try
            {
                // Check if project exists
                var project = (await _unitOfWork.CoCs.FindAsync(p => p.RefID == jobId)).FirstOrDefault();
                if (project == null)
                    return Json("Project reference was not found. Operation aborted!");

                // Check for existing jobs
                var jobData = (await _unitOfWork.Jobs.FindAsync(j => j.ProjectId == jobId)).ToList();
                if (!jobData.Any())
                    return Json("Job reference ID not found in the records.");

                // Fetch samples
                var cocSamples = (await _unitOfWork.CoCSamples.FindAsync(s => s.RefID == jobId)).ToList();
                if (!cocSamples.Any())
                    return Json("No samples found for this project. Operation aborted!");

                int sampleIndex = 1;

                //  await _unitOfWork.BeginTransactionAsync();

                foreach (var cocSample in cocSamples)
                {
                    var cocParameters = (await _unitOfWork.CoCParameters
                        .FindAsync(p => p.RefID == cocSample.LabSampleID))
                        .ToList();

                    int paramIndex = 1;

                    foreach (var cocParam in cocParameters)
                    {
                        string parameterKey = $"Parameter{sampleIndex}{paramIndex}";
                        string resultKey = $"Result{sampleIndex}{paramIndex}";
                        string labSampleKey = $"LabSample{sampleIndex}";

                        // Validate form fields
                        if (string.IsNullOrWhiteSpace(form[parameterKey]) || string.IsNullOrWhiteSpace(form[resultKey]))
                        {
                            paramIndex++;
                            continue;
                        }

                        string[] paramParts = form[parameterKey].ToString().Split('-');
                        if (paramParts.Length < 2)
                        {
                            paramIndex++;
                            continue;
                        }

                        var jobResult = new JobResult
                        {
                            ProjectId = jobId,
                            SampleId = form[labSampleKey],
                            Parameter = paramParts[1],
                            Result = form[resultKey],
                            CreatedBy = User.Identity?.Name ?? "System",
                            CreatedOn = DateTime.UtcNow
                        };

                        await _unitOfWork.JobResults.AddAsync(jobResult);
                        paramIndex++;
                    }

                    sampleIndex++;
                }



                return Json("Job results added successfully.");
            }
            catch (Exception ex)
            {
                // await _unitOfWork.RollbackAsync();
                // Log exception (if you have a logger)
                Console.WriteLine($"Error saving job results: {ex.Message}");
                return Json("An error occurred while saving job results. Transaction rolled back.");
            }

        }




        public async Task<IActionResult> EditJobResult(string prj)
        {
            if (string.IsNullOrEmpty(prj))
                return RedirectToAction("Index");

            try
            {
                // Find CoC record using JobID
                var cocRecord = (await _unitOfWork.CoCs
                    .FindAsync(c => c.ProjectId == prj))
                    .FirstOrDefault();

                if (cocRecord == null)
                {
                    TempData["errorMsg"] = "No Project Reference.Kindly confirm project exists.";
                   
                    return Redirect($"/home/Error/?prj={prj}");
                }

                var refId = cocRecord.RefID ?? "No Project Reference, Add manually";
                ViewBag.JobID = refId;

                // Load sample types from Enum
                ViewBag.SampleTypeList = PageHelper.EnumToList(typeof(SampleType));

                // Fetch related data using the same Unit of Work
                var samples = (await _unitOfWork.CoCSamples.FindAsync(s => s.RefID == refId)).ToList();
                var approvals = (await _unitOfWork.Approvals.FindAsync(a => a.ProjectId == refId))
                    .OrderByDescending(a => a.ApprovalId)
                    .FirstOrDefault();
                var jobs = (await _unitOfWork.Jobs.FindAsync(j => j.ProjectId == refId)).ToList();
                var jobResults = (await _unitOfWork.JobResults.FindAsync(r => r.ProjectId == refId)).ToList();
                var parameters = (await _unitOfWork.CoCParameters.FindAsync(p => p.RefID == refId)).ToList();

                // Build the DTO
                var model = new CustodyDTO
                {
                    ProjectDate = cocRecord.ProjectDate,
                    ProjectTitle = cocRecord.ProjectTitle ?? "No Project Title",
                    RefID = cocRecord.RefID ?? "",
                    ProjectId = cocRecord.ProjectId,
                    ProjectManager = cocRecord.ProjectManager,
                    ClientName = await PageHelper.GetClientNameAsync(cocRecord.ClientId),
                    Sampler = cocRecord.Sampler,
                    SampleRecievedBy = cocRecord.SampleRecievedBy,
                    Comment = cocRecord.Comment,
                    Approval = approvals,
                    Job = jobs.FirstOrDefault(),
                    JobResult = jobResults,
                    cocSample = samples,
                    cocParameter = parameters
                };

                // Attach helper delegates to ViewBag for dynamic view logic
                ViewBag.getParameterName = new Func<string,Task<string>>(PageHelper.GetParameterConstantAsync);
                ViewBag.getParameterResult = new Func<string,string,Task<string>>(PageHelper.GetParameterResultAsync);
                ViewBag.getSampleId = new Func<string, string, Task<string>>(PageHelper.GetSampleIdAsync);
                ViewBag.getProjectTitle = new Func<string, Task<string>>(PageHelper.GetProjectTitleAsync);
                ViewBag.chkJobAccepedByClient = await PageHelper.CheckJobAcceptedByClientAsync(prj);

                return View(model);
            }
            catch (Exception ex)
            {
                // You can replace this with ILogger for better tracking
                Console.WriteLine($"Error loading job details: {ex.Message}");

                TempData["ErrorMsg"]= "Error loading job details. Please try again.";
                return Redirect($"/home/Error/?prj={prj}"); ;
            }






        }











        [HttpPost]
        public async Task<IActionResult> EditJobResult(IFormCollection form/*,JobResult JobObj*/)
        {


            try
            {
                if (form == null || !form.Any())
                    return Json("Invalid form submission.");

                if (!int.TryParse(form["hdLabSampleCount"], out int labSampleCount) ||
                    !int.TryParse(form["hdJobResultCount"], out int jobResultCount))
                {
                    return Json("Invalid counter values. Operation aborted.");
                }

                for (int i = 1; i <= labSampleCount; i++)
                {
                    string labSampleId = form[$"LabSample{i}"];
                    if (string.IsNullOrEmpty(labSampleId))
                        continue;

                    for (int j = 1; j < jobResultCount; j++)
                    {
                        string parameterKey = $"Parameter{i}{j}";
                        string resultKey = $"Result{i}{j}";

                        if (string.IsNullOrEmpty(form[parameterKey]))
                            continue;
                        string? pkeyfrm = form[parameterKey];

                        string[] paramParts = pkeyfrm.Split('-');
                        if (paramParts.Length < 2)
                            continue;

                        string parameterCode = paramParts[1];

                        // Retrieve existing JobResult record
                        var jobResult = (await _unitOfWork.JobResults
                            .FindAsync(p => p.SampleId == labSampleId && p.Parameter == parameterCode))
                            .FirstOrDefault();

                        if (jobResult == null)
                            continue;

                        // Update values
                        jobResult.Result = form[resultKey];
                        jobResult.UpdatedOn = DateTime.UtcNow;
                        jobResult.UpdatedBy = User.Identity?.Name ?? "System";

                        await _unitOfWork.JobResults.UpdateAsync(jobResult);
                    }
                }


                return Json("Modified records successfully.");
            }
            catch (Exception ex)
            {
                // Log the error (use ILogger ideally)
                Console.WriteLine($"Error updating job results: {ex.Message}");
                return Json("An error occurred while updating records. Please try again.");
            }

        }


        [HttpPost]
        public async Task<IActionResult> UploadJobResult(IFormFile fileUpload, IFormCollection form)
        {
            if (fileUpload == null || fileUpload.Length == 0)
                return Json("No file was uploaded.");

            string uploadType = form["UploadType"];
            string projectId = form["hdUploadPrj"];
            string projectName = form["hdPrjName"];
            string userName = User.Identity?.Name ?? "System";
            DateTime currentTime = DateTime.UtcNow;

            try
            {
                // Save uploaded file
                string fileName = await PageHelper.UploadFileAsync(fileUpload, projectName, projectId);

                // Handle job result upload
                if (uploadType == "result")
                {
                    var job = (await _unitOfWork.Jobs
                        .FindAsync(p => p.ProjectId == projectId))
                        .FirstOrDefault();

                    if (job == null)
                        return Json("Job not found. Upload aborted.");

                    if (int.TryParse(form["hdUploadId"], out int jobId))
                        job.JobId = jobId;

                    job.FileName = fileName;
                    job.UpdatedOn = currentTime;
                    job.UpdatedBy = userName;

                    await _unitOfWork.Jobs.UpdateAsync(job);

                    // Log upload record
                    var upload = new Upload
                    {
                        RefId = projectId,
                        Category = uploadType,
                        FileName = fileName,
                        CreatedOn = currentTime,
                        CreatedBy = userName
                    };

                    await _unitOfWork.Uploads.AddAsync(upload);
                }
                else
                {
                    // Handle job certificate upload
                    var upload = new Upload
                    {
                        RefId = projectId,
                        Category = uploadType,
                        FileName = fileName,
                        CreatedOn = currentTime,
                        CreatedBy = userName
                    };

                    await _unitOfWork.Uploads.AddAsync(upload);
                }


                return Json(uploadType == "result"
                    ? "Job result uploaded successfully."
                    : "Job certificate uploaded successfully.");
            }
            catch (Exception ex)
            {
                // Ideally, use ILogger instead of Console
                Console.WriteLine($"Error uploading job result: {ex.Message}");
                return Json($"An error occurred: {ex.Message}");
            }
        }



        #endregion


    }

}


