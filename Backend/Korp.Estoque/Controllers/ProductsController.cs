using Microsoft.AspNetCore.Mvc;
using Korp.Estoque.Models;
using Korp.Estoque.Services;
using Korp.Estoque.Responses;
using Korp.Estoque.Errors;

namespace Korp.Estoque.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController(ProductService service) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Product produto)
    {
        var response = await service.CreateAsync(produto);
        if (!response.Success)
            return BadRequest(response.Errors);

        return CreatedAtAction(nameof(GetById), new { id = response.Data!.Id }, response.Data);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        List<Product> products = await service.GetAll();
        return Ok(ApiResponse<List<Product>>.Ok(products));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById([FromRoute] Guid id)
    {
        var response = await service.GetByIdAsync(id);
        if (!response.Success)
            return NotFound(response.Errors);

        return Ok(response.Data);
    }

    [HttpPatch("{id:guid}/stock/decrease/{quantidade:int}")]
    public async Task<IActionResult> DecreaseStock([FromRoute] Guid id, [FromRoute] int quantidade)
    {
        var response = await service.DecreaseStockAsync(id, quantidade);
        if (!response.Success)
            return BadRequest(response.Errors);

        return NoContent();
    }
}