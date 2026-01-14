using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using PeopleManager.Dto.Filters;
using PeopleManager.Model;

namespace PeopleManager.Services.Extensions.Filters
{
    public static class PersonFilterExtensions
    {
        public static IQueryable<Person> ApplyFilter(this IQueryable<Person> query, PersonFilter? filter)
        {
            if (filter is null)
            {
                return query;
            }

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                var searchCriteria = filter.Search.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                foreach (var searchText in searchCriteria)
                {

                    
                    var loweredSearchText = searchText.ToLowerInvariant();
                    query = query.Where(person =>
                        person.FirstName.ToLower().Contains(loweredSearchText)
                        || person.LastName.ToLower().Contains(loweredSearchText)
                        || person.Email != null &&
                            person.Email.ToLower().Contains(loweredSearchText)
                        || person.Function != null && 
                            person.Function.Name.ToLower().Contains(loweredSearchText));
                }
            }

            if (!string.IsNullOrWhiteSpace(filter.FirstName))
            {
                query = query.Where(person => person.FirstName.Contains(filter.FirstName));
            }

            if (!string.IsNullOrWhiteSpace(filter.LastName))
            {
                query = query.Where(person => person.LastName.Contains(filter.LastName));
            }

            if (filter.UseEmailFilter)
            {
                var loweredEmail = filter.Email?.ToLowerInvariant();
                query = query.Where(person => (loweredEmail == null && person.Email == null) 
                                              || (person.Email != null 
                                                  && loweredEmail != null 
                                                  && person.Email.ToLower().Contains(loweredEmail)));
            }

            if (!string.IsNullOrWhiteSpace(filter.FunctionName))
            {
                query = query.Where(person => person.Function != null && person.Function.Name.Contains(filter.FunctionName, StringComparison.InvariantCultureIgnoreCase));
            }

            if (filter.UseFunctionIdFilter)
            {
                query = query.Where(person => person.FunctionId == filter.FunctionId);
            }


            return query;
        }

    }
}
