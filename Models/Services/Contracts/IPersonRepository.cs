using MvcSinglePage.ApplicationServices.Dtos.PersonDtos;
using MvcSinglePage.Models.DomainModels.PersonAggregates;

namespace MvcSinglePage.Models.Services.Contracts
{
    public interface IPersonRepository
    {
        Task Create(Person person);
        Task<List<Person>> SelectAll();
        Task<Person> GetPersonById(GetPersonByIdDto getPersonByIdDto);
        Task Update(Person person);        
        Task Delete(Person person);      
    }
}
