using Ardalis.Result;
using FunctionApp.Entities;

namespace FunctionApp.Services.Abstraction;

public interface IProductService
{
    Task<Guid> Create(string name, string description, decimal price);
    Task<Result> Delete(Guid id);
    Task<List<Product>> GetAll();
    Task<Result<Product>> GetById(Guid id);
    Task<Result> Update(Guid id, string description, decimal price);
}