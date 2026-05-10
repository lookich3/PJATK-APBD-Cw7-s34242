using Microsoft.AspNetCore.Mvc;
using WebApplication14.DTOs;
using WebApplication14.Exceptions;
using WebApplication14.Service;

namespace WebApplication14.Controllers;

[ApiController]
[Route("api/pcs")]
public class PcsController : ControllerBase
{
    private readonly IPcService pcService;

    public PcsController(IPcService pcService)
    {
        this.pcService = pcService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        return Ok(await pcService.GetAllAsync(cancellationToken));
    }

    [HttpGet("{id:int}/components")]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await pcService.GetByIdAsync(id, cancellationToken));
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
    }

    [HttpPost]
    public async Task<IActionResult> Add(CreatePcRequest request, CancellationToken cancellationToken)
    {
        var pc = await pcService.AddAsync(request, cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = pc.Id }, pc);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdatePcRequest request, CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await pcService.UpdateAsync(id, request, cancellationToken));
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        try
        {
            await pcService.DeleteAsync(id, cancellationToken);

            return NoContent();
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
    }
}