using Ado.Dapper.Api.DTOs;
using Ado.Dapper.Api.Entities;

namespace Ado.Dapper.Api.Interfaces;

public interface IProductService
{
    Task<List<Product>> GetAllProducts();

    Task<Product?> GetProductById(int productId);

    Task<string> CreateProduct(CreateProductDto dto);

    Task<string> UpdateProduct(int productId, UpdateProductDto dto);

    Task<string> DeleteProduct(int productId);
}