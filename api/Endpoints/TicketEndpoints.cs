using Microsoft.EntityFrameworkCore;
using ServiceDesk.Api.Data;
using ServiceDesk.Api.Models;

namespace ServiceDesk.Api.Endpoints;

public static class TicketEndpoints
{
    public static void MapTicketEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/tickets");

        group.MapGet("/", async (string? status, string? assignee, AppDbContext db) =>
        {
            var all = await db.Tickets.ToListAsync();

            IEnumerable<Ticket> filtered = all;
            if (status != null)
                filtered = filtered.Where(t => t.Status.ToString() == status);
            if (assignee != null)
                filtered = filtered.Where(t => t.Assignee == assignee);

            var result = new List<TicketListDto>();
            foreach (var t in filtered)
            {
                var noteCount = await db.Notes.CountAsync(n => n.TicketId == t.Id);
                result.Add(new TicketListDto(
                    t.Id, t.Subject, t.Requester, t.Assignee,
                    t.Status, t.Priority,
                    t.CreatedAt, t.UpdatedAt,
                    noteCount
                ));
            }

            return Results.Ok(result);
        });

        group.MapGet("/{id:int}", async (int id, AppDbContext db) =>
        {
            var ticket = await db.Tickets
                .Include(t => t.Notes)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (ticket is null) return Results.NotFound();

            var dto = new TicketDetailDto(
                ticket.Id, ticket.Subject, ticket.Requester, ticket.Assignee,
                ticket.Status, ticket.Priority,
                ticket.CreatedAt, ticket.UpdatedAt,
                ticket.Notes
                    .OrderBy(n => n.CreatedAt)
                    .Select(n => new NoteDto(n.Id, n.Author, n.Body, n.CreatedAt))
                    .ToList()
            );

            return Results.Ok(dto);
        });

        group.MapPut("/{id:int}/status", async (int id, UpdateStatusRequest req, AppDbContext db) =>
        {
            var ticket = await db.Tickets
                .Include(t => t.Notes)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (ticket is null) return Results.NotFound();

            if (!Enum.TryParse<TicketStatus>(req.Status, ignoreCase: true, out var newStatus))
                return Results.BadRequest(new { error = "Invalid status value." });

            ticket.Status = newStatus;
            ticket.UpdatedAt = DateTime.UtcNow;
            await db.SaveChangesAsync();

            return Results.Ok(ticket);
        });
    }
}
