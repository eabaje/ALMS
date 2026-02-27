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
    public class SupplierController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEmailSender _emailManager;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IEmailTemplateService _emailTemplateService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _config;
        private readonly ILogger<SupplierController> _logger;

        public SupplierController(
            IUnitOfWork unitOfWork,
            IEmailSender emailManager,
            IEmailTemplateService emailTemplateService,
            RoleManager<ApplicationRole> roleManager,
            UserManager<ApplicationUser> userManager,
            IWebHostEnvironment env,
            IConfiguration config,
            ILogger<SupplierController> logger)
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

        public async Task<IActionResult> ViewSupplier()
        {
            try
            {
                // Load all suppliers, asset groups, and subgroups efficiently in memory
                var suppliers = await _unitOfWork.Suppliers.GetAllAsync();
                var assetGroups = await _unitOfWork.AssetGroups.GetAllAsync();
                var assetSubGroups = await _unitOfWork.AssetSubGroups.GetAllAsync();

                var data = suppliers
                    .OrderByDescending(p => p.SupplierId)
                    .Select(s =>
                    {
                        var group = assetGroups.FirstOrDefault(g => g.AssetGroupId.ToString() == s.AssetGroupId);
                        var subGroup = assetSubGroups.FirstOrDefault(sg => sg.AssetGroupId.ToString() == s.AssetGroupId);

                        return new SupplierDTO
                        {
                            SupplierId = s.SupplierId,
                            SupplierName = s.SupplierName,
                            SupplierDetail = s.SupplierDetail,
                            AssetGroupId = group?.Category ?? "N/A",
                            Email = s.Email,
                            Catalogue = subGroup?.SubCategory ?? "N/A",
                            Phone = s.Phone ?? s.SupplierDetail,
                            SupplyDate = s.SupplyDate,
                            CreatedOn = s.CreatedOn,
                            CreatedBy = s.CreatedBy,
                            UpdatedOn = s.UpdatedOn,
                            UpdatedBy = s.UpdatedBy
                        };
                    })
                    .ToList();

                return View(data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while viewing suppliers.");
                ViewBag.Message = $"An error occurred: {ex.Message}";
                return View("Error");
            }
        }

        // ✅ Add supplier page
        public async Task<IActionResult> AddSupplier()
        {
            try
            {
                var assetGroups = await _unitOfWork.AssetGroups.GetAllAsync();

                ViewBag.AssetGroupList = assetGroups
                    .OrderBy(g => g.AssetGroupId)
                    .Select(g => new SelectListItem
                    {
                        Value = g.AssetGroupId.ToString(),
                        Text = g.Category
                    })
                    .ToList();

                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading AddSupplier view.");
                ViewBag.Message = $"An error occurred: {ex.Message}";
                return View("Error");
            }
        }

        // ✅ Edit supplier page
        public async Task<IActionResult> EditSupplier(string id)
        {
            try
            {
                if (string.IsNullOrEmpty(id))
                    return RedirectToAction(nameof(ViewSupplier));

                var supplierId = Convert.ToInt32(id);
                var supplier = await _unitOfWork.Suppliers.GetByIdAsync(supplierId);

                if (supplier == null)
                    return NotFound($"Supplier with ID {id} not found.");

                // Load related dropdown data
                var assetGroups = await _unitOfWork.AssetGroups.GetAllAsync();
                var assetSubGroups = await _unitOfWork.AssetSubGroups
                    .FindAsync(sg => sg.AssetGroupId == Int32.Parse(supplier.AssetGroupId));

                ViewBag.AssetGroupList = assetGroups
                    .OrderBy(g => g.AssetGroupId)
                    .Select(g => new SelectListItem
                    {
                        Value = g.AssetGroupId.ToString(),
                        Text = g.Category
                    })
                    .ToList();

                ViewBag.AssetSubGroupList = assetSubGroups
                    .OrderBy(sg => sg.AssetSubGroupId)
                    .Select(sg => new SelectListItem
                    {
                        Value = sg.AssetSubGroupId.ToString(),
                        Text = sg.SubCategory
                    })
                    .ToList();

                ViewBag.Vendor = supplier.SupplierName;

                return View(supplier);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading EditSupplier view for ID {Id}.", id);
                ViewBag.Message = $"An error occurred: {ex.Message}";
                return View("Error");
            }
        }

        [HttpPost]
        public async Task<IActionResult> AddSupplier(Supplier supplier)
        {
            if (supplier == null)
                return Json("❌ Invalid supplier data received.");

            try
            {
                supplier.CreatedOn = DateTime.UtcNow;
                supplier.CreatedBy = User?.Identity?.Name ?? "System";

                await _unitOfWork.Suppliers.AddAsync(supplier);
                await _unitOfWork.SaveChangesAsync();

                _logger.LogInformation("✅ Supplier {SupplierName} added successfully.", supplier.SupplierName);
                return Json("✅ Added new supplier entry successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding supplier {SupplierName}", supplier?.SupplierName);
                return Json($"❌ An error occurred: {ex.Message}");
            }
        }

        // ✅ Edit Supplier
        [HttpPost]
        public async Task<IActionResult> EditSupplier(Supplier supplier)
        {
            if (supplier == null)
                return Json("❌ Invalid supplier data received.");

            try
            {
                supplier.UpdatedOn = DateTime.UtcNow;
                supplier.UpdatedBy = User?.Identity?.Name ?? "System";

                _unitOfWork.Suppliers.Update(supplier);
                await _unitOfWork.SaveChangesAsync();

                _logger.LogInformation("✏️ Supplier {SupplierName} updated successfully.", supplier.SupplierName);
                return Json("✅ Supplier record updated successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error editing supplier {SupplierId}", supplier?.SupplierId);
                return Json($"❌ An error occurred: {ex.Message}");
            }
        }

        // ✅ Get all suppliers (Admin/User view)
        public async Task<IActionResult> GetSupplier()
        {
            try
            {
                var allSuppliers = await _unitOfWork.Suppliers.GetAllAsync();
                IEnumerable<Supplier> result;

                if (UserHelper.IsAdminUser())
                {
                    result = allSuppliers.OrderByDescending(p => p.SupplierId);
                }
                else
                {
                    var currentUser = User?.Identity?.Name;
                    result = allSuppliers
                        .Where(p => p.CreatedBy == currentUser)
                        .OrderByDescending(p => p.SupplierId);
                }

                if (!result.Any())
                    return Json("0");

                return Json(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving suppliers");
                return Json($"❌ An error occurred: {ex.Message}");
            }
        }

        // ✅ Supplier report filter
        public async Task<IActionResult> GetSupplierByQueryReport(string fromDate, string toDate)
        {
            try
            {
                var suppliers = await _unitOfWork.Suppliers.GetAllAsync();
                IEnumerable<Supplier> data = suppliers.OrderBy(c => c.CreatedOn);

                // 📅 Date range filter
                if (DateTime.TryParse(fromDate, out var fromDt) && DateTime.TryParse(toDate, out var toDt))
                {
                    data = data.Where(p => p.CreatedOn >= fromDt && p.CreatedOn <= toDt);
                }
                else if (UserHelper.IsAdminUser())
                {
                    var currentUser = User?.Identity?.Name;
                    data = data.Where(p => p.CreatedBy == UserHelper.GetUserId());
                }
                else
                {
                    data = data.Where(p => p.CreatedOn <= DateTime.UtcNow);
                }

                var result = data.ToList();

                if (!result.Any())
                    return Json("0");

                return Json(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating supplier report from {FromDate} to {ToDate}", fromDate, toDate);
                return Json($"❌ An error occurred: {ex.Message}");
            }
        }

        public async Task<IActionResult> GetSupplierdropdown()
        {

            var allSuppliers = await _unitOfWork.Suppliers.GetAllAsync() ?? null;
          


            return Json(allSuppliers);




        }

        #region  Requisition Section
        //
        // ✅ Add Requisition (View)
        public async Task<IActionResult> AddRequisition()
        {
            try
            {
                var assetGroups = await _unitOfWork.AssetGroups.GetAllAsync();
                var suppliers = await _unitOfWork.Suppliers.GetAllAsync();

                ViewBag.AssetGroupList = assetGroups
                    .OrderBy(n => n.AssetGroupId)
                    .Select(n => new SelectListItem
                    {
                        Value = n.AssetGroupId.ToString(),
                        Text = n.Category
                    })
                    .ToList();

                ViewBag.SupplierList = suppliers
                    .OrderBy(n => n.SupplierId)
                    .Select(n => new SelectListItem
                    {
                        Value = n.SupplierId.ToString(),
                        Text = n.SupplierName
                    })
                    .ToList();

                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading AddRequisition view.");
                ViewBag.ErrorMsg = $"❌ An error occurred: {ex.Message}";
                return View("Error");
            }
        }

        // ✅ View all requisitions
        public async Task<IActionResult> ViewRequisition()
        {
            try
            {
                var purchases = await _unitOfWork.Purchases.GetAllAsync();
                var assets = await _unitOfWork.Assets.GetAllAsync();
                var suppliers = await _unitOfWork.Suppliers.GetAllAsync();

                var data = purchases
                    .OrderByDescending(p => p.PurchaseId)
                    .Select(x =>
                    {
                        var asset = assets.FirstOrDefault(a => a.AssetId.ToString() == x.AssetId);
                        var supplier = suppliers.FirstOrDefault(s => s.SupplierId.ToString() == x.SupplierId);

                        return new SupplierDTO
                        {
                            AssetId = asset?.AssetName ?? "No Asset Item Found",
                            PurchaseDate = x.PurchaseDate,
                            PurchaseId = x.PurchaseId.ToString(),
                            SupplierName = supplier?.SupplierName ?? "No Vendor Found",
                            Description = x.Description,
                            Price = x.Price,
                            LineTotal = x.LineTotal,
                            Qty = x.Qty,
                            CreatedOn = x.CreatedOn,
                            CreatedBy = x.CreatedBy,
                            UpdatedOn = x.UpdatedOn,
                            UpdatedBy = x.UpdatedBy
                        };
                    })
                    .ToList();

                return View(data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading requisition list.");
                TempData["ErrorMsg"] = $"❌ An error occurred: {ex.Message}";
                return RedirectToAction("Error", "Home");
            }
        }

        // ✅ Add Requisition (POST)
        [HttpPost]
        public async Task<IActionResult> AddRequisition(Purchase purchase)
        {
            if (purchase == null)
                return Json("❌ Invalid requisition data.");

            try
            {
                purchase.CreatedOn = DateTime.UtcNow;
                purchase.CreatedBy = UserHelper.GetUserId() ?? "System"; //User?.Identity?.Name

                await _unitOfWork.Purchases.AddAsync(purchase);
               // await _unitOfWork.SaveChangesAsync();

                _logger.LogInformation("✅ Added requisition {PurchaseId} successfully.", purchase.PurchaseId);
                return Json("✅ Added new requisition successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding requisition.");
                return Json($"❌ An error occurred: {ex.Message}");
            }
        }

        // ✅ Edit Requisition (View)
        public async Task<IActionResult> EditRequisition(string id)
        {
            try
            {
                if (string.IsNullOrEmpty(id))
                    return RedirectToAction(nameof(ViewRequisition));

                var purchaseId = int.Parse(id);
                var purchase = await _unitOfWork.Purchases.GetByIdAsync(purchaseId);
                if (purchase == null)
                    return NotFound("❌ Requisition not found.");

                var asset = await _unitOfWork.Assets.GetByIdAsync(int.Parse(purchase.AssetId));
                var assetGroupId = asset?.AssetGroupId ?? 0;
                var assetSubGroupId = asset?.AssetSubGroupId ?? 0;

                var suppliers = await _unitOfWork.Suppliers.GetAllAsync();
                var assetGroups = await _unitOfWork.AssetGroups.GetAllAsync();
                var assetSubGroups = await _unitOfWork.AssetSubGroups.FindAsync(sg => sg.AssetGroupId == assetGroupId);
                var assets = await _unitOfWork.Assets.FindAsync(a => a.AssetSubGroupId == assetSubGroupId);

                var model = new SupplierDTO
                {
                    PurchaseId = purchase.PurchaseId.ToString(),
                    PurchaseDate = purchase.PurchaseDate,
                    AssetGroupId = assetGroupId.ToString(),
                    Catalogue = assetSubGroupId.ToString(),
                    AssetId = purchase.AssetId,
                    SupplierId = int.Parse(purchase.SupplierId),
                    SupplierName = suppliers.FirstOrDefault(s => s.SupplierId.ToString() == purchase.SupplierId)?.SupplierName ?? "Unknown",
                    Description = purchase.Description,
                    Price = purchase.Price,
                    LineTotal = purchase.LineTotal,
                    Qty = purchase.Qty,
                    CreatedOn = purchase.CreatedOn,
                    CreatedBy = purchase.CreatedBy
                };

                ViewBag.AssetList = assets
                    .OrderBy(a => a.AssetName)
                    .Select(a => new SelectListItem
                    {
                        Value = a.AssetId.ToString(),
                        Text = a.AssetName
                    })
                    .ToList();

                ViewBag.AssetGroupList = assetGroups
                    .OrderBy(a => a.AssetGroupId)
                    .Select(a => new SelectListItem
                    {
                        Value = a.AssetGroupId.ToString(),
                        Text = a.Category
                    })
                    .ToList();

                ViewBag.AssetSubGroupList = assetSubGroups
                    .OrderBy(sg => sg.AssetSubGroupId)
                    .Select(sg => new SelectListItem
                    {
                        Value = sg.AssetSubGroupId.ToString(),
                        Text = sg.SubCategory
                    })
                    .ToList();

                ViewBag.SupplierList = suppliers
                    .OrderBy(s => s.SupplierId)
                    .Select(s => new SelectListItem
                    {
                        Value = s.SupplierId.ToString(),
                        Text = s.SupplierName
                    })
                    .ToList();

                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading requisition edit view.");
                return View("Error", ex.Message);
            }
        }

        // ✅ Edit Requisition (POST)
        [HttpPost]
        public async Task<IActionResult> EditRequisition(Purchase purchase)
        {
            if (purchase == null)
                return Json("❌ Invalid requisition data.");

            try
            {
                purchase.UpdatedOn = DateTime.UtcNow;
                purchase.UpdatedBy = User?.Identity?.Name ?? "System";

                _unitOfWork.Purchases.Update(purchase);
                await _unitOfWork.SaveChangesAsync();

                _logger.LogInformation("✏️ Updated requisition {PurchaseId} successfully.", purchase.PurchaseId);
                return Json("✅ Modified record successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating requisition.");
                return Json($"❌ An error occurred: {ex.Message}");
            }
        }
    }






        #endregion


    }







