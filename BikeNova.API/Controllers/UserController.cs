using BikeNova.Application.DTOs;
using BikeNova.Application.Mappings;
using BikeNova.Domain.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BikeNova.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly IUserRepository _repository;
    private readonly IUserMapper _mapper;

    public UserController(IUserRepository repository, IUserMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult> GetById(int id)
    {
        var user = await _repository.GetById(id);

        if (user == null) return NotFound();

        var userDto = _mapper.ToResponseDto(user);

        return Ok(userDto);
    }

    [HttpPost]
    public async Task<ActionResult> CreateUser(UserCreateDto userDto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var user = _mapper.ToEntity(userDto);
        
        await _repository.Add(user);

        return CreatedAtAction(nameof(GetById), new { id = user.Id }, _mapper.ToResponseDto(user));
    }

    public async Task<ActionResult> Update(int id, UserCreateDto userDto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var user = await _repository.GetById(id);
        
        if (user == null) return NotFound();

        _mapper.UpdateEntity(userDto, user);
        
        await _repository.Update(user);

        return NoContent();
    }

    public async Task<ActionResult> Delete(int id)
    {
        var user = await _repository.GetById(id);
        
        if (user == null) return NotFound();

        await _repository.Delete(id);

        return NoContent();
    }
}