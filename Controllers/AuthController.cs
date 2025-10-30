using Backend.Data;
using Backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(AppDbContext context) : ControllerBase
{
    [HttpPost("register/user")]
    public async Task<ActionResult<AuthResponse>> RegisterUser([FromBody] RegisterRequest request)
    {
        if (await context.Users.AnyAsync(u => u.Email == request.Email))
            return BadRequest("Email já em uso");

        var user = new User
        {
            Email = request.Email,
            Name = request.Name,
            Password = BCrypt.Net.BCrypt.HashPassword(request.Password),
            CreatedAt = DateTime.UtcNow
        };

        context.Users.Add(user);
        await context.SaveChangesAsync();

        return Ok(new AuthResponse { Id = user.Id, Email = user.Email, Name = user.Name, Type = "user" });
    }

    [HttpPost("register/admin")]
    public async Task<ActionResult<AuthResponse>> RegisterAdmin([FromBody] RegisterRequest request)
    {
        if (await context.Admins.AnyAsync(a => a.Email == request.Email))
            return BadRequest("Email já em uso");

        var admin = new Admin
        {
            Email = request.Email,
            Name = request.Name,
            Password = BCrypt.Net.BCrypt.HashPassword(request.Password),
            CreatedAt = DateTime.UtcNow
        };

        context.Admins.Add(admin);
        await context.SaveChangesAsync();

        return Ok(new AuthResponse { Id = admin.Id, Email = admin.Email, Name = admin.Name, Type = "admin" });
    }

    [HttpPost("login/user")]
    public async Task<ActionResult<AuthResponse>> LoginUser([FromBody] LoginRequest request)
    {
        var user = await context.Users.FirstOrDefaultAsync(u => u.Email == request.Email);
        if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.Password))
            return Unauthorized("Email ou senha inválidos");

        return Ok(new AuthResponse { Id = user.Id, Email = user.Email, Name = user.Name, Type = "user" });
    }

    [HttpPost("login/admin")]
    public async Task<ActionResult<AuthResponse>> LoginAdmin([FromBody] LoginRequest request)
    {
        var admin = await context.Admins.FirstOrDefaultAsync(a => a.Email == request.Email);
        if (admin == null || !BCrypt.Net.BCrypt.Verify(request.Password, admin.Password))
            return Unauthorized("Email ou senha inválidos");

        return Ok(new AuthResponse { Id = admin.Id, Email = admin.Email, Name = admin.Name, Type = "admin" });
    }
}

public class RegisterRequest
{
    public string Email { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class LoginRequest
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class AuthResponse
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
}
