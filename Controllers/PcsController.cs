using Microsoft.AspNetCore.Mvc;
using PcComponentsApi.DTOs;
using PcComponentsApi.Services;

namespace PcComponentsApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PcsController : ControllerBase
{
    private readonly IPcsService _pcsService;

    public PcsController(IPcsService pcsService)
    {
        _pcsService = pcsService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<PcResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<PcResponseDto>>> GetAll()
    {
        var pcs = await _pcsService.GetAllAsync();
        return Ok(pcs);
    }

    [HttpGet("{id:int}/components")]
    [ProducesResponseType(typeof(PcDetailsResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PcDetailsResponseDto>> GetComponents(int id)
    {
        var pc = await _pcsService.GetWithComponentsAsync(id);
        if (pc is null)
        {
            return NotFound();
        }

        return Ok(pc);
    }

    [HttpPost]
    [ProducesResponseType(typeof(PcResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PcResponseDto>> Create([FromBody] PcCreateUpdateDto request)
    {
        var createdPc = await _pcsService.CreateAsync(request);
        return Created($"/api/pcs/{createdPc.Id}", createdPc);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] PcCreateUpdateDto request)
    {
        var updated = await _pcsService.UpdateAsync(id, request);
        if (!updated)
        {
            return NotFound();
        }

        return Ok();
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _pcsService.DeleteAsync(id);
        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}
