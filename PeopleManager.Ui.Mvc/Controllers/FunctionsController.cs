using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PeopleManager.Dto.Requests;
using PeopleManager.Sdk;
using PeopleManager.Ui.Mvc.Extensions;
using Vives.Services.Model;

namespace PeopleManager.Ui.Mvc.Controllers
{
    [Authorize]
    public class FunctionsController(FunctionSdkService functionSdkService) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var serviceResult = await functionSdkService.Find(new Paging());
            return View(serviceResult.Data);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(FunctionRequest request)
        {
            if (!ModelState.IsValid)
            {
                return View(request);
            }

            var result = await functionSdkService.Create(request);

            if (!result.IsSuccess)
            {
                ModelState.AddServiceMessages(result.Messages);

                return View(request);
            }

            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Edit([FromRoute] int id)
        {
            var function = await functionSdkService.Get(id);
            if (function is null)
            {
                return RedirectToAction("Index");
            }

            var request = new FunctionRequest
            {
                Name = function.Name,
                Description = function.Description
            };

            return View(request);
        }

        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute]int id, [FromForm]FunctionRequest request)
        {
            if (!ModelState.IsValid)
            {
                return View(request);
            }

            var result = await functionSdkService.Update(id, request);

            if (!result.IsSuccess)
            {
                ModelState.AddServiceMessages(result.Messages);

                return View(request);
            }

            return RedirectToAction("Index");
        }


        [HttpPost]
        [Route("[controller]/Delete/{id:int?}")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await functionSdkService.Delete(id);

            return RedirectToAction("Index");
        }
    }
}

