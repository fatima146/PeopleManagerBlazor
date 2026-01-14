using JetBrains.Annotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PeopleManager.Dto.Requests;
using PeopleManager.Sdk;
using PeopleManager.Ui.Mvc.Extensions;
using Vives.Services.Model;

namespace PeopleManager.Ui.Mvc.Controllers;

[Authorize]
public class PeopleController(
    PersonSdkService personSdkService, 
    FunctionSdkService functionSdkService)
    : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var serviceResult = await personSdkService.Find(new Paging());
        return View(serviceResult.Data);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        return await CreateView("Create");
    }

    [HttpPost]
    public async Task<IActionResult> Create(PersonRequest request)
    {
        if (!ModelState.IsValid)
        {
            return await CreateView("Create", request);
        }
        var result = await personSdkService.Create(request);

        if (!result.IsSuccess)
        {
            ModelState.AddServiceMessages(result.Messages);

            return await CreateView("Create", request);
        }

        return RedirectToAction("Index");
    }

    [HttpGet]
    public async Task<IActionResult> Edit([FromRoute] int id)
    {
        var person = await personSdkService.Get(id);
        if (person is null)
        {
            return RedirectToAction("Index");
        }

        var request = new PersonRequest
        {
            FirstName = person.FirstName,
            LastName = person.LastName,
            Email = person.Email,
            FunctionId = person.FunctionId
        };

        return await CreateView("Edit", request);
    }

    [HttpPost]
    public async Task<IActionResult> Edit([FromRoute] int id, [FromForm] PersonRequest request)
    {
        if (!ModelState.IsValid)
        {
            return await CreateView("Edit", request);
        }

        var result = await personSdkService.Update(id, request);

        if (!result.IsSuccess)
        {
            ModelState.AddServiceMessages(result.Messages);

            return await CreateView("Edit", request);
        }

        return RedirectToAction("Index");
    }

    
    [HttpPost]
    [Route("[controller]/Delete/{id:int?}")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await personSdkService.Delete(id);

        return RedirectToAction("Index");
    }


    private async Task<IActionResult> CreateView([AspMvcView] string viewName, PersonRequest? request = null)
    {
        var functions = await functionSdkService.Find(new Paging());
        ViewBag.Functions = functions.Data;

        if (request is null)
        {
            return View(viewName);
        }
        return View(viewName, request);
    }

}
