using Lab6TestTask.Data;
using Lab6TestTask.Enums;
using Lab6TestTask.Models;
using Lab6TestTask.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Lab6TestTask.Services.Implementations;

/// <summary>
/// ProductService.
/// Implement methods here.
/// </summary>
public class ProductService : IProductService
{
    private readonly ApplicationDbContext _dbContext;

    public ProductService(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Product> GetProductAsync()
    {
        var product = await _dbContext.Products
            .AsNoTracking() 
            .Where(p => p.Status == ProductStatus.Reserved) 
            .OrderByDescending(p => p.Price)               
            .FirstOrDefaultAsync();                        

        if (product is null)
            throw new InvalidOperationException("No reserved products found.");

        return product;
    }


    public async Task<IEnumerable<Product>> GetProductsAsync()
    {
        var start = new DateTime(2025, 1, 1);
        var end = new DateTime(2026, 1, 1); 

        var products = await _dbContext.Products
            .AsNoTracking()                                       
            .Where(p => p.ReceivedDate >= start && p.ReceivedDate < end)
            .Where(p => p.Quantity > 1000)
            .ToListAsync();                                      

        return products;
    }

}
