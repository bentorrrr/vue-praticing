namespace ServiceDesk.Api.Models;

public record TicketListDto(
    int Id,
    string Subject,
    string Requester,
    string? Assignee,
    TicketStatus Status,
    TicketPriority Priority,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    int NoteCount
);

public record TicketDetailDto(
    int Id,
    string Subject,
    string Requester,
    string? Assignee,
    TicketStatus Status,
    TicketPriority Priority,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    List<NoteDto> Notes
);

public record NoteDto(int Id, string Author, string Body, DateTime CreatedAt);

public record UpdateStatusRequest(string Status);
