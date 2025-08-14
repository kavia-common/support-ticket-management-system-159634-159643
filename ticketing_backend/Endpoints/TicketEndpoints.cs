using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ticketing_backend.Data;
using ticketing_backend.DTOs.Tickets;
using ticketing_backend.Models;

namespace ticketing_backend.Endpoints
{
    /// <summary>
    /// Endpoints for managing tickets (CRUD).
    /// </summary>
    public static class TicketEndpoints
    {
        // PUBLIC_INTERFACE
        /// <summary>
        /// Maps ticket endpoints to the application.
        /// </summary>
        /// <param name="app">The web application.</param>
        public static void MapTicketEndpoints(this WebApplication app)
        {
            var group = app.MapGroup("/api/tickets")
                .RequireAuthorization()
                .WithTags("Tickets");

            group.MapGet("/", GetTicketsAsync)
                .WithName("ListTickets")
                .Produces<List<Ticket>>(StatusCodes.Status200OK);

            group.MapGet("/{id:guid}", GetTicketByIdAsync)
                .WithName("GetTicketById")
                .Produces<Ticket>(StatusCodes.Status200OK)
                .ProducesProblem(StatusCodes.Status404NotFound);

            group.MapPost("/", CreateTicketAsync)
                .WithName("CreateTicket")
                .Produces<Ticket>(StatusCodes.Status201Created)
                .ProducesProblem(StatusCodes.Status400BadRequest);

            group.MapPut("/{id:guid}", UpdateTicketAsync)
                .WithName("UpdateTicket")
                .Produces<Ticket>(StatusCodes.Status200OK)
                .ProducesProblem(StatusCodes.Status404NotFound)
                .ProducesProblem(StatusCodes.Status403Forbidden);

            group.MapDelete("/{id:guid}", DeleteTicketAsync)
                .WithName("DeleteTicket")
                .Produces(StatusCodes.Status204NoContent)
                .ProducesProblem(StatusCodes.Status404NotFound)
                .ProducesProblem(StatusCodes.Status403Forbidden);
        }

        private static async Task<IResult> GetTicketsAsync(ClaimsPrincipal principal, AppDbContext db)
        {
            var role = principal.FindFirstValue(ClaimTypes.Role) ?? "User";
            var sub = principal.FindFirstValue("sub");

            IQueryable<Ticket> query = db.Tickets.AsNoTracking().Include(t => t.Owner);

            if (role is "Admin" or "Agent")
            {
                var listAll = await query
                    .OrderByDescending(t => t.CreatedAtUtc)
                    .ToListAsync();
                listAll.ForEach(t => t.Owner!.PasswordHash = string.Empty);
                return Results.Ok(listAll);
            }

            // Regular user only sees own tickets
            if (!Guid.TryParse(sub, out var userId))
            {
                return Results.Unauthorized();
            }

            var myTickets = await query
                .Where(t => t.OwnerId == userId)
                .OrderByDescending(t => t.CreatedAtUtc)
                .ToListAsync();
            myTickets.ForEach(t => t.Owner!.PasswordHash = string.Empty);
            return Results.Ok(myTickets);
        }

        private static async Task<IResult> GetTicketByIdAsync(Guid id, ClaimsPrincipal principal, AppDbContext db)
        {
            var role = principal.FindFirstValue(ClaimTypes.Role) ?? "User";
            var sub = principal.FindFirstValue("sub");

            var ticket = await db.Tickets.AsNoTracking()
                .Include(t => t.Owner)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (ticket == null)
            {
                return Results.NotFound();
            }

            if (role is "Admin" or "Agent")
            {
                ticket.Owner!.PasswordHash = string.Empty;
                return Results.Ok(ticket);
            }

            if (!Guid.TryParse(sub, out var userId) || ticket.OwnerId != userId)
            {
                return Results.Forbid();
            }

            ticket.Owner!.PasswordHash = string.Empty;
            return Results.Ok(ticket);
        }

        private static async Task<IResult> CreateTicketAsync([FromBody] TicketCreateRequest req, ClaimsPrincipal principal, AppDbContext db)
        {
            var sub = principal.FindFirstValue("sub");
            if (!Guid.TryParse(sub, out var userId))
            {
                return Results.Unauthorized();
            }

            var owner = await db.Users.FirstOrDefaultAsync(u => u.Id == userId);
            if (owner == null)
            {
                return Results.BadRequest(new { message = "Owner not found." });
            }

            var ticket = new Ticket
            {
                Title = req.Title.Trim(),
                Description = req.Description.Trim(),
                Priority = req.Priority,
                Status = TicketStatus.Open,
                OwnerId = owner.Id,
                CreatedAtUtc = DateTime.UtcNow
            };

            db.Tickets.Add(ticket);
            await db.SaveChangesAsync();

            return Results.Created($"/api/tickets/{ticket.Id}", ticket);
        }

        private static async Task<IResult> UpdateTicketAsync(Guid id, [FromBody] TicketUpdateRequest req, ClaimsPrincipal principal, AppDbContext db)
        {
            var role = principal.FindFirstValue(ClaimTypes.Role) ?? "User";
            var sub = principal.FindFirstValue("sub");

            var ticket = await db.Tickets.FirstOrDefaultAsync(t => t.Id == id);
            if (ticket == null)
            {
                return Results.NotFound();
            }

            if (!(role is "Admin" or "Agent") && (!Guid.TryParse(sub, out var userId) || ticket.OwnerId != userId))
            {
                return Results.Forbid();
            }

            ticket.Title = req.Title.Trim();
            ticket.Description = req.Description.Trim();
            ticket.Priority = req.Priority;
            ticket.Status = req.Status;
            ticket.UpdatedAtUtc = DateTime.UtcNow;

            await db.SaveChangesAsync();
            return Results.Ok(ticket);
        }

        private static async Task<IResult> DeleteTicketAsync(Guid id, ClaimsPrincipal principal, AppDbContext db)
        {
            var role = principal.FindFirstValue(ClaimTypes.Role) ?? "User";
            if (role != "Admin")
            {
                return Results.Forbid();
            }

            var ticket = await db.Tickets.FirstOrDefaultAsync(t => t.Id == id);
            if (ticket == null)
            {
                return Results.NotFound();
            }

            db.Tickets.Remove(ticket);
            await db.SaveChangesAsync();
            return Results.NoContent();
        }
    }
}
