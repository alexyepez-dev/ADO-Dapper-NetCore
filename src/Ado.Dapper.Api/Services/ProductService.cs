using Ado.Dapper.Api.DTOs;
using Ado.Dapper.Api.Entities;
using Ado.Dapper.Api.Interfaces;
using Dapper;
using Microsoft.Data.SqlClient;

namespace Ado.Dapper.Api.Services;

internal sealed class ProductService
(
    IConfiguration configuration
) : IProductService
{
    private readonly string connectionString = configuration.GetConnectionString("SqlServer")!;
    private SqlConnection CreateConnection() => new(connectionString);

    public async Task<List<Product>> GetAllProducts()
    {
        using var connection = CreateConnection();
        var result = await connection.QueryAsync<Product>
        (
            "sp_GetAllProducts",
            commandType: System.Data.CommandType.StoredProcedure
        );

        return [.. result];
    }

    public async Task<Product?> GetProductById(int productId)
    {
        using var connection = CreateConnection();
        var result = await connection.QueryFirstOrDefaultAsync<Product>
        (
            "sp_GetProductById",
            new
            {
                ProductId = productId
            },
            commandType: System.Data.CommandType.StoredProcedure
        );

        return result;
    }

    public async Task<string> CreateProduct(CreateProductDto dto)
    {
        using var connection = CreateConnection();
        await connection.ExecuteAsync
        (
            "sp_CreateProduct",
            new
            {
                dto.Name,
                dto.Description,
                dto.Price
            },
            commandType: System.Data.CommandType.StoredProcedure
        );

        return "Product successful created";
    }

    public async Task<string> UpdateProduct(int productId, UpdateProductDto dto)
    {
        using var connection = CreateConnection();
        var rowsAffected = await connection.ExecuteAsync
        (
            "sp_UpdateProduct",
            new
            {
                ProductId = productId,
                dto.Name,
                dto.Description,
                dto.Price,
                dto.Status
            }
        );

        if(rowsAffected is 0) return null!;

        return "Product successful updated";
    }

    public async Task<string> DeleteProduct(int productId)
    {
        using var connection = CreateConnection();
        var rowsAffected = await connection.ExecuteAsync
        (
            "sp_DeleteProduct",
            new
            {
                ProductId = productId
            }
        );

        if(rowsAffected is 0) return null!;

        return "Product successful deleted";
    }
}