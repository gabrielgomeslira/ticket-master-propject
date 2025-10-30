namespace Backend.Models;

public class Ticket
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int UserId { get; set; }
    public string Status { get; set; } = "Aberto";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public int? AssignedAdminId { get; set; }
    
    public User? User { get; set; }
    public Admin? AssignedAdmin { get; set; }
    public List<Message> Messages { get; set; } = [];
}
