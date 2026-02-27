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
    public class IncidentController : Controller
    {

        private readonly IEmailSender _emailManager;
        private readonly ILogger<IncidentController> _logger;
        private readonly IUnitOfWork _unitOfWork;
        private readonly RoleManager<ApplicationRole> _roleManager;



        public IncidentController(

            IEmailSender emailManager,
            IUnitOfWork unitOfWork,
             RoleManager<ApplicationRole> roleManager,
             ILogger<IncidentController> logger)
        {

            _emailManager = emailManager;
            _unitOfWork = unitOfWork;
            _roleManager = roleManager;

            _logger = logger;
        }




        // You can safely access the username only inside actions
        private string? _username => User?.FindFirstValue(ClaimTypes.Name);

        // GET: Incident
        public async Task<IActionResult> AddIncident(string id)
        {
            try
            {
                if (string.IsNullOrEmpty(id)) return Redirect("/Incident/ViewIncident");

         
                ViewBag.AssetName =  _unitOfWork.Assets.GetByIdAsync(Int32.Parse(id)).Result.AssetName ?? string.Empty;
               ViewBag.BatchNo = _unitOfWork.Assets.GetByIdAsync(Int32.Parse(id)).Result.BatchNo ?? string.Empty;
           
            
            }
            catch (Exception e)
            {

             //   return "An Error occurred: "+ e.Message;
                return View();
            }
          


            return View();
        }
        public async Task<IActionResult> ViewIncident()
        {
              var incidents = await _unitOfWork.Incidents
                        .GetAllAsync(
                      //  includeProperties: "Asset.AssetGroup",
                   // orderBy: q => q.OrderByDescending(j => j.Id)
              );

            if (incidents == null)
            {
                _logger.LogWarning("No incidents found in database.");
                return View(new List<IncidentDTO>());
            }

            var data = incidents.OrderByDescending(p=>p.Id).Select(x => new IncidentDTO
            {
                AssetId = x.Asset?.AssetGroup?.Category ?? "Unknown",
                IncidentId = x.IncidentId,
                ItemName = x.ItemName ?? string.Empty,
                IncidentType = Enum.GetName(typeof(IncidentType), int.TryParse(x.IncidentType, out var type) ? type : 0) ?? "Unknown",
                Qty = x.Qty,
                IncidentDate = x.IncidentDate,
                Status = x.Status,
                Comment = x.Comment
            }).ToList();

            return View(data);

        }
        public async Task<IActionResult> EditIncident(string id)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(id))
                    return RedirectToAction("ViewIncident", "Incident");

                if (!int.TryParse(id, out var queryId))
                    return RedirectToAction("ViewIncident", "Incident");

                var data = await _unitOfWork.Incidents.FindOneAsync(i => i.Id == queryId);

                if (data == null)
                    return NotFound();

                return View(data);
            }
            catch (Exception e)
            {

                return Json("An Error occurred: " + e.Message);
            }

        }

        [HttpPost]
        public async Task<IActionResult> AddIncident(Incident IncidentObj)
        {
            try
            {
                IncidentObj.CreatedOn = DateTime.UtcNow;
                IncidentObj.CreatedBy = _username;

                // Assuming IncidentDate should remain unchanged if already set
                IncidentObj.IncidentDate ??= DateTime.UtcNow;

                // Use async method for data persistence
                await _unitOfWork.Incidents.AddAsync(IncidentObj);
               // await _unitOfWork.SaveAsync();

                return Json(new { message = "Added new entry successfully" });


            }
            catch (Exception e)
            {

                return Json("An Error occurred: "+  e.Message);
            }

        }


        //Edit Function
        [HttpPost]
        public async Task<IActionResult> EditIncident(Incident IncidentObj)
        {
            try
            {

                IncidentObj.CreatedOn = DateTime.UtcNow;
                IncidentObj.CreatedBy = _username;

                // Assuming IncidentDate should remain unchanged if already set
                IncidentObj.IncidentDate ??= DateTime.UtcNow;

                // Use async method for data persistence
                await _unitOfWork.Incidents.UpdateAsync(IncidentObj);
                // await _unitOfWork.SaveAsync();

                return Json(new { message = "Added new entry successfully" });


            }
            catch (Exception e)
            {

                return Json("An Error occurred: "+ e.Message);
            }

        }


        //Geta all records function
        public async Task<IActionResult> GetIncident()
        {

            IEnumerable<Incident> data;

            if (UserHelper.IsAdminUser())
            {
                data = await _unitOfWork.Incidents.GetAllAsync(
                    orderBy: q => q.OrderByDescending(j => j.Id)
                );
            }
            else
            {
                data = await _unitOfWork.Incidents.GetAllAsync(
                     p => p.CreatedBy == _username,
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
        public async Task<IActionResult> GetIncidentByQueryReport(string fromDate, string toDate)
        {

            try
            {
                var data = await _unitOfWork.Incidents.GetAllAsync();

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