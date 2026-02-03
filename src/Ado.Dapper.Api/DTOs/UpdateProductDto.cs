namespace Ado.Dapper.Api.DTOs;

public record UpdateProductDto
(
    string Name,
    string Description,
    decimal Price,
    string Status
);