using Microsoft.AspNetCore.Mvc;
using RetakeTest1.DTOs;
using RetakeTest1.Services;
namespace RetakeTest1.Controllers;
[ApiController]
[Route("api/plaforms")]
public class platformsContoller:ControllerBase
{
    private readonly IPlatformsService _platformsService;
    public platformsContoller(IPlatformsService platformsService)
    {
        _platformsService = platformsService;
    }

    [HttpGet("{name}")]
    public async Task<IActionResult> GetPlatforms(string name)
    {
        var platform = await _platformsService.GetAllPlatforms( name);
        if (platform == null)
        {
            return NotFound();
        }
        return Ok(platform);
    }

    [HttpPost]
    public async Task<IActionResult> CreatePlatform([FromBody] CreatePlatformRequest request)
    {
        try
        {
            await _platformsService.CreatePlatform(request);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
        return CreatedAtAction(nameof(GetPlatforms),new  { name = request.Name });
    }
    
}