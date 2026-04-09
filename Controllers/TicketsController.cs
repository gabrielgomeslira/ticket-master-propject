using Backend.Data;
using Backend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TicketsController(AppDbContext context) : ControllerBase
{
    [HttpPost]
    [Authorize(Policy = "UserOnly")]
    public async Task<ActionResult<Ticket>> CreateTicket([FromBody] CreateTicketRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var ticket = new Ticket
        {
            Title = request.Title,
            Description = request.Description,
            UserId = request.UserId,
            Status = "Aberto",
            CreatedAt = DateTime.UtcNow
        };

        context.Tickets.Add(ticket);
        await context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetTicket), new { id = ticket.Id }, ticket);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TicketResponse>> GetTicket(int id)
    {
        var ticket = await context.Tickets
            .Include(t => t.Messages)
            .Include(t => t.User)
            .Include(t => t.AssignedAdmin)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (ticket == null)
            return NotFound();

        return new TicketResponse
        {
            Id = ticket.Id,
            Title = ticket.Title,
            Description = ticket.Description,
            UserId = ticket.UserId,
            Status = ticket.Status,
            CreatedAt = ticket.CreatedAt,
            UpdatedAt = ticket.UpdatedAt,
            AssignedAdminId = ticket.AssignedAdminId,
            Messages = ticket.Messages.Select(m => new MessageResponse
            {
                Id = m.Id,
                Content = m.Content,
                SenderId = m.SenderId,
                IsAdmin = m.IsAdmin,
                CreatedAt = m.CreatedAt
            }).ToList()
        };
    }

    [HttpGet("user/{userId}")]
    [Authorize(Policy = "UserOnly")]
    public async Task<ActionResult<List<TicketResponse>>> GetUserTickets(int userId)
    {
        var tickets = await context.Tickets
            .Where(t => t.UserId == userId)
            .Include(t => t.Messages)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();

        return tickets.Select(t => new TicketResponse
        {
            Id = t.Id,
            Title = t.Title,
            Description = t.Description,
            UserId = t.UserId,
            Status = t.Status,
            CreatedAt = t.CreatedAt,
            UpdatedAt = t.UpdatedAt,
            AssignedAdminId = t.AssignedAdminId,
            Messages = []
        }).ToList();
    }

    [HttpGet("admin/all")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<ActionResult<List<TicketResponse>>> GetAllTickets()
    {
        var tickets = await context.Tickets
            .Include(t => t.User)
            .Include(t => t.AssignedAdmin)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();

        return tickets.Select(t => new TicketResponse
        {
            Id = t.Id,
            Title = t.Title,
            Description = t.Description,
            UserId = t.UserId,
            Status = t.Status,
            CreatedAt = t.CreatedAt,
            UpdatedAt = t.UpdatedAt,
            AssignedAdminId = t.AssignedAdminId,
            Messages = []
        }).ToList();
    }

    [HttpPut("{id}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> UpdateTicketStatus(int id, [FromBody] UpdateTicketStatusRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var ticket = await context.Tickets.FindAsync(id);
        if (ticket == null)
            return NotFound();

        ticket.Status = request.Status;
        ticket.UpdatedAt = DateTime.UtcNow;

        await context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> DeleteTicket(int id)
    {
        var ticket = await context.Tickets.FindAsync(id);
        if (ticket == null)
            return NotFound();

        context.Tickets.Remove(ticket);
        await context.SaveChangesAsync();
        return NoContent();
    }

    [HttpPost("{id}/assign")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> AssignTicket(int id, [FromBody] AssignTicketRequest request)
    {
        var ticket = await context.Tickets.FindAsync(id);
        if (ticket == null)
            return NotFound();

        ticket.AssignedAdminId = request.AdminId;
        ticket.UpdatedAt = DateTime.UtcNow;

        await context.SaveChangesAsync();
        return NoContent();
    }
}

public class CreateTicketRequest
{
    [Required]
    [MinLength(3)]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MinLength(10)]
    [MaxLength(2000)]
    public string Description { get; set; } = string.Empty;

    [Required]
    public int UserId { get; set; }
}

public class UpdateTicketStatusRequest
{
    [Required]
    [RegularExpression("^(Aberto|Em Andamento|Resolvido)$", ErrorMessage = "Status inválido.")]
    public string Status { get; set; } = string.Empty;
}

public class TicketResponse
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int UserId { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public int? AssignedAdminId { get; set; }
    public List<MessageResponse> Messages { get; set; } = [];
}

public class MessageResponse
{
    public int Id { get; set; }
    public string Content { get; set; } = string.Empty;
    public int SenderId { get; set; }
    public bool IsAdmin { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class AssignTicketRequest
{
    public int AdminId { get; set; }
}
