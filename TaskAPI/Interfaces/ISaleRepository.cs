using SalesAndTasksManagement.API.Models.SQL;

namespace SalesAndTasksManagement.API.Repositories.Interfaces
{
    public interface ISaleRepository
    {
        Task<List<Sale>> GetAllAsync();
        Task AddAsync(Sale sale);
    }
}