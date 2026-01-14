using Microsoft.EntityFrameworkCore;
using PeopleManager.Dto.Filters;
using PeopleManager.Dto.Requests;
using PeopleManager.Dto.Results;
using PeopleManager.Model;
using PeopleManager.Repository;
using PeopleManager.Services.Extensions;
using PeopleManager.Services.Extensions.Filters;
using Vives.Security;
using Vives.Services.Model;
using Vives.Services.Model.Extensions;

namespace PeopleManager.Services
{
    public class PersonService(
        PeopleManagerDbContext dbContext,
        IUserContext<Guid> userContext)
    {
        public async Task<FilteredPagedServiceResult<PersonResult, PersonFilter>> Find(Paging paging, string? sorting, PersonFilter? filter)
        {
            var query = dbContext.People
                .AsNoTracking()
                .Include(p => p.Function)
                .ApplyFilter(filter);
            var totalCount = await query.CountAsync();

            var people= await query
                .ProjectToResult()
                .OrderBy(sorting)
                .ApplyPaging(paging)
                .ToListAsync();

            return new FilteredPagedServiceResult<PersonResult, PersonFilter>
            {
                Data = people, 
                TotalCount = totalCount, 
                Paging = paging, 
                Sorting = sorting,
                Filter = filter
            };
        }

        public async Task<PersonResult?> Get(int id)
        {
            return await dbContext.People
                .AsNoTracking()
                .Include(p => p.Function)
                .ProjectToResult()
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<ServiceResult<PersonResult>> Create(PersonRequest request)
        {
            //if (!userContext.UserId.HasValue)
            //{
            //    return new ServiceResult<PersonResult>().Unauthorized();
            //}

            //Validation
            var serviceResult = new ServiceResult<PersonResult>();
            if (string.IsNullOrWhiteSpace(request.FirstName))
            {
                serviceResult.Required(nameof(request.FirstName));
            }
            if (string.IsNullOrWhiteSpace(request.LastName))
            {
                serviceResult.Required(nameof(request.FirstName));
            }

            if (!serviceResult.IsSuccess)
            {
                return serviceResult;
            }

            var person = new Person
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                FunctionId = request.FunctionId
            };

            dbContext.People.Add(person);

            await dbContext.SaveChangesAsync();

            var personResult = await Get(person.Id);
            return new ServiceResult<PersonResult>(personResult);
        }


        public async Task<ServiceResult<PersonResult>> Update(int id, PersonRequest request)
        {
            var person = await dbContext.People.FirstOrDefaultAsync(p => p.Id == id);

            if (person == null)
            {
                return new ServiceResult<PersonResult>().NotFound(nameof(person));
            }

            //Validation
            var serviceResult = new ServiceResult<PersonResult>();
            if (string.IsNullOrWhiteSpace(request.FirstName))
            {
                serviceResult.Required(nameof(request.FirstName));
            }
            if (string.IsNullOrWhiteSpace(request.LastName))
            {
                serviceResult.Required(nameof(request.FirstName));
            }

            if (!serviceResult.IsSuccess)
            {
                return serviceResult;
            }

            person.FirstName = request.FirstName;
            person.LastName = request.LastName;
            person.Email = request.Email;
            person.FunctionId = request.FunctionId;

            await dbContext.SaveChangesAsync();

            var personResult = await Get(id);
            return new ServiceResult<PersonResult>(personResult);
        }

        public async Task<ServiceResult> Delete(int id)
        {
            var person = await dbContext.People.FirstOrDefaultAsync(p => p.Id == id);

            if (person is null)
            {
                return new ServiceResult().AlreadyRemoved();
            }

            dbContext.People.Remove(person);

            await dbContext.SaveChangesAsync();

            return new ServiceResult();
        }
    }
}
