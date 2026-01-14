using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PeopleManager.Dto.Requests;
using PeopleManager.Services;
using Vives.Services.Model;

namespace PeopleManager.Api.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class FunctionsController(FunctionService functionService) : ControllerBase
    {

        //Find
        [HttpGet]
        public async Task<IActionResult> Find([FromQuery]Paging paging, [FromQuery]string? sorting)
        {
            var result = await functionService.Find(paging, sorting);
            return Ok(result);
        }

        //Get
        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get([FromRoute]int id)
        {
            var result = await functionService.Get(id);
            return Ok(result);
        }

        //Create
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] FunctionRequest request)
        {
            var result = await functionService.Create(request);
            return Ok(result);
        }

        //Update
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update([FromRoute]int id, [FromBody] FunctionRequest request)
        {
            var result = await functionService.Update(id, request);
            return Ok(result);
        }

        //Delete
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var result = await functionService.Delete(id);
            return Ok(result);
        }
    }
}
