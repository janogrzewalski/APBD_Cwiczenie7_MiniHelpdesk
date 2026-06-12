using Microsoft.EntityFrameworkCore.Storage;
using MiniHelpdesk.Data;
using MiniHelpdesk.Models;
using MiniHelpdesk.Repositories;
using MiniHelpdesk.ViewModels;

namespace MiniHelpdesk.Services;

public class TicketService : ITicketService
{
    private readonly ITicketRepository _ticketRepository;
    private readonly HelpdeskDbContext _context;

    public TicketService(
        ITicketRepository ticketRepository,
        HelpdeskDbContext context)
    {
        _ticketRepository = ticketRepository;
        _context = context;
    }

    public async Task<List<Ticket>> GetTicketsAsync()
    {
        return await _ticketRepository.GetAllAsync();
    }

    public async Task<TicketDetailsViewModel?> GetDetailsAsync(int id)
    {
        var ticket = await _ticketRepository.GetByIdWithCommentsAsync(id);

        if (ticket is null)
        {
            return null;
        }

        return new TicketDetailsViewModel
        {
            Ticket = ticket,
            Comments = ticket.Comments.ToList()
        };
    }

    public async Task<int> CreateTicketWithFirstCommentAsync(CreateTicketViewModel model)
    {
        if (string.IsNullOrWhiteSpace(model.Title))
        {
            throw new ArgumentException("Tytuł jest wymagany.");
        }

        if (string.IsNullOrWhiteSpace(model.FirstCommentContent))
        {
            throw new ArgumentException("Treść pierwszego komentarza jest wymagana.");
        }

        await using IDbContextTransaction transaction =
            await _context.Database.BeginTransactionAsync();

        try
        {
            var ticket = new Ticket
            {
                Title = model.Title.Trim(),
                Description = model.Description?.Trim() ?? string.Empty,
                Status = TicketStatus.Open,
                CreatedAt = DateTime.UtcNow
            };

            await _ticketRepository.AddTicketAsync(ticket);
            await _ticketRepository.SaveChangesAsync();

            var comment = new TicketComment
            {
                TicketId = ticket.Id,
                Author = string.IsNullOrWhiteSpace(model.Author)
                    ? "User"
                    : model.Author.Trim(),
                Content = model.FirstCommentContent.Trim(),
                CreatedAt = DateTime.UtcNow
            };

            await _ticketRepository.AddCommentAsync(comment);
            await _ticketRepository.SaveChangesAsync();

            await transaction.CommitAsync();

            return ticket.Id;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task CloseTicketAsync(int id)
    {
        await _ticketRepository.CloseTicketAsync(id);
    }
}