using Ado.Dapper.Api.DTOs;
using Ado.Dapper.Api.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Ado.Dapper.Api.Controllers;

[Route("api/products")]
[ApiController]
public class ProductController
(
    IProductService _productService
) : ControllerBase
{
    private readonly IProductService productService = _productService;

    [HttpGet]
    public async Task<IActionResult> GetAllProducts()
    {
        var result = await productService.GetAllProducts();

        var isNotFound = new
        {
            statusCode = 404,
            message = "We're sorry, products not found."
        };

        return result is null ? NotFound(isNotFound) : Ok(result);
    }

    [HttpGet("{productId}")]
    public async Task<IActionResult> GetProductById(int productId)
    {
        var isBadRequest = new
        {
            statusCode = 404,
            message = $"We're sorry, the id cannot be zero or negative."
        };

        if(productId <= 0 ) return BadRequest(isBadRequest);

        var result = await productService.GetProductById(productId);

        var isNotFound = new
        {
            statusCode = 404,
            message = $"We're sorry, product with id {productId} not found."
        };

        return result is null ? NotFound(isNotFound) : Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> CreateProduct([FromBody] CreateProductDto dto)
    {
        var result = await productService.CreateProduct(dto);

        var isBadRequest = new
        {
            statusCode = 400,
            message = $"We're sorry, occurred a problem with product state."
        };

        return !ModelState.IsValid ? BadRequest(isBadRequest) : CreatedAtAction
        (
            nameof(GetAllProducts),
            result
        );
    }

    [HttpPatch("{productId}")]
    public async Task<IActionResult> UpdateProduct
    (
        int productId,
        [FromBody] UpdateProductDto dto
    )
    {
        var isBadRequest = new
        {
            statusCode = 404,
            message = $"We're sorry, the id cannot be zero or negative."
        };

        if(productId <= 0 ) return BadRequest(isBadRequest);

        var result = await productService.UpdateProduct(productId, dto);

        var isNotFound = new
        {
            StatusCode = 404,
            Message = $"We're sorry, product with id {productId} not found."
        };

        return result is null ? NotFound(isNotFound) : Ok(result);
    }

    [HttpDelete("{productId}")]
    public async Task<IActionResult> DeleteProduct(int productId)
    {
        var isBadRequest = new
        {
            statusCode = 404,
            message = $"We're sorry, the id cannot be zero or negative."
        };

        if(productId <= 0 ) return BadRequest(isBadRequest);

        var result = await productService.DeleteProduct(productId);

        var isNotFound = new
        {
            StatusCode = 404,
            Message = $"We're sorry, product with id {productId} not found."
        };

        return result is null ? NotFound(isNotFound) : Ok(result);
    }
}