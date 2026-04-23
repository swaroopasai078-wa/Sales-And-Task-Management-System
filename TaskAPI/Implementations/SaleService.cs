using SalesAndTasksManagement.API.Models.SQL;
using SalesAndTasksManagement.API.Repositories.Interfaces;
using SalesAndTasksManagement.API.Services.Interfaces;

namespace SalesAndTasksManagement.API.Services.Implementations
{
    public class SaleService : ISaleService
    {
        private readonly ISaleRepository _repo;

        public SaleService(ISaleRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<Sale>> GetAllAsync()
        {
            return await _repo.GetAllAsync();
        }

        public async Task AddAsync(Sale sale)
        {
            await _repo.AddAsync(sale);
        }
    }
}