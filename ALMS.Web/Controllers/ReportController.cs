
using ALMS.Core;
using ALMS.Core.Interfaces;
using ALMS.Core.Interfaces.IUnitOfWork;
using ALMS.Core.Models;
using ALMS.Infrastructure.Helper;
using ALMS.Infrastructure.Repository;
using ALMS.Web.DTO;
using DinkToPdf;
using DinkToPdf.Contracts;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Npgsql.Internal;
//using Rotativa;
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
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Xml.Linq;

namespace ALMS.Web.Controllers
{
    [Authorize]
  //  [Authorize(Roles = "SystemAdmin,LabAdmin,Report")]
    public class ReportController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEmailSender _emailManager;
        private readonly IEmailTemplateService _emailTemplateService;
        private readonly IConverter _pdfConverter;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly IWebHostEnvironment _env;
        private readonly ILogger<ReportController> _logger;
       

        public ReportController(
            IUnitOfWork unitOfWork,
            IEmailSender emailManager,
            IEmailTemplateService emailTemplateService,
            IConverter pdfConverter,
            RoleManager<ApplicationRole> roleManager,
            IWebHostEnvironment env,
            ILogger<ReportController> logger)
        {
            _unitOfWork = unitOfWork;
            _emailManager = emailManager;
            _emailTemplateService = emailTemplateService;
            _pdfConverter = pdfConverter;
            _roleManager = roleManager;
            _env = env;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            return View();
        }

        // ✅ 1. Get column names from a PostgreSQL table
        [HttpGet]
        public async Task<JsonResult> GetTableColumnName(string tbl)
        {
            if (string.IsNullOrWhiteSpace(tbl))
                return Json(new { error = "Invalid table name." });

            try
            {
                var query = @"
                SELECT column_name 
                FROM information_schema.columns 
                WHERE table_name = @p0;";

                var columnNames = await _unitOfWork.ExecuteSqlQueryAsync<string>(query, tbl);
                return Json(columnNames);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving column names for table {Table}", tbl);
                return Json(new { error = "Failed to load columns." });
            }
        }

        // ✅ 2. Get columns with display names
        [HttpGet]
        public async Task<IActionResult> GetTableColumn(string tbl, string modelName)
        {
            if (string.IsNullOrWhiteSpace(tbl) || string.IsNullOrWhiteSpace(modelName))
                return Json(new { error = "Invalid parameters." });

            try
            {
                var query = @"
                SELECT column_name 
                FROM information_schema.columns 
                WHERE table_name = @p0;";

                var columns = await _unitOfWork.ExecuteSqlQueryAsync<string>(query, tbl);

                var formattedColumns = columns
                    .Select(t => $"{DynamicListSQL.getDisplayName(modelName, t)},{t}")
                    .ToList();

                return Json(formattedColumns);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving table column display names for {Table}", tbl);
                return Json(new { error = "Failed to load column display names." });
            }
        }

        // ✅ 3. Get all user tables in PostgreSQL
        [HttpGet]
        public async Task<IActionResult> GetTable()
        {
            try
            {
                var query = @"
                SELECT table_name 
                FROM information_schema.tables 
                WHERE table_schema = 'public' 
                  AND table_type = 'BASE TABLE';";

                var tableNames = await _unitOfWork.ExecuteSqlQueryAsync<string>(query);

                var tableList = tableNames
                    .Select(e => new TableDTO
                    {
                        TableId = e.Trim(),
                        TableName = e
                    })
                    .ToList();

                return Json(tableList);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving database tables.");
                return Json(new { error = "Failed to load tables." });
            }

           
        }
 #region Report Creation
            [HttpGet]
        public async Task<IActionResult> ReportToPdfAsync(object reportData)
        {
            //var reportData = new List<dynamic>
            //{
            //    new { Id = 1, Name = "Sample A", Value = 123 },
            //    new { Id = 2, Name = "Sample B", Value = 456 }
            //};

            // ✅ Call the static helper here
            string htmlContent = await RazorViewRenderer.RenderPartialViewToStringAsync(
                this, "~/Views/Report/_ReportToPDF.cshtml", reportData);

            var pdfDoc = new HtmlToPdfDocument()
            {
                GlobalSettings = {
                    ColorMode = ColorMode.Color,
                    Orientation = Orientation.Portrait,
                    PaperSize = PaperKind.A4,
                    DocumentTitle = "Sample Report"
                },
                Objects = {
                    new ObjectSettings()
                    {
                        HtmlContent = htmlContent,
                        WebSettings = { DefaultEncoding = "utf-8", LoadImages = true },
                        HeaderSettings = { FontSize = 9, Right = "Page [page] of [toPage]", Line = true },
                        FooterSettings = { FontSize = 9, Center = "Generated on: [date] [time]" }
                    }
                }
            };

            byte[] pdf = _pdfConverter.Convert(pdfDoc);
            return File(pdf, "application/pdf", $"Report_{DateTime.Now:yyyyMMddHHmmss}.pdf");
        }
    

     



        public static async Task<object> CreateReportPDFAsync(
               
                string title,
                string tbl,
                string fieldVar,
                string dateField,
                string fromDate,
                string toDate,
                string filterVar,
                string orderByVar,
                string orderType,
                bool list)
        {
            var sql = $@"
            SELECT {fieldVar}
            FROM {tbl}
            WHERE {dateField} BETWEEN @FromDate AND @ToDate
            ORDER BY {orderByVar} {orderType}";

            var parameters = new Dictionary<string, object>
        {
            { "@FromDate", fromDate },
            { "@ToDate", toDate }
        };

            var dt = await DynamicListSQL.ExecuteDataTableAsync(sql, parameters);

            // Convert DataTable to a ViewModel or anonymous object
            return new
            {
                Title = $"{title} Report",
                From = fromDate,
                To = toDate,
                Records = dt
            };
        }


        public JsonResult CreateReport(string item, string tbl, string FieldVar, string datefield,
            string FromDate, string ToDate, string FilterVar, string OrderByVar, string OrderType, bool list = false)
        {
            try
            {
                var sql = BuildDynamicSQL(tbl, FieldVar, datefield, FromDate, ToDate, FilterVar, OrderByVar, OrderType);
                return Json(DynamicListSQL.RunSqlToDatatableAsync(sql));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating report for table {Table}", tbl);
                return Json(new { error = ex.Message });
            }
        }

        public async Task<List<dynamic>> CreateReportPDF(string item, string tbl, string FieldVar, string datefield,
            string FromDate, string ToDate, string FilterVar, string OrderByVar, string OrderType, bool list = false)
        {
            try
            {
                var sql = BuildDynamicSQL(tbl, FieldVar, datefield, FromDate, ToDate, FilterVar, OrderByVar, OrderType);
                return (await DynamicListSQL.ExecuteDynamicListAsync(sql, null)).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating report PDF for {Table}", tbl);
                return new List<dynamic>();
            }
        }

        private string BuildDynamicSQL(string tbl, string FieldVar, string datefield,
            string FromDate, string ToDate, string FilterVar, string OrderByVar, string OrderType)
        {
            var sql = !string.IsNullOrEmpty(FieldVar)
                ? $"SELECT {FieldVar} FROM {tbl}"
                : $"SELECT * FROM {tbl}";

            if (!string.IsNullOrEmpty(FromDate) && !string.IsNullOrEmpty(ToDate) && !string.IsNullOrEmpty(datefield))
            {
                sql += $" WHERE {datefield} >= '{FromDate}' AND {datefield} <= '{ToDate}'";
            }

            if (!string.IsNullOrEmpty(FilterVar))
                sql += $" AND {FilterVar}";

            if (!string.IsNullOrEmpty(OrderByVar))
                sql += $" ORDER BY {OrderByVar} {OrderType}";

            return sql;
        }

        #endregion

        #region Job Certificate / Results

        public async Task<IActionResult> Certificate()
        {
            try
            {
                // 🎯 CASE 1 — CLIENT / GUEST
                if (User.IsInRole("Customer"))
                {
                    var currentUser = User.Identity?.Name;
                    if (string.IsNullOrEmpty(currentUser))
                        return Unauthorized();

                    var client = (await _unitOfWork.Users
                        .FindAsync(n => n.Email == currentUser))
                        .FirstOrDefault();

                    if (client == null)
                    {
                        ViewBag.ClientName = "No listing for user.";
                        return View();
                    }

                    var coCs = await _unitOfWork.CoCs
                        .FindAsync(c => c.ClientId == client.Id.ToString());

                    if (!coCs.Any())
                    {
                        ViewBag.ClientName = client.FullName;
                        return View();
                    }

                    var result = new List<CustodyDTO>();

                    foreach (var coc in coCs.OrderByDescending(c => c.CoCId))
                    {
                        var uploads = await _unitOfWork.Uploads
                            .FindAsync(p => p.RefId == coc.RefID && p.Category == "certificate");

                        if (!uploads.Any()) continue;

                        var job = (await _unitOfWork.Jobs
                            .FindAsync(p => p.ProjectId == coc.RefID))
                            .OrderByDescending(j => j.JobId)
                            .FirstOrDefault();

                        var projectManager = await PageHelper.GetEmployeeNameAsync(coc.ProjectManager);
                        var sampleReceiver = await PageHelper.GetEmployeeNameAsync(coc.SampleRecievedBy);
                        var clientName = await PageHelper.GetClientNameAsync(coc.ClientId);

                        result.Add(new CustodyDTO
                        {
                            CoCId = coc.CoCId,
                            ProjectDate = coc.ProjectDate,
                            ProjectTitle = coc.ProjectTitle ?? "No Project Title",
                            RefID = coc.RefID ?? "",
                            ProjectId = coc.ProjectId ?? "",
                            ProjectManager = projectManager,
                            ClientName = clientName,
                            SampleRecievedBy = sampleReceiver,
                            Job = job,
                            Upload = uploads.ToList()
                        });
                    }

                    ViewBag.ClientName = client.ContactName;
                    return View(result);
                }

                // 🎯 CASE 2 — LAB WORKER
                else if (User.IsInRole("LabTech"))
                {
                    var user = (await _unitOfWork.Users
                        .FindAsync(n => n.Email == User.Identity.Name))
                        .FirstOrDefault();

                    if (user == null)
                        return Unauthorized();

                    var jobs = await _unitOfWork.Jobs
                        .FindAsync(j => j.AssignedTo == user.Id);

                    if (!jobs.Any())
                        return View();

                    var model = new List<CustodyDTO>();

                    foreach (var job in jobs.OrderByDescending(j => j.JobId))
                    {
                        var project = (await _unitOfWork.CoCs
                            .FindAsync(c => c.RefID == job.ProjectId))
                            .FirstOrDefault();

                        var upload = await _unitOfWork.Uploads
                            .FindAsync(u => u.RefId == job.ProjectId && u.Category == "certificate");

                        model.Add(new CustodyDTO
                        {
                            ProjectTitle = project?.ProjectTitle ?? "",
                            RefID = job.ProjectId ?? "",
                            ProjectId = job.ProjectId ?? "",
                            Upload = upload.ToList(),
                            Job = job
                        });
                    }

                    ViewBag.ClientName = user.FullName;
                    return View(model);
                }

                // 🎯 CASE 3 — ADMIN ROLES
                else if (UserHelper.IsAdminUser())
                {
                    var jobs = (await _unitOfWork.Jobs.GetAllAsync())
                        .OrderByDescending(j => j.JobId)
                        .ToList();

                    if (!jobs.Any())
                    {
                        ViewBag.ClientName = "No listing found.";
                        return View();
                    }

                    var model = new List<CustodyDTO>();

                    foreach (var job in jobs)
                    {
                        var upload = await _unitOfWork.Uploads
                            .FindAsync(u => u.RefId == job.ProjectId && u.Category == "certificate");

                        if (!upload.Any()) continue;

                        var project = (await _unitOfWork.CoCs
                            .FindAsync(c => c.RefID == job.ProjectId))
                            .FirstOrDefault();

                        model.Add(new CustodyDTO
                        {
                            ProjectTitle = project?.ProjectTitle ?? "",
                            RefID = job.ProjectId ?? "",
                            ProjectId = job.ProjectId ?? "",
                            Upload = upload.ToList(),
                            Job = job
                        });
                    }

                    ViewBag.ClientName = "";
                    return View(model);
                }

                // ❌ DEFAULT CASE
                return View();
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "❌ Error loading Certificate view");
                ViewBag.Error = "An unexpected error occurred while loading certificates.";
                TempData["Error"]= $"An unexpected error occurred while loading certificates:{ex.Message}";
               // return View("/Home/Error");
                return RedirectToAction("Error", "Home");
            }
        }

        public async Task<IActionResult> JobResult()
        {
            try
            {
                // 🎯 CASE 1 — CLIENT / GUEST USER
                if (User.IsInRole("Customer"))
                {
                    var currentUserEmail = User.Identity?.Name;
                    if (string.IsNullOrEmpty(currentUserEmail))
                        return Unauthorized();

                    // Get client by email
                    var client = (await _unitOfWork.Customers
                        .FindAsync(c => c.Email == currentUserEmail))
                        .FirstOrDefault();

                    if (client == null)
                    {
                        ViewBag.ClientName = "No listing for user.";
                        return View();
                    }

                    var clientId = client.CustomerId.ToString();

                    // Get CoCs for this client
                    var coCs = await _unitOfWork.CoCs
                        .FindAsync(c => c.ClientId == clientId);

                    if (!coCs.Any())
                    {
                        ViewBag.ClientName = client.ContactName;
                        return View();
                    }

                    var model = new List<CustodyDTO>();

                    foreach (var coc in coCs.OrderByDescending(c => c.CoCId))
                    {
                        var uploads = await _unitOfWork.Uploads
                            .FindAsync(p => p.RefId == coc.RefID && p.Category == "result");

                        if (!uploads.Any()) continue;

                        var job = (await _unitOfWork.Jobs
                            .FindAsync(p => p.ProjectId == coc.RefID))
                            .OrderByDescending(j => j.JobId)
                            .FirstOrDefault();

                        var projectManager = await PageHelper.GetEmployeeNameAsync(coc.ProjectManager);
                        var sampleReceiver = await PageHelper.GetEmployeeNameAsync(coc.SampleRecievedBy);
                        var clientName = await PageHelper.GetClientNameAsync(coc.ClientId);

                        model.Add(new CustodyDTO
                        {

                           

                            CoCId = coc.CoCId,
                            ProjectDate = coc.ProjectDate,
                            ProjectTitle = coc.ProjectTitle ?? "No Project Title",
                            RefID = coc.RefID ?? "",
                            ProjectId = coc.ProjectId ?? "",
                            ProjectManager = projectManager,
                            ClientName = clientName,
                            SampleRecievedBy = sampleReceiver,
                            Job = job,
                            Upload = uploads.ToList()
                        });
                    }

                    ViewBag.ClientName = client.ContactName;
                    return View(model);
                }

                // 🎯 CASE 2 — LAB WORKER
                else if (User.IsInRole("LabTech"))
                {
                    var user = (await _unitOfWork.Users
                        .FindAsync(u => u.Email == User.Identity.Name))
                        .FirstOrDefault();

                    if (user == null)
                        return Unauthorized();

                    var jobs = await _unitOfWork.Jobs
                        .FindAsync(j => j.AssignedTo == user.Id);

                    if (!jobs.Any())
                        return View();

                    var model = new List<CustodyDTO>();

                    foreach (var job in jobs.OrderByDescending(j => j.JobId))
                    {
                        var project = (await _unitOfWork.CoCs
                            .FindAsync(c => c.RefID == job.ProjectId))
                            .FirstOrDefault();

                        var upload = await _unitOfWork.Uploads
                            .FindAsync(u => u.RefId == job.ProjectId && u.Category == "result");

                        model.Add(new CustodyDTO
                        {
                            ProjectTitle = project?.ProjectTitle ?? "",
                            RefID = job.ProjectId ?? "",
                            ProjectId = job.ProjectId ?? "",
                            Job = job,
                            Upload = upload.ToList()
                        });
                    }

                    ViewBag.ClientName = user.FullName;
                    return View(model);
                }

                // 🎯 CASE 3 — ADMIN ROLES
                else if (UserHelper.IsAdminUser())
                {
                    var jobs = (await _unitOfWork.Jobs.GetAllAsync())
                        .OrderByDescending(j => j.JobId)
                        .ToList();

                    if (!jobs.Any())
                    {
                        ViewBag.ClientName = "No listing for user.";
                        return View();
                    }

                    var model = new List<CustodyDTO>();

                    foreach (var job in jobs)
                    {
                        var uploads = await _unitOfWork.Uploads
                            .FindAsync(u => u.RefId == job.ProjectId && u.Category == "result");

                        if (!uploads.Any()) continue;

                        var project = (await _unitOfWork.CoCs
                            .FindAsync(c => c.RefID == job.ProjectId))
                            .FirstOrDefault();

                        model.Add(new CustodyDTO
                        {
                            ProjectTitle = project?.ProjectTitle ?? "",
                            RefID = job.ProjectId ?? "",
                            ProjectId = job.ProjectId ?? "",
                            Job = job
                           
                        });
                    }

                    ViewBag.ClientName = "";
                    return View(model);
                }

                // 🚫 DEFAULT: No valid role
                return View();
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "❌ Error loading JobResult view");
                ViewBag.Error = "An error occurred while loading job results.";
                return View("Error");
            }
        }
        public async Task<IActionResult> JobResult1()
        {
            try
            {
                if (User.IsInRole("Customer"))
                {
                    var client = await _unitOfWork.Users
                        .FindOneAsync(c => c.Email == User.Identity.Name);

                    if (client == null)
                    {
                        ViewBag.ClientName = "No Listing for user";
                        return View();
                    }

                    var coCs = (await _unitOfWork.CoCs
                        .FindAsync(c => c.ClientId == client.Id.ToString()))
                        .OrderByDescending(c => c.CoCId)
                        .ToList();

                    foreach (var coC in coCs)
                    {
                        var uploads = await _unitOfWork.Uploads
                            .FindAsync(u => u.RefId == coC.RefID && u.Category == "result");

                        if (uploads.Any())
                        {
                            var model = new List<CustodyDTO>
                            {
                                new CustodyDTO
                                {
                                    CoCId = coC.CoCId,
                                    ProjectDate = coC.ProjectDate,
                                    ProjectTitle = coC.ProjectTitle ?? "No Project Title",
                                    RefID = coC.RefID,
                                    ProjectId = coC.ProjectId,
                                    ProjectManager = await GetEmployeeName(coC.ProjectManager),
                                    ClientName = client.ContactName,
                                    SampleRecievedBy = await GetEmployeeName(coC.SampleRecievedBy),
                                    Upload = uploads.ToList(),
                                    Job = (await _unitOfWork.Jobs.FindAsync(j => j.ProjectId == coC.RefID))
                                        .OrderByDescending(j => j.JobId)
                                        .FirstOrDefault()
                                }
                            };

                            ViewBag.ClientName = client.ContactName;
                            return View(model);
                        }
                    }

                    return View();
                }

                // Similar refactoring can be applied to LabWorker and Admin sections
                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading JobResult view");
                return View("Error", ex.Message);
            }
        }


        public async Task<IActionResult> FileArchive()
        {
            try
            {
                // Fetch all uploads asynchronously and order by descending UploadId
                var uploads = await _unitOfWork.Uploads
                    .GetAllAsync(orderBy: q => q.OrderByDescending(p => p.UploadId));

                var model = new List<UploadDTO>();

                // Step 2: Sequential async loop (safe for EF)
                foreach (var p in uploads)
                {
                    var createdByName = await PageHelper.GetEmployeeNameAsync(p.CreatedBy);
                    var updatedByName = await PageHelper.GetEmployeeNameAsync(p.UpdatedBy);

                    // Map to DTO

                    model.Add(new UploadDTO
                    {
                        UploadId = p.UploadId,
                        Category = p.Category,
                        RefId = p.RefId,
                        Directory = p.Directory,
                        FileName = p.FileName,
                        Comment = p.Comment,
                        CreatedBy = createdByName,
                        CreatedOn = p.CreatedOn,
                        UpdatedBy = updatedByName,
                        UpdatedOn = p.UpdatedOn
                    });

                }

                // Assign reusable helper function
                ViewBag.getProjectTitle = new Func<string, Task<string>>(PageHelper.GetProjectTitleAsync);

                // Return view with data
                return View(model);
            }
            catch (Exception ex)
            {
                // Handle or log errors gracefully
                _logger?.LogError(ex, "❌ Error loading File Archive.");
                ViewBag.ErrorMessage = "An error occurred while loading file archive data.";
                return View(new List<UploadDTO>());
            }
        }









        private async Task<string> GetEmployeeName(string employeeId)
        {
            if (string.IsNullOrEmpty(employeeId))
                return "";

            var employee = await _unitOfWork.Users.FindOneAsync(u => u.Id == employeeId);
            return employee?.FullName ?? "";
        }

        #endregion

        #region Upload Helpers

        private async Task<List<Upload>> GetUploadCategoryAsync(string refId, string fileCategory)
        {
            if (string.IsNullOrEmpty(refId))
                return new List<Upload>();

            return (await _unitOfWork.Uploads
                .FindAsync(x => x.RefId == refId && x.Category == fileCategory && x.FileName != null))
                .ToList();
        }

        private async Task<string> GetProjectTitleAsync(string refId)
        {
            var coC = await _unitOfWork.CoCs.FindOneAsync(x => x.RefID == refId);
            return coC?.ProjectTitle ?? "";
        }

        private async Task<bool> CheckUploadCategoryAsync(string refId, string fileCategory)
        {
            var upload = await _unitOfWork.Uploads
                .FindOneAsync(x => x.RefId == refId && x.Category == fileCategory && x.FileName != null);

            if (upload == null)
                return false;

            var folderPath = Path.Combine(_env.WebRootPath, "Uploads", PageHelper.RemoveWhitespace(upload.FileName));
            return System.IO.File.Exists(folderPath);
        }

        #endregion
    }
}