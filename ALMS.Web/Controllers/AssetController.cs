using ALMS.Core.Interfaces;
using ALMS.Core.Interfaces.IUnitOfWork;
using ALMS.Core.Models;
using ALMS.Infrastructure.Helper;
using ALMS.Infrastructure.Repository;
using ALMS.Web.DTO;
using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.CodeAnalysis;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Configuration;




namespace ALMS.Web.Controllers
{
    [Authorize]
    public class AssetController : Controller
    {

       

        private readonly IEmailSender _emailManager;
        private readonly ILogger<AssetController> _logger;
        private readonly IUnitOfWork _unitOfWork;

        public AssetController(
           
            IEmailSender emailManager,
            IUnitOfWork unitOfWork,
            ILogger<AssetController> logger)
        {
           
            _emailManager = emailManager;
            _unitOfWork = unitOfWork;
            _logger = logger;
        }





        public IActionResult Index() => View();
       

        // Create Asset List
        public IActionResult AddAsset()
        {
            var entity = _unitOfWork.Assets.GetAllAsync();

            List<SelectListItem> AssetGroup = entity
                   .Result.OrderBy(n => n.AssetGroupId)
                       .Select(n =>
                       new SelectListItem
                       {
                           Value = n.AssetGroupId.ToString(),
                           Text = n.AssetGroupId.ToString()
                       }).ToList();





            ViewBag.AssetGroupList = AssetGroup;



            return View();
        }



        //Geta all records function
        public async Task<IActionResult> GetAssetSubGroup(string criteria)
        {
          
            
            var data = await  _unitOfWork.Assets.FindAsync(p => p.AssetGroupId.ToString() == criteria) ?? null;


            return View(data);

                   
                
            
        }



        public async Task<IActionResult> GetAssetdropdown(string criteria)
        {
            //var queryid = Convert.ToInt32(criteria);

            var data = _unitOfWork.Assets.FindAsync(p => p.AssetSubGroupId.ToString() == criteria).Result.ToList() ?? null;

           


            return Json(data);




        }

        //View asset List
        //public async Task<IActionResult> ViewAsset()
        //{



        //    var data = await _unitOfWork.Assets.GetAllAsync().OrderByDescending(p=>p.AssetId).Select(x => new AssetDTO()
        //    {
        //        AssetId=x.AssetId,
        //        SerialNo = x.SerialNo,
        //         BatchNo=x.BatchNo,
        //        AssetGroupId= _unitOfWork.AssetGroups.GetByIdAsync(x.AssetGroupId).Result.Category??"",
        //        AssetName = x.AssetName,
        //        AssetSubGroupId = _unitOfWork.AssetSubGroups.GetByIdAsync(x.AssetGroupId).Result.SubCategory ?? "",
        //        AssetDescription = x.AssetDescription,
        //        Location = x.Location,
        //        Manufacturer = x.Manufacturer,
        //        UnitCost = x.UnitCost,
        //        Qty = x.Qty,
        //        SupplyDate = x.SupplyDate ,
        //        ExpiryDate = x.ExpiryDate,
        //        Status = x.Status,
        //        Maintenance = x.Maintenance,
        //        Department = x.Department,
        //        Warranty = x.Warranty,

        //    }).ToList(); //var f

        //    return View(data);



        //}


        public async Task<IActionResult> ViewAsset()
        {
            // Step 1: Fetch all assets ordered by AssetId
            var assets = await _unitOfWork.Assets
                .GetAllAsync(orderBy: q => q.OrderByDescending(p => p.AssetId));

            if (assets == null || !assets.Any())
                return View(Enumerable.Empty<AssetDTO>());

            // Step 2: Collect unique IDs for related tables
            var groupIds = assets.Select(a => a.AssetGroupId).Distinct().ToList();
            var subGroupIds = assets.Select(a => a.AssetSubGroupId).Distinct().ToList();

            // Step 3: Fetch related data separately (sequentially)
            var groups = await _unitOfWork.AssetGroups.FindAsync(g => groupIds.Contains(g.AssetGroupId));
            var subGroups = await _unitOfWork.AssetSubGroups.FindAsync(s => subGroupIds.Contains(s.AssetSubGroupId));

            // Step 4: Convert to lookup dictionaries
            var groupLookup = groups.ToDictionary(g => g.AssetGroupId, g => g.Category ?? string.Empty);
            var subGroupLookup = subGroups.ToDictionary(s => s.AssetSubGroupId, s => s.SubCategory ?? string.Empty);

            // Step 5: Build DTO list



            var data = assets.Select(x => new AssetDTO
            {
                AssetId = x.AssetId,
                SerialNo = x.SerialNo,
                BatchNo = x.BatchNo,
                //  AssetGroupId = assetGroup.Category,
                AssetGroupId = groupLookup.ContainsKey(x.AssetGroupId)
                    ? groupLookup[x.AssetGroupId]
                    : string.Empty,
                // AssetSubGroupId = x.AssetSubGroupId,
                AssetSubGroupId = subGroupLookup.ContainsKey(x.AssetSubGroupId)
                    ? subGroupLookup[x.AssetSubGroupId]
                    : string.Empty,
                AssetName = x.AssetName,
                AssetDescription = x.AssetDescription,
                Location = x.Location,
                Manufacturer = x.Manufacturer,
                UnitCost = x.UnitCost,
                Qty = x.Qty,
                SupplyDate = x.SupplyDate,
                ExpiryDate = x.ExpiryDate,
                Status = x.Status,
                Maintenance = x.Maintenance,
                Department = x.Department,
                Warranty = x.Warranty
            }).ToList();

            // Step 6: Return the view with data
            return View(data);
        }

        //Add Category
        public async Task<IActionResult> AddCategory()
        {
            return View();
        }

      









        //Edit Asset Category
        public async Task<IActionResult> EditCategory(string id)

        {
            if (string.IsNullOrEmpty(id)) return Redirect("/Asset/ViewCategory");
            var queryid = Convert.ToInt32(id);

           
            var data = _unitOfWork.AssetGroups.GetByIdAsync(queryid);

           
            return View(data);
        }

        //View Asset Category
        public async Task<IActionResult> ViewCategory()
        {
            return View();
        }









        public async Task<IActionResult> EditAsset(string id)
        {
            try
            {
                if (string.IsNullOrEmpty(id)) return Redirect("/Asset/ViewAsset");
                var queryid = Convert.ToInt32(id);                             
                var data = _unitOfWork.AssetGroups. GetByIdAsync(queryid).Result;
                //  ViewData["LoginType"] = data;



                var entity = _unitOfWork.AssetGroups.GetAllAsync();

                List<SelectListItem> AssetGroup = entity
                       .Result.OrderBy(n => n.AssetGroupId)
                           .Select(n =>
                           new SelectListItem
                           {
                               Value = n.AssetGroupId.ToString(),
                               Text = n.Category
                           }).ToList();


                var entitySubCategory = _unitOfWork.AssetSubGroups.FindAsync(p => p.AssetGroupId == data.AssetGroupId).Result.ToList() ?? null; ;

                List<SelectListItem> AssetSubGroup = entitySubCategory
                       .OrderBy(n => n.AssetSubGroupId)
                           .Select(n =>
                           new SelectListItem
                           {
                               Value = n.AssetSubGroupId.ToString(),
                               Text = n.SubCategory
                           }).ToList();


                ViewBag.AssetGroupList = AssetGroup;

                ViewBag.AssetSubGroupList = AssetSubGroup;




                return View(data);

            }
            catch (Exception e)
            {

                return View("An Error occurred: "+  e.Message);
            }


        }






        [HttpPost]
        public async Task<IActionResult> AddAsset(Asset AssetObj)
        {
            try
            {
                if (AssetObj==null) return Redirect("/Asset/ViewAsset");
                if (!string.IsNullOrEmpty(AssetObj.SerialNo)) {
                    
                    var data = await _unitOfWork.Assets.FindAsync(p => p.SerialNo == AssetObj.SerialNo);
              

                if (data.Any()) return Json($"Serial No of {AssetObj.AssetName} already exists");

                }
                AssetObj.Qty = AssetObj.Qty== 0 ? 1: AssetObj.Qty;
                AssetObj.CreatedOn = DateTime.Now;
                AssetObj.CreatedBy = UserHelper.GetUserId();// User.Identity.Name;  ///
                await _unitOfWork.Assets.AddAsync(AssetObj);
               await  _unitOfWork.SaveChangesAsync();



                return Json("Added New  Entry Successfully");


            }
            catch (Exception e)
            {

                return Json("An Error occurred: "+  e.Message);
            }

        }
        //Edit Function
        [HttpPost]
        public async Task<IActionResult> EditAsset(Asset AssetObj)
        {
            try
            {

                AssetObj.UpdatedOn = DateTime.Now;
                AssetObj.UpdatedBy = UserHelper.GetUserId(); 
                _unitOfWork.Assets.Update(AssetObj);

                return Json("Modified Record Successfully");


            }
            catch (Exception e)
            {

                return Json("An Error occurred: "+  e.Message);
            }

        }


        //Geta all records function
        public async Task<IActionResult> GetAsset()
        {

            if (UserHelper.IsAdminUser())
            {
                var data = _unitOfWork.Assets.GetAllAsync().Result.OrderByDescending(p => p.Id).ToList();

               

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

                var data = _unitOfWork.Assets.GetAllAsync().Result.OrderByDescending(p => p.Id).FirstOrDefault() ?? null;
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
        public async Task<IActionResult> GetAssetByQueryReport(string fromDate, string toDate)
        {

            try
            {


                var data = _unitOfWork.Assets.GetAllAsync().Result.ToList();
               


                if (!String.IsNullOrEmpty(fromDate) && !String.IsNullOrEmpty(toDate))
                {
                    DateTime fromdate = Convert.ToDateTime(fromDate);
                    DateTime todate = Convert.ToDateTime(toDate);
                    data = data.OrderByDescending(p => p.CreatedOn).Where(p => (p.CreatedOn > fromdate && p.CreatedOn < todate)).ToList() ;
                }
                else if (UserHelper.IsAdminUser())
                {

                    data = data.OrderByDescending(p => p.CreatedOn).Where(p => p.CreatedBy == UserHelper.GetUserId()).ToList();
                }
                else
                {
                    data = data.Where(p => (p.CreatedOn < DateTime.Now)).ToList();



                }
                //if (!String.IsNullOrEmpty(id))
                //    data = data.Where(p => (p.userID == id));

                var dataResult = data.ToList();


                return Json(dataResult);

            }
            catch (Exception e)
            {

                return Json("An Error occurred: "+  e.Message);
            }

        }

    }

   
    


    }
