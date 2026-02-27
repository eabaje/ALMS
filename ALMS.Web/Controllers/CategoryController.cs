using ALMS.Core;
using ALMS.Core.Interfaces;
using ALMS.Core.Interfaces.IUnitOfWork;
using ALMS.Core.Models;
using ALMS.Infrastructure.Helper;
using ALMS.Infrastructure.Repository;
using ALMS.Web.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
namespace ALMS.Web.Controllers
{
    [Authorize]
    public class CategoryController : Controller
    {

        private readonly IEmailSender _emailManager;
        private readonly ILogger<CategoryController> _logger;
        private readonly IUnitOfWork _unitOfWork;

        public CategoryController(

            IEmailSender emailManager,
            IUnitOfWork unitOfWork,
            ILogger<CategoryController> logger)
        {

            _emailManager = emailManager;
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

       

        public async Task<IActionResult> Index()
        {
            return View();
        }

        // Create AssetGroup List









        //Add Category





        //Edit AssetGroup Category




        #region  Asset Sub Group / Sub Category logic


        public async Task<IActionResult> ViewSubCategory()
        {
            var assetSubGroups = await _unitOfWork.AssetSubGroups.GetAllAsync();
            var assetGroups = await _unitOfWork.AssetGroups.GetAllAsync();

            var assetGroupLookup = assetGroups.ToDictionary(g => g.AssetGroupId, g => g.Category);

            var data = new List<AssetGroupDTO>();

            foreach (var subGroup in assetSubGroups)
            {
                // Safe sequential calls
                var createdByName = await PageHelper.GetEmployeeNameAsync(subGroup.CreatedBy);
                var updatedByName = await PageHelper.GetEmployeeNameAsync(subGroup.UpdatedBy);

                assetGroupLookup.TryGetValue(subGroup.AssetGroupId, out var groupName);

                data.Add(new AssetGroupDTO
                {
                    AssetGroupId = subGroup.AssetGroupId,
                    AssetSubGroupId = subGroup.AssetSubGroupId,
                    AssetGroupName = groupName ?? "Unknown Group",
                    AssetSubGroupName = subGroup.SubCategory,
                    CreatedBy = createdByName ?? "System",
                    CreatedOn = subGroup.CreatedOn,
                    UpdatedBy = updatedByName ?? "System",
                    UpdatedOn = subGroup.UpdatedOn
                });
            }

            return View(data.OrderBy(x => x.AssetGroupName).ThenBy(x => x.AssetSubGroupName));
        }


        public async Task<IActionResult> AddSubCategory()
        {


            var assetGroups = await _unitOfWork.AssetGroups.GetAllAsync();

            IEnumerable<SelectListItem> liCat = assetGroups.Select(c => new SelectListItem
            {
                Value = c.AssetGroupId.ToString(),
                Text = c.Category
            });


            //var products = repo.All.AsEnumerable().ToSelectListItems(search.SelectedProductId);
            //search.ProductItems = new SelectList(products, "Value", "Text");
            ViewBag.Dropdown = liCat;
            return View();
        }


       



        [HttpPost]
        public async Task<IActionResult> AddSubCategory(AssetSubGroup AssetSubGroupObj)
        {
            try
            {
                var data =  await _unitOfWork.AssetSubGroups.FindAsync(p => p.SubCategory == AssetSubGroupObj.SubCategory && p.AssetGroupId == AssetSubGroupObj.AssetGroupId);
              

                if (data.Any()) return Json("Sub Category Name already taken ");

                AssetSubGroupObj.CreatedOn = DateTime.Now;
                AssetSubGroupObj.CreatedBy = UserHelper.GetUserId();
                _unitOfWork.AssetSubGroups.AddAsync(AssetSubGroupObj);
                _unitOfWork.SaveChangesAsync();



                return Json("Added New  Entry Successfully");


            }
            catch (Exception e)
            {

                return Json("An Error occurred: "  + e.Message);
            }

        }
        //Edit Function


        public async Task<IActionResult> EditSubCategory(string id)

        {
           
           if (string.IsNullOrEmpty(id))  return Redirect("/Category/ViewSubCategory"); 
           
            var queryid = Convert.ToInt32(id);


            var data = _unitOfWork.AssetSubGroups.GetByIdAsync(queryid).Result;



            var entityCategory = _unitOfWork.AssetGroups.FindAsync(p => p.AssetGroupId == data.AssetGroupId).Result. ToList() ?? null; ;

            List<SelectListItem> AssetGroup = entityCategory
                   .OrderBy(n => n.AssetGroupId)
                       .Select(n =>
                       new SelectListItem
                       {
                           Value = n.AssetGroupId.ToString(),
                           Text = n.Category
                       }).ToList();




            ViewBag.AssetGroupList = AssetGroup;


            return View(data);
        }

        [HttpPost]
        public JsonResult EditAssetSubGroup(AssetSubGroup AssetSubGroupObj)
        {
            try
            {
                var data = _unitOfWork.AssetSubGroups.FindAsync(p => p.SubCategory == AssetSubGroupObj.SubCategory).Result.ToList();

                if (data.Any()) return Json("Sub Category Name already taken");

                AssetSubGroupObj.UpdatedOn = DateTime.Now;
                AssetSubGroupObj.UpdatedBy = UserHelper.GetUserId();
                _unitOfWork.AssetSubGroups.Update(AssetSubGroupObj);
                _unitOfWork.SaveChangesAsync();


                return Json("Modified Record Successfully");


            }
            catch (Exception e)
            {

                return Json("An Error occurred: "+ e.Message);
            }

        }


        //Geta all records function
        public JsonResult GetAssetSubGroup()
        {

            if (UserHelper.IsAdminUser())
            {
                var data = _unitOfWork.AssetSubGroups.GetAllAsync().Result.OrderByDescending(p => p.Id).ToList();;

                if (!data.Any())
                {
                    return Json("0");

                }
                else
                {
                    return Json(data);

                    // use the found application
                }

            }
            else
            {
                // User.Identity.Name
                var data = _unitOfWork.AssetSubGroups.GetAllAsync().Result.OrderByDescending(p => p.Id).FirstOrDefault() ?? null;
                //user => user.userID == User.Identity.GetUserId()
                if (data == null)
                {
                    return Json("0");

                }
                else
                {
                    return Json(data);

                    // use the found application
                }
            }
        }


        //Get records for reporting purposes 
        public JsonResult GetAssetSubGroupByQueryReport(string fromDate, string toDate)
        {

            try
            {
                var data = _unitOfWork.Assets.GetAllAsync().Result.ToList();



                if (!String.IsNullOrEmpty(fromDate) && !String.IsNullOrEmpty(toDate))
                {
                    DateTime fromdate = Convert.ToDateTime(fromDate);
                    DateTime todate = Convert.ToDateTime(toDate);
                    data = data.OrderByDescending(p => p.CreatedOn).Where(p => (p.CreatedOn > fromdate && p.CreatedOn < todate)).ToList();
                }
                else if (UserHelper.IsAdminUser())
                {

                    data = data.OrderByDescending(p => p.CreatedOn).Where(p => p.CreatedBy == UserHelper.GetUserId()).ToList();
                }
                else
                {
                    data = data.Where(p => (p.CreatedOn < DateTime.Now)).ToList();



                }

                var dataResult = data.ToList();


                return Json(dataResult);

            }
            catch (Exception e)
            {

                return Json("An Error occurred: " + e.Message);
            }

        }



 

        #endregion




        #region Asset Group 


        public async Task<IActionResult> AddCategory()
        {
            return View();
        }
        public async Task<IActionResult> ViewCategory()
        {
            // Step 1: Get all asset groups from the repository
            var assetGroups = await _unitOfWork.AssetGroups.GetAllAsync();

            // Step 2: Project into DTOs
            var dtoList = new List<AssetGroupDTO>();

            foreach (var x in assetGroups)
            {
                var createdByName = await PageHelper.GetEmployeeNameAsync(x.CreatedBy);
                var updatedByName = await PageHelper.GetEmployeeNameAsync(x.UpdatedBy);

                dtoList.Add(new AssetGroupDTO
                {
                    AssetGroupId = x.AssetGroupId,
                    AssetGroupName = x.Category,
                    Category = x.Category,
                    AssetDescription = x.Description,
                    UnitMeasure = string.IsNullOrEmpty(x.UnitMeasure)
                        ? ""
                        : Enum.GetName(typeof(UnitType), int.Parse(x.UnitMeasure)),
                    CreatedOn = x.CreatedOn,
                    CreatedBy = createdByName,
                    UpdatedBy = updatedByName,
                    UpdatedOn = x.UpdatedOn
                });
            }

            // Step 3: Return DTO list to the view
            return View(dtoList);
        }



        private string GetUnitMeasure(string UnitMeasure)
        {

            var RoleStr = string.Empty;
            if (!string.IsNullOrEmpty(UnitMeasure))
            {
                
               
               RoleStr = Enum.GetName(typeof(UnitType), UnitMeasure) ;

                   
            }
            return RoleStr;
        }






       





        [HttpPost]
        public JsonResult AddCategory(AssetGroup AssetGroupObj)
        {
            try
            { /// check for duplicate asset category

                var data = _unitOfWork.AssetGroups.FindAsync(p => p.Category == AssetGroupObj.Category).Result.ToList();

                if (data.Any())return Json("Category Name already taken");
                
                    

                
                AssetGroupObj.CreatedOn = DateTime.Now;
                AssetGroupObj.CreatedBy = UserHelper.GetUserId();
                _unitOfWork.AssetGroups.AddAsync(AssetGroupObj);
                _unitOfWork.SaveChangesAsync();



                return Json("Added New  Entry Successfully");


            }
            catch (Exception e)
            {

                return Json("An Error occurred: "+ e.Message);
            }

        }
        //Edit Function
        public async Task<IActionResult> EditCategory(string id)

        {
            if (string.IsNullOrEmpty(id)) return Redirect("/Category/ViewCategory");
            var queryid = Convert.ToInt32(id);


            var data = await _unitOfWork.AssetGroups.GetByIdAsync(queryid);


            return View(data);
        }
        [HttpPost]
        public JsonResult EditCategory(AssetGroup AssetGroupObj)
        {
            try
            {
                var data = _unitOfWork.AssetGroups.FindAsync(p => p.Category == AssetGroupObj.Category).Result.ToList();

                if (data.Any()) return Json("Category Name already taken");

                AssetGroupObj.UpdatedOn = DateTime.Now;
                AssetGroupObj.UpdatedBy = UserHelper.GetUserId();
                _unitOfWork.AssetGroups.Update(AssetGroupObj);

                return Json("Modified Record Successfully");


            }
            catch (Exception e)
            {

                return Json("An Error occurred: "+ e.Message);
            }

        }


        //Geta all records function
        public JsonResult GetAssetGroup()
        {

            if (UserHelper.IsAdminUser())
            {
                var data = _unitOfWork.AssetGroups.GetAllAsync().Result.ToList().OrderByDescending(p => p.Id);

                if (!data.Any())
                {
                    return Json("0");

                }
                else
                {
                    return Json(data);

                    // use the found application
                }

            }
            else
            {
                // User.Identity.Name
                var data = _unitOfWork.AssetGroups.GetAllAsync().Result.OrderByDescending(p => p.Id).FirstOrDefault() ?? null;
                //user => user.userID == User.Identity.GetUserId()
                if (data == null)
                {
                    return Json("0");

                }
                else
                {
                    return Json(data);

                    // use the found application
                }
            }
        }


        //Get records for reporting purposes 
        public JsonResult GetAssetGroupByQueryReport(string fromDate, string toDate)
        {

            try
            {
                var data = _unitOfWork.Assets.GetAllAsync().Result.ToList();



                if (!String.IsNullOrEmpty(fromDate) && !String.IsNullOrEmpty(toDate))
                {
                    DateTime fromdate = Convert.ToDateTime(fromDate);
                    DateTime todate = Convert.ToDateTime(toDate);
                    data = data.OrderByDescending(p => p.CreatedOn).Where(p => (p.CreatedOn > fromdate && p.CreatedOn < todate)).ToList();
                }
                else if (UserHelper.IsAdminUser())
                {

                    data = data.OrderByDescending(p => p.CreatedOn).Where(p => p.CreatedBy == UserHelper.GetUserId()).ToList();
                }
                else
                {
                    data = data.Where(p => (p.CreatedOn < DateTime.Now)).ToList();



                }
               

                var dataResult = data.ToList();


                return Json(dataResult);

            }
            catch (Exception e)
            {

                return Json("An Error occurred: "+ e.Message);
            }

        }

        #endregion
    }
}