using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using PlatformService.Dtos;
using PlatformService.Models;
using PlatformService.Repositories;

namespace PlatformService.Controllers;


[Route("api/[controller]/")]
[ApiController]
public class PlatformController : ControllerBase
{
    private readonly IPlatformRepository _repo;
    private readonly IMapper _mapper;

    public PlatformController(IPlatformRepository repo, IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }


    [HttpGet("[action]")]
    public async Task<ActionResult<IEnumerable<PlatformReadDto>>> GetPlatforms()
    {
        var platforms = await _repo.GetAllPlatformsAsync();
        return Ok(_mapper.Map<IEnumerable<PlatformReadDto>>(platforms));
    }

    [HttpGet("[action]/{id}")]
    public async Task<ActionResult<PlatformReadDto>> GetPlatformById(int id)
    {
        var platform = await _repo.GetPlatformByIdAsync(id);
        if (platform == null)
        {
            return NotFound();
        }
        return Ok(_mapper.Map<PlatformReadDto>(platform));
    }

    [HttpPost("[action]")]
    public async Task<ActionResult<PlatformReadDto>> CreatePlatform(PlatformCreateDto platformCreateDto)
    {
        var platform = _mapper.Map<Platform>(platformCreateDto);
        await _repo.CreatePlatformAsync(platform);
        var platformReadDto = _mapper.Map<PlatformReadDto>(platform);
        return CreatedAtAction(nameof(GetPlatformById), new { id = platformReadDto.Id }, platformReadDto);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<PlatformReadDto>> UpdatePlatform(int id, PlatformReadDto platformReadDto)
    {
        var platform = await _repo.GetPlatformByIdAsync(id);
        if (platform == null)
        {
            return NotFound();
        }

        _mapper.Map(platformReadDto, platform);
        await _repo.SaveChangesAsync();

        return Ok(_mapper.Map<PlatformReadDto>(platform));
    }

}