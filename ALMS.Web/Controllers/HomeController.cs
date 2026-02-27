using ALMS.Infrastructure.Helper;
using ALMS.Web.DTO;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace ALMS.Web.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }
    [Authorize]
    public async Task<IActionResult> Index()
    {

        var TotalJobs = await PageHelper.GetTotalJobsDoneAsync();
        var TotalIncidents = await PageHelper.GetTotalIncidentsAsync();
        var TotalCustomers = await PageHelper.GetTotalCustomersAsync();
        var TotalAssets = await PageHelper.GetTotalAssetsAsync();


        ViewBag.TotalJobs = TotalJobs; //new Func<string, Task<string>>(PageHelper.GetTotalJobsDoneAsync);
        ViewBag.TotalIncidents = TotalIncidents;//new Func<string, Task<string>>(PageHelper.GetTotalIncidentsAsync);
        ViewBag.TotalCustomers = TotalCustomers;//new Func<string, Task<string>>(PageHelper.GetTotalCustomersAsync);
        ViewBag.TotalAssets = TotalAssets;//new Func<string, Task<string>>(PageHelper.GetTotalAssetsAsync);

     


        //Total jobs
        ViewBag.getTotalJobsDone = TotalJobs;


        //Total Clients
        ViewBag.getTotalIncidents = TotalIncidents;

        //Total Incidents
        ViewBag.getTotalCustomers = TotalCustomers;

        //Total Assets
        ViewBag.getTotalAssets = TotalAssets;

        string userId = UserHelper. GetUserId() ;

        var getPercentageJobDone = await PageHelper.GetPercentageJobDoneAsync(userId);



       // ViewBag.PercentageSummary = result;

        ViewBag.getPercentageJobDone = getPercentageJobDone;

        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
