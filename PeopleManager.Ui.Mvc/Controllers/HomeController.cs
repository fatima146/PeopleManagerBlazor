using Microsoft.AspNetCore.Mvc;
using PeopleManager.Sdk;
using PeopleManager.Ui.Mvc.Models;
using System.Diagnostics;
using Vives.Services.Model;

namespace PeopleManager.Ui.Mvc.Controllers;

public class HomeController(PersonSdkService personSdkService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var serviceResult = await personSdkService.Find(new Paging());

        return View(serviceResult.Data);
    }

    [HttpGet]
    public IActionResult Privacy()
    {
        return View();
    }

    [HttpGet]
    public IActionResult About()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
    
}
