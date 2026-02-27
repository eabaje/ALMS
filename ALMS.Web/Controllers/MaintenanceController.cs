using ALMS.Core;
using ALMS.Core.Interfaces;
using ALMS.Core.Interfaces.IUnitOfWork;
using ALMS.Core.Models;
using ALMS.Infrastructure.Repository;
using ALMS.Web.DTO;
using ALMS.Infrastructure.Helper;
using System.Drawing.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Npgsql.Internal;
using Stripe;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web;
using System.Xml.Linq;

namespace ALMS.Web.Controllers
{
    [Authorize]
   

    public class MaintenanceController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEmailSender _emailManager;
        private readonly IEmailTemplateService _emailTemplateService;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly IWebHostEnvironment _env;
        private readonly ILogger<MaintenanceController> _logger;

        public MaintenanceController(
            IUnitOfWork unitOfWork,
            IEmailSender emailManager,
            IEmailTemplateService emailTemplateService,
            RoleManager<ApplicationRole> roleManager,
            IWebHostEnvironment env,
            ILogger<MaintenanceController> logger)
        {
            _unitOfWork = unitOfWork;
            _emailManager = emailManager;
            _emailTemplateService = emailTemplateService;
            _roleManager = roleManager;
            _env = env;
            _logger = logger;
        }

        // View: /Maintenance
        public async Task<IActionResult> Index()
        {
            return View();
        }

        // GET: /Maintenance/AddMaintenance
        public async Task<IActionResult> AddMaintenance(string id)
        {
            var assets = await _unitOfWork.Assets.GetAllAsync();

            ViewBag.Dropdown = assets
                .OrderBy(a => a.AssetId)
                .Select(a => new SelectListItem
                {
                    Value = a.AssetId.ToString(),
                    Text = a.AssetName
                })
                .ToList();

            if (string.IsNullOrEmpty(id))
            {
                return View();
            }

            var asset = await _unitOfWork.Assets.GetByIdAsync(Convert.ToInt32(id));
            ViewBag.AssetId = asset?.AssetId;
            ViewBag.GetAssetName = new Func<int, Task<string>>(GetAssetName);

            return View();
        }

        private async Task<string> GetAssetName(int assetId)
        {
            var asset = await _unitOfWork.Assets.GetByIdAsync(assetId);
            return asset?.AssetName ?? string.Empty;
        }

        // GET: /Maintenance/EditMaintenance/{id}
        public async Task<IActionResult> EditMaintenance(string id)
        {
            try
            {
                if (string.IsNullOrEmpty(id))
                    return RedirectToAction(nameof(ViewMaintenance));

                var maintenance = await _unitOfWork.Maintenances.GetByIdAsync(Convert.ToInt32(id));
                var assets = await _unitOfWork.Assets.GetAllAsync();

                ViewBag.Dropdown = assets
                    .OrderBy(a => a.AssetId)
                    .Select(a => new SelectListItem
                    {
                        Value = a.AssetId.ToString(),
                        Text = a.AssetName
                    })
                    .ToList();

                var asset = await _unitOfWork.Assets.GetByIdAsync(Convert.ToInt32(maintenance.AssetId));
                ViewBag.AssetId = asset?.AssetId;
                ViewBag.AssetName = asset?.AssetName;

                var supervisor = !string.IsNullOrEmpty(maintenance.Supervisor)
                    ? await _unitOfWork.Users.FindOneAsync(u => u.Id == maintenance.Supervisor)
                    : null;

                var technician = !string.IsNullOrEmpty(maintenance.Technician)
                    ? await _unitOfWork.Suppliers.FindOneAsync(s => s.SupplierId == Convert.ToInt32(maintenance.Technician))
                    : null;

                ViewBag.Supervisor = supervisor?.FullName ?? "";
                ViewBag.Technician = technician?.SupplierName ?? "";

                return View(maintenance);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error editing maintenance record with ID {Id}", id);
                return View("Error", ex.Message);
            }
        }

        [HttpPost]
        public async Task<JsonResult> AddMaintenance(Maintenance maintenance)
        {
            try
            {
                maintenance.CreatedOn = DateTime.Now;
                maintenance.CreatedBy = User.Identity.Name;

                await _unitOfWork.Maintenances.AddAsync(maintenance);
              //  await _unitOfWork.SaveAsync();

                // Example: Send email notification after maintenance creation
                var emailBody = await _emailTemplateService.RenderTemplateAsync("MaintenanceCreated", maintenance);
                await _emailManager.SendEmailAsync("admin@company.com", "New Maintenance Record Added", emailBody);

                _logger.LogInformation("New maintenance record created successfully by {User}", User.Identity.Name);

                return Json("Added New Entry Successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding maintenance record.");
                return Json($"An error occurred: {ex.Message}");
            }
        }

        [HttpPost]
        public async Task<JsonResult> EditMaintenance(Maintenance maintenance)
        {
            try
            {
                maintenance.UpdatedOn = DateTime.Now;
                maintenance.UpdatedBy = User.Identity.Name;

               await _unitOfWork.Maintenances.UpdateAsync(maintenance);
               // await _unitOfWork.SaveAsync();

                // Send update email
                var emailBody = await _emailTemplateService.RenderTemplateAsync("MaintenanceUpdated", maintenance);
                await _emailManager.SendEmailAsync("admin@company.com", "Maintenance Record Updated", emailBody);

                _logger.LogInformation("Maintenance record {Id} updated successfully.", maintenance.MaintenanceId);

                return Json("Modified Record Successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error editing maintenance record.");
                return Json($"An error occurred: {ex.Message}");
            }
        }

        public async Task<IActionResult> ViewMaintenance()
        {
            var maintenances = (await _unitOfWork.Maintenances.GetAllAsync())
                .OrderByDescending(m => m.MaintenanceId);

            if (!maintenances.Any())
                return View();

            var model = maintenances.Select(async item => new MaintenanceDTO
            {
                MaintenanceId = item.MaintenanceId,
                MaintenanceDate = item.MaintenanceDate,
                MaintenanceNextDate = item.MaintenanceNextDate,
                AssetName = string.IsNullOrEmpty(item.AssetId)
                    ? ""
                    : (await _unitOfWork.Assets.FindAsync(a => a.AssetId == Convert.ToInt32(item.AssetId))).FirstOrDefault()?.AssetName ?? "",
                ActionPoint = item.ActionPoint ?? "",
                ConditionAfter = item.ConditionAfter ?? "",
                ConditionBefore = item.ConditionBefore ?? "",
                Supervisor = string.IsNullOrEmpty(item.Supervisor)
                    ? ""
                    : (await _unitOfWork.Users.FindOneAsync(u => u.Id == item.Supervisor))?.FullName ?? "",
                Technician = string.IsNullOrEmpty(item.Technician)
                    ? ""
                    :(await  _unitOfWork.Suppliers.FindAsync(s => s.SupplierId == Convert.ToInt32(item.Technician))).FirstOrDefault()?.SupplierName ?? "",
                WorkDescription = item.WorkDescription,
                Comment = item.Comment ?? "",
                UpdatedBy = item.UpdatedBy ?? "",
                UpdatedOn = item.UpdatedOn,
                CreatedBy = item.CreatedBy ?? "",
                CreatedOn = item.CreatedOn
            }).ToList();

            return View(model);
        }

        public async Task<IActionResult> GetMaintenance()
        {
            var data = (await _unitOfWork.Maintenances.GetAllAsync())
                .OrderByDescending(p => p.MaintenanceId)
                .ToList();

            if (!data.Any())
                return Json("0");

            return Json(data);
        }

        public async Task<IActionResult> GetMaintenanceByQueryReport(string fromDate, string toDate)
        {
            try
            {
                var data =(await  _unitOfWork.Maintenances.GetAllAsync()).OrderBy(c => c.CreatedOn).AsQueryable();

                if (!string.IsNullOrEmpty(fromDate) && !string.IsNullOrEmpty(toDate))
                {
                    var from = Convert.ToDateTime(fromDate);
                    var to = Convert.ToDateTime(toDate);
                    data = data.Where(p => p.CreatedOn >= from && p.CreatedOn <= to);
                }

                var result = data.ToList();
                return Json(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving maintenance report.");
                return Json($"An error occurred: {ex.Message}");
            }
        }
    }


}