using Confraternize.Api.Data;
using Confraternize.Api.Dtos;
using Confraternize.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Confraternize.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;

    public AuthController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterUserDto dto)
    {
        var exists = await _context.Users.AnyAsync(u => u.Email == dto.Email);

        if (exists)
            return BadRequest("E-mail já cadastrado");

        var user = new User
        {
            Name = dto.Name,
            Email = dto.Email,
            BirthDate = dto.BirthDate,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password)
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return Ok("Usuário cadastrado com sucesso");
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);

        if (user == null)
            return Unauthorized("Usuário não encontrado");

        try
        {
            var valid = BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash);

            if (!valid)
                return Unauthorized("Senha inválida");

            return Ok(user);
        }
        catch
        {
            return Unauthorized("Senha inválida ou formato de senha incompatível.");
        }
    }
}