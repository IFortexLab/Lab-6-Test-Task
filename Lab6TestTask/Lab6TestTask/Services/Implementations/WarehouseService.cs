using Lab6TestTask.Data;
using Lab6TestTask.Enums;
using Lab6TestTask.Models;
using Lab6TestTask.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Lab6TestTask.Services.Implementations;

/// <summary>
/// WarehouseService.
/// Implement methods here.
/// </summary>
public class WarehouseService : IWarehouseService
{
    private readonly ApplicationDbContext _dbContext;

    public WarehouseService(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Warehouse> GetWarehouseAsync()
    {
        var top = await _dbContext.Warehouses
            .Select(w => new
            {
                w.WarehouseId,
                Total = w.Products
                    .Where(p => p.Status == ProductStatus.ReadyForDistribution)
                    .Sum(p => (decimal?)p.Price * p.Quantity)
            })
            .OrderByDescending(x => x.Total ?? 0m)
            .FirstOrDefaultAsync();
        if (top == null)
        {
            throw new NotImplementedException();
        }
        else {
            var warehouse = await _dbContext.Warehouses
                    .FirstOrDefaultAsync(w => w.WarehouseId == top.WarehouseId);
            return warehouse;
        }
            
    }

    public async Task<IEnumerable<Warehouse>> GetWarehousesAsync()
    {
        var warehouses = await _dbContext.Warehouses
            .Where(w => w.Products.Any(p => 
            p.ReceivedDate.Year == 2025 &&
            p.ReceivedDate.Month >= 4 &&
            p.ReceivedDate.Month <= 6))
            .ToListAsync();
        if (warehouses != null && warehouses.Count > 0)
            throw new NotImplementedException();
        else { return warehouses; }
    }
}
