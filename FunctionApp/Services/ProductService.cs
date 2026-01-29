using Ardalis.Result;
using FunctionApp.Database;
using FunctionApp.Entities;
using FunctionApp.Services.Abstraction;
using Microsoft.EntityFrameworkCore;

namespace FunctionApp.Services;

public class ProductService(ApplicationDbContext dbContext) : IProductService
{
    public async Task<Guid> Create(string name, string description, decimal price)
    {
        var product = new Product(name, description, price);

        dbContext.Products.Add(product);

        await dbContext.SaveChangesAsync();

        return Result.Success(product.Id);
    }

    public async Task<Result> Delete(Guid id)
    {
        var product = await dbContext.Products
            .FirstOrDefaultAsync(x => x.Id == id);

        if (product is null)
        {
            return Result.NotFound();
        }

        dbContext.Products.Remove(product);

        await dbContext.SaveChangesAsync();

        return Result.Success();
    }

    public Task<List<Product>> GetAll() =>
        dbContext.Products.ToListAsync();

    public async Task<Result<Product>> GetById(Guid id)
    {
        var product = await dbContext.Products
            .FirstOrDefaultAsync(x => x.Id == id);

        return product is null
            ? Result.NotFound()
            : Result<Product>.Success(product);
    }

    public async Task<Result> Update(Guid id, string description, decimal price)
    {
        var product = await dbContext.Products
            .FirstOrDefaultAsync(x => x.Id == id);

        if (product is null)
        {
            return Result.NotFound();
        }

        product.Update(description, price);

        await dbContext.SaveChangesAsync();

        return Result.NoContent();
    }
}