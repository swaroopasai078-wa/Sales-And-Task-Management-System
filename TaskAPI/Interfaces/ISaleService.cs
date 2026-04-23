using SalesAndTasksManagement.API.Models.SQL;

namespace SalesAndTasksManagement.API.Services.Interfaces
{
    public interface ISaleService
    {
        Task<List<Sale>> GetAllAsync();
        Task AddAsync(Sale sale);
    }
}