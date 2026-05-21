using Microsoft.AspNetCore.Mvc;
using PC.DTOs;
using PC.Services;
namespace PC.Controllers;
[ApiController]
[Route("api/[controller]")]
public class PcsController:ControllerBase
{
    private readonly IDbService _dbService;
    public PcsController(IDbService dbService)
    {
        _dbService = dbService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result =await _dbService.GetAll();
        return Ok(result);
    }

    [HttpGet("{id}/components")]
    public async Task<IActionResult> GetComponents([FromRoute]int id)
    {
        var result = await _dbService.GetComponents(id);
        if (result == null)
        {
            return NotFound();
        }
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> CreatePc([FromRoute] CreatePcDTO dto)
    {
        var result = await _dbService.CreatePc(dto);
        return Created("",result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdatePc([FromRoute]int id, [FromBody]CreatePcDTO dto)
    {
        var result = await _dbService.UpdatePc(id, dto);
        if (!result)
        {
            return NotFound();
        }
        return Ok();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePc([FromRoute] int id)
    {
        var result=await _dbService.DeletePc(id);
        if(!result)
        {
            return NotFound();
        }
        return NoContent();
    }
}