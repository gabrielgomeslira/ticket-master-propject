using Backend.Data;
using Backend.Models;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace Backend.Hubs;

public class ChatHub(AppDbContext context) : Hub
{
    public async Task JoinTicketRoom(int ticketId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, $"ticket-{ticketId}");
    }

    public async Task SendMessage(int ticketId, int senderId, string content, bool isAdmin)
    {
        var message = new Message
        {
            TicketId = ticketId,
            SenderId = senderId,
            Content = content,
            IsAdmin = isAdmin,
            CreatedAt = DateTime.UtcNow
        };

        context.Messages.Add(message);
        await context.SaveChangesAsync();

        await Clients.Group($"ticket-{ticketId}").SendAsync("ReceiveMessage", new
        {
            message.Id,
            message.TicketId,
            message.SenderId,
            message.Content,
            message.IsAdmin,
            message.CreatedAt
        });
    }

    public async Task UpdateTicketStatus(int ticketId, string status)
    {
        var ticket = await context.Tickets.FindAsync(ticketId);
        if (ticket != null)
        {
            ticket.Status = status;
            ticket.UpdatedAt = DateTime.UtcNow;
            await context.SaveChangesAsync();

            await Clients.Group($"ticket-{ticketId}").SendAsync("TicketStatusChanged", new
            {
                ticket.Id,
                ticket.Status,
                ticket.UpdatedAt
            });
        }
    }

    public async Task AssignTicket(int ticketId, int adminId)
    {
        var ticket = await context.Tickets.FindAsync(ticketId);
        if (ticket != null)
        {
            ticket.AssignedAdminId = adminId;
            ticket.UpdatedAt = DateTime.UtcNow;
            await context.SaveChangesAsync();

            await Clients.All.SendAsync("TicketAssigned", new
            {
                ticket.Id,
                ticket.AssignedAdminId,
                ticket.UpdatedAt
            });
        }
    }

    public async Task NotifyAdmins(string message)
    {
        await Clients.Group("admins").SendAsync("AdminNotification", message);
    }
}
