using APBD_MP4_S31909.DTOs;
using APBD_MP4_S31909.Services;
using Microsoft.AspNetCore.Mvc;

namespace APBD_MP4_S31909.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PcsController : ControllerBase
{
    private readonly IPcService _pcService;

    public PcsController(IPcService pcService)
    {
        _pcService = pcService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PcDto>>> GetAll()
    {
        var pcs = await _pcService.GetAllAsync();
        return Ok(pcs);
    }

    [HttpGet("{id}/components")]
    public async Task<ActionResult<PcDetailsDto>> GetByIdWithComponents(int id)
    {
        var pc = await _pcService.GetByIdWithComponentsAsync(id);
        
        if (pc == null)
            return NotFound();
            
        return Ok(pc);
    }

    [HttpPost]
    public async Task<ActionResult<PcDto>> Create([FromBody] PcCreateUpdateDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var createdPc = await _pcService.CreateAsync(dto);
        
        return CreatedAtAction(nameof(GetByIdWithComponents), new { id = createdPc.Id }, createdPc);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] PcCreateUpdateDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var updated = await _pcService.UpdateAsync(id, dto);
        
        if (!updated)
            return NotFound();

        return Ok(dto); 
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _pcService.DeleteAsync(id);
        
        if (!deleted)
            return NotFound();

        return NoContent();
    }
}