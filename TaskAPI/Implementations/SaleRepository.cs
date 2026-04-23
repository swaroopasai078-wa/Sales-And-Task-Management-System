using Microsoft.EntityFrameworkCore;
using SalesAndTasksManagement.API.Data;
using SalesAndTasksManagement.API.Models.SQL;
using SalesAndTasksManagement.API.Repositories.Interfaces;

namespace SalesAndTasksManagement.API.Repositories.Implementations
{
    public class SaleRepository : ISaleRepository
    {
        private readonly AppDbContext _context;

        public SaleRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Sale>> GetAllAsync()
        {
            return await _context.Sales.ToListAsync();
        }

        public async Task AddAsync(Sale sale)
        {
            sale.TotalAmount = sale.Price * sale.Quantity;
            _context.Sales.Add(sale);
            await _context.SaveChangesAsync();
        }
    }
}