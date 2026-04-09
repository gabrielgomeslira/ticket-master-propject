using Backend.Data;
using Backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.ComponentModel.DataAnnotations;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(AppDbContext context, IConfiguration configuration) : ControllerBase
{
    private string GenerateToken(int id, string email, string name, string type)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expires = DateTime.UtcNow.AddDays(int.Parse(configuration["Jwt:ExpiresInDays"] ?? "7"));

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, email),
            new Claim("name", name),
            new Claim("type", type),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var token = new JwtSecurityToken(
            issuer: configuration["Jwt:Issuer"],
            audience: configuration["Jwt:Audience"],
            claims: claims,
            expires: expires,
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    [HttpPost("register/user")]
    public async Task<ActionResult<AuthResponse>> RegisterUser([FromBody] RegisterRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        if (await context.Users.AnyAsync(u => u.Email == request.Email))
            return BadRequest("Email já em uso");

        var user = new User
        {
            Email = request.Email,
            Name = request.Name,
            Password = BCrypt.Net.BCrypt.HashPassword(request.Password, workFactor: 12),
            CreatedAt = DateTime.UtcNow
        };

        context.Users.Add(user);
        await context.SaveChangesAsync();

        var token = GenerateToken(user.Id, user.Email, user.Name, "user");
        return Ok(new AuthResponse { Id = user.Id, Email = user.Email, Name = user.Name, Type = "user", Token = token });
    }

    [HttpPost("register/admin")]
    public async Task<ActionResult<AuthResponse>> RegisterAdmin([FromBody] RegisterRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        if (await context.Admins.AnyAsync(a => a.Email == request.Email))
            return BadRequest("Email já em uso");

        var admin = new Admin
        {
            Email = request.Email,
            Name = request.Name,
            Password = BCrypt.Net.BCrypt.HashPassword(request.Password, workFactor: 12),
            CreatedAt = DateTime.UtcNow
        };

        context.Admins.Add(admin);
        await context.SaveChangesAsync();

        var token = GenerateToken(admin.Id, admin.Email, admin.Name, "admin");
        return Ok(new AuthResponse { Id = admin.Id, Email = admin.Email, Name = admin.Name, Type = "admin", Token = token });
    }

    [HttpPost("login/user")]
    public async Task<ActionResult<AuthResponse>> LoginUser([FromBody] LoginRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var user = await context.Users.FirstOrDefaultAsync(u => u.Email == request.Email);
        if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.Password))
            return Unauthorized("Email ou senha inválidos");

        var token = GenerateToken(user.Id, user.Email, user.Name, "user");
        return Ok(new AuthResponse { Id = user.Id, Email = user.Email, Name = user.Name, Type = "user", Token = token });
    }

    [HttpPost("login/admin")]
    public async Task<ActionResult<AuthResponse>> LoginAdmin([FromBody] LoginRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var admin = await context.Admins.FirstOrDefaultAsync(a => a.Email == request.Email);
        if (admin == null || !BCrypt.Net.BCrypt.Verify(request.Password, admin.Password))
            return Unauthorized("Email ou senha inválidos");

        var token = GenerateToken(admin.Id, admin.Email, admin.Name, "admin");
        return Ok(new AuthResponse { Id = admin.Id, Email = admin.Email, Name = admin.Name, Type = "admin", Token = token });
    }
}

public class RegisterRequest
{
    [Required]
    [EmailAddress]
    [MaxLength(254)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MinLength(2)]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MinLength(8)]
    [MaxLength(128)]
    public string Password { get; set; } = string.Empty;
}

public class LoginRequest
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}

public class AuthResponse
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string Token { get; set; } = string.Empty;
}
