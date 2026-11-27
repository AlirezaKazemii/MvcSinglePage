using MvcSinglePage.ApplicationServices.Dtos.PersonDtos;

namespace MvcSinglePage.ApplicationServices.Contracts
{
    public interface IPersonApplicationService
    {
        Task Create(CreatePersonDto postPersonDto);
        Task<List<GetPersonDto>> GetAllPerson();        
        Task Update(UpdatePersonDto putPersonDto);
        Task Delete(DeletePersonDto deletePersonDto);
    }
}
