using Microsoft.EntityFrameworkCore;
using MiniHelpdesk.Data;
using MiniHelpdesk.Models;
using MiniHelpdesk.Repositories;
using MiniHelpdesk.Services;
using MiniHelpdesk.ViewModels;

namespace MiniHelpdesk.Tests;

public class TicketServiceTests
{
    private static TicketService CreateService(out HelpdeskDbContext context)
    {
        var options = new DbContextOptionsBuilder<HelpdeskDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        context = new HelpdeskDbContext(options);

        var repository = new TicketRepository(context);

        return new TicketService(repository, context);
    }

    [Fact]
    public async Task CreateTicketWithFirstCommentAsync_ValidData_CreatesTicket()
    {
        var service = CreateService(out var context);

        var model = new CreateTicketViewModel
        {
            Title = "Problem z drukarką",
            Description = "Drukarka nie drukuje.",
            Author = "Jan",
            FirstCommentContent = "Proszę o sprawdzenie."
        };

        var ticketId = await service.CreateTicketWithFirstCommentAsync(model);

        var ticket = await context.Tickets
            .Include(t => t.Comments)
            .FirstOrDefaultAsync(t => t.Id == ticketId);

        Assert.NotNull(ticket);
        Assert.Equal("Problem z drukarką", ticket!.Title);
        Assert.Single(ticket.Comments);
    }

    [Fact]
    public async Task CreateTicketWithFirstCommentAsync_EmptyTitle_ThrowsException()
    {
        var service = CreateService(out var context);

        var model = new CreateTicketViewModel
        {
            Title = "",
            Description = "Opis",
            Author = "Jan",
            FirstCommentContent = "Komentarz"
        };

        await Assert.ThrowsAsync<ArgumentException>(
            () => service.CreateTicketWithFirstCommentAsync(model));

        Assert.Empty(context.Tickets);
        Assert.Empty(context.TicketComments);
    }

    [Fact]
    public async Task CloseTicketAsync_ExistingTicket_ChangesStatusToClosed()
    {
        var service = CreateService(out var context);

        var ticket = new Ticket
        {
            Title = "Test",
            Description = "Opis",
            Status = TicketStatus.Open,
            CreatedAt = DateTime.UtcNow
        };

        context.Tickets.Add(ticket);
        await context.SaveChangesAsync();

        await service.CloseTicketAsync(ticket.Id);

        var updatedTicket = await context.Tickets.FindAsync(ticket.Id);

        Assert.NotNull(updatedTicket);
        Assert.Equal(TicketStatus.Closed, updatedTicket!.Status);
    }
}