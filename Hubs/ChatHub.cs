using Backend.Data;
using Backend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace Backend.Hubs;

[Authorize]
public class ChatHub(AppDbContext context) : Hub
{
    public async Task JoinTicketRoom(int ticketId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, $"ticket-{ticketId}");
    }

    public async Task SendMessage(int ticketId, int senderId, string content, bool isAdmin)
    {
        if (string.IsNullOrWhiteSpace(content) || content.Length > 2000)
        {
            await Clients.Caller.SendAsync("Error", "Conteúdo da mensagem inválido.");
            return;
        }

        try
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
        catch
        {
            await Clients.Caller.SendAsync("Error", "Erro ao enviar mensagem.");
        }
    }

    public async Task UpdateTicketStatus(int ticketId, string status)
    {
        var validStatuses = new[] { "Aberto", "Em Andamento", "Resolvido" };
        if (!validStatuses.Contains(status))
        {
            await Clients.Caller.SendAsync("Error", "Status inválido.");
            return;
        }

        try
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
        catch
        {
            await Clients.Caller.SendAsync("Error", "Erro ao atualizar status.");
        }
    }

    public async Task AssignTicket(int ticketId, int adminId)
    {
        try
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
        catch
        {
            await Clients.Caller.SendAsync("Error", "Erro ao atribuir ticket.");
        }
    }

    public async Task NotifyAdmins(string message)
    {
        await Clients.Group("admins").SendAsync("AdminNotification", message);
    }
}
