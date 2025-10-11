using Microsoft.EntityFrameworkCore; 
using System.Linq;                   
using Lab6TestTask.Enums;    

using Lab6TestTask.Data;
using Lab6TestTask.Models;
using Lab6TestTask.Services.Interfaces;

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
    var warehouse = await _dbContext.Warehouses
        .AsNoTracking()
        .OrderByDescending(w =>
            w.Products
             .Where(p => p.Status == ProductStatus.ReadyForDistribution)
             .Select(p => (decimal?)(p.Price * p.Quantity))
             .Sum() ?? 0m)
        .FirstOrDefaultAsync();

    if (warehouse is null)
        throw new InvalidOperationException("No warehouses found.");

    return warehouse;
}


    public async Task<IEnumerable<Warehouse>> GetWarehousesAsync()
    {
       throw new NotImplementedException();
    }
}
