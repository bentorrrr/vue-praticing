namespace ServiceDesk.Api.Models;

public enum TicketStatus { New, Open, Pending, Resolved, Closed }
public enum TicketPriority { Low, Normal, High, Urgent }

public class Ticket
{
    public int Id { get; set; }
    public string Subject { get; set; } = "";
    public string Requester { get; set; } = "";
    public string? Assignee { get; set; }
    public TicketStatus Status { get; set; }
    public TicketPriority Priority { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public List<TicketNote> Notes { get; set; } = new();
}

public class TicketNote
{
    public int Id { get; set; }
    public int TicketId { get; set; }
    public string Author { get; set; } = "";
    public string Body { get; set; } = "";
    public DateTime CreatedAt { get; set; }
}
