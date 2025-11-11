using Korp.Faturamento.Models;
using Korp.Faturamento.Services;
using Korp.Faturamento.Responses;
using Microsoft.AspNetCore.Mvc;

namespace Korp.Faturamento.Controllers;

[ApiController]
[Route("api/invoices")]
public class NotasController(NotaService service) : ControllerBase
{
    [HttpPost("{notaId:guid}/print")]
    public async Task<IActionResult> Print(Guid notaId)
    {
        ApiResponse<byte[]> response = await service.Print(notaId);
        if (!response.Success) return BadRequest(response.Errors);
        return File(response.Data!, "application/pdf", $"nota-{notaId}.pdf");
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] NotaFiscal nota)
    {
        ApiResponse<NotaFiscal> response = await service.Create(nota);
        if (!response.Success) return BadRequest(response.Errors);
        return CreatedAtAction(nameof(GetById), new { notaId = response.Data!.Id }, response.Data);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        ApiResponse<List<NotaFiscal>> response = await service.GetAll();
        if (!response.Success) return BadRequest(response.Errors);
        return Ok(response.Data);
    }

    [HttpGet("{notaId:guid}")]
    public async Task<IActionResult> GetById(Guid notaId)
    {
        ApiResponse<NotaFiscal> response = await service.GetById(notaId);
        if (!response.Success) return NotFound(response.Errors);
        return Ok(response.Data);
    }

    [HttpGet("{notaId:guid}/view")]
    public async Task<IActionResult> View(Guid notaId)
    {
        ApiResponse<byte[]> response = await service.View(notaId);
        if (!response.Success) return BadRequest(response.Errors);
        return File(response.Data!, "application/pdf", $"nota-{notaId}-view.pdf");
    }
}
