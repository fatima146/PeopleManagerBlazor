using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PeopleManager.Dto.Filters;
using PeopleManager.Dto.Requests;
using PeopleManager.Services;
using Vives.Services.Model;

namespace PeopleManager.Api.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class PeopleController(PersonService personService) : ControllerBase
    {

        //Find
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Find([FromQuery] Paging paging, [FromQuery]string? sorting, [FromQuery]PersonFilter? filter)
        {
            var people = await personService.Find(paging, sorting, filter);
            return Ok(people);
        }

        //Get
        [HttpGet("{id:int}")]
        [AllowAnonymous]
        public async Task<IActionResult> Get([FromRoute]int id)
        {
            var people = await personService.Get(id);
            return Ok(people);
        }

        //Create
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] PersonRequest request)
        {
            var dbPerson = await personService.Create(request);
            return Ok(dbPerson);
        }

        //Update
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update([FromRoute]int id, [FromBody] PersonRequest request)
        {
            var dbPerson = await personService.Update(id, request);
            return Ok(dbPerson);
        }

        //Delete
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var result = await personService.Delete(id);
            return Ok(result);
        }
    }
}
